using System.Collections.Concurrent;
using Syncfusion.DocumentChunking;

namespace EJ2CoreSampleBrowser.Services;

public sealed class StoredChunkingDocument
{
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
}

public sealed class DocumentChunkingService
{
    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".md", ".markdown"
    };

    private static readonly ConcurrentDictionary<string, List<StoredChunkingDocument>> Documents = new();
    public const long MaxFileSizeBytes = 20 * 1024 * 1024;

    public bool IsSupportedFile(string fileName) => SupportedExtensions.Contains(Path.GetExtension(fileName));

    public IReadOnlyList<ChunkingResultDto> ChunkServerFile(string fileName, string filePath, string? requestedMode)
    {
        if (!IsSupportedFile(fileName))
            throw new NotSupportedException("File not supported!");
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Default document '{fileName}' was not found.", filePath);
        return new[] { ChunkFile(new StoredChunkingDocument { FileName = fileName, FilePath = filePath }, requestedMode) };
    }

    public IReadOnlyList<ChunkingResultDto> Chunk(IFormFile file, string? requestedMode)
    {
        string fileName = Path.GetFileName(file.FileName);
        if (!IsSupportedFile(fileName))
            throw new NotSupportedException("File not supported!");
        if (file.Length <= 0 || file.Length > MaxFileSizeBytes)
            throw new InvalidDataException("Maximum file size is (20.0 MB) for this operation...");

        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + "_" + fileName);
        try
        {
            using (FileStream stream = new(path, FileMode.Create, FileAccess.Write, FileShare.None))
                file.CopyTo(stream);

            return new[] { ChunkFile(new StoredChunkingDocument { FileName = fileName, FilePath = path }, requestedMode) };
        }
        finally
        {
            try
            {
                if (File.Exists(path)) File.Delete(path);
            }
            catch
            {
                // Best effort cleanup for the temporary input file.
            }
        }
    }

    public void LoadFile(IFormFile file, string sessionId)
    {
        string fileName = Path.GetFileName(file.FileName);
        if (!IsSupportedFile(fileName))
            throw new NotSupportedException("File not supported!");
        if (file.Length <= 0 || file.Length > MaxFileSizeBytes)
            throw new InvalidDataException("Maximum file size is (20.0 MB) for this operation...");

        string directory = Path.Combine(Path.GetTempPath(), "document-chunking-json-sb", sessionId);
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, Guid.NewGuid().ToString("N") + "_" + fileName);
        using FileStream stream = new(path, FileMode.Create, FileAccess.Write, FileShare.None);
        file.CopyTo(stream);

        List<StoredChunkingDocument> documents = Documents.GetOrAdd(sessionId, _ => new());
        lock (documents)
        {
            documents.Add(new StoredChunkingDocument { FileName = fileName, FilePath = path });
        }
    }

    public IReadOnlyList<ChunkingResultDto> ChunkStored(string sessionId, string? requestedMode, out List<string> skippedFiles)
    {
        skippedFiles = new List<string>();
        if (!Documents.TryGetValue(sessionId, out List<StoredChunkingDocument>? documents) || documents.Count == 0)
            throw new FileNotFoundException("No document loaded. Please upload a file first.");

        List<StoredChunkingDocument> snapshot;
        lock (documents)
        {
            snapshot = documents.ToList();
        }

        var results = new List<ChunkingResultDto>();
        foreach (StoredChunkingDocument document in snapshot)
        {
            try
            {
                results.Add(ChunkFile(document, requestedMode));
            }
            catch (NotSupportedException)
            {
                skippedFiles.Add(document.FileName);
            }
            catch (Exception exception)
            {
                throw new InvalidOperationException($"Failed to chunk '{document.FileName}': {exception.Message}", exception);
            }
        }
        return results;
    }

    public void ClearSession(string sessionId)
    {
        if (!Documents.TryRemove(sessionId, out List<StoredChunkingDocument>? documents))
            return;
        foreach (StoredChunkingDocument document in documents)
        {
            try
            {
                if (File.Exists(document.FilePath)) File.Delete(document.FilePath);
            }
            catch
            {
                // Best effort cleanup for temporary files.
            }
        }
    }

    private static ChunkingResultDto ChunkFile(StoredChunkingDocument document, string? requestedMode)
    {
        string extension = Path.GetExtension(document.FileName).ToLowerInvariant();
        string mode = GetAppliedMode(extension, requestedMode);
        var service = new ChunkingService();
        SourceChunkingOptions? sourceOptions = extension switch
        {
            ".doc" or ".docx" => new WordChunkingOptions { ChunkingMode = ParseEnum(mode, WordChunkingMode.Auto) },
            ".pdf" => new PdfChunkingOptions { ChunkingMode = ParseEnum(mode, PdfChunkingMode.Auto) },
            ".ppt" or ".pptx" => new PowerPointChunkingOptions { ChunkingMode = ParseEnum(mode, PowerPointChunkingMode.Auto) },
            ".xls" or ".xlsx" => new ExcelChunkingOptions { ChunkingMode = ParseEnum(mode, ExcelChunkingMode.Auto) },
            ".md" or ".markdown" => new MarkdownChunkingOptions { ChunkingMode = ParseEnum(mode, MarkdownChunkingMode.Auto) },
            _ => null
        };

        IChunkingResult result = service.Chunk(document.FilePath, new ChunkingOptions
        {
            MaxTokens = 450,
            OverlapTokens = 0,
            IncludeMetadata = true,
            IncludeCitation = true,
            SourceOptions = sourceOptions
        });

        var chunks = result.Chunks.Select(chunk => new ChunkDto
        {
            ChunkId = chunk.ChunkId,
            ChunkIndex = chunk.ChunkIndex,
            Content = chunk.Content,
            Metadata = new MetadataDto
            {
                FileType = chunk.Metadata?.FileType ?? extension,
                Attributes = ToDictionary(chunk.Metadata?.Attributes)
            },
            Citation = new CitationDto
            {
                DisplayText = chunk.Citation?.DisplayText ?? string.Empty,
                LocationDetails = ToDictionary(chunk.Citation?.LocationDetails)
            }
        }).ToList();

        return new ChunkingResultDto
        {
            FileName = document.FileName,
            ChunkingMode = mode,
            MaxTokens = 450,
            OverlapTokens = 40,
            TotalChunks = chunks.Count,
            Chunks = chunks
        };
    }

    private static string GetAppliedMode(string extension, string? requestedMode) => extension switch
    {
        ".doc" or ".docx" => ParseEnum(requestedMode, WordChunkingMode.Auto).ToString(),
        ".pdf" => ParseEnum(requestedMode, PdfChunkingMode.Auto).ToString(),
        ".ppt" or ".pptx" => ParseEnum(requestedMode, PowerPointChunkingMode.Auto).ToString(),
        ".xls" or ".xlsx" => ParseEnum(requestedMode, ExcelChunkingMode.Auto).ToString(),
        ".md" or ".markdown" => ParseEnum(requestedMode, MarkdownChunkingMode.Auto).ToString(),
        _ => "Auto"
    };

    private static TEnum ParseEnum<TEnum>(string? value, TEnum fallback) where TEnum : struct, Enum =>
        Enum.TryParse(value, true, out TEnum result) ? result : fallback;

    private static Dictionary<string, string?> ToDictionary(IReadOnlyDictionary<string, object>? source) =>
        source?.ToDictionary(pair => pair.Key, pair => pair.Value?.ToString()) ?? new();
}

public sealed class ChunkingResultDto
{
    public string FileName { get; set; } = string.Empty;
    public string ChunkingMode { get; set; } = "Auto";
    public int MaxTokens { get; set; }
    public int OverlapTokens { get; set; }
    public int TotalChunks { get; set; }
    public IReadOnlyList<ChunkDto> Chunks { get; set; } = Array.Empty<ChunkDto>();
}

public sealed class ChunkDto
{
    public string ChunkId { get; set; } = string.Empty;
    public int ChunkIndex { get; set; }
    public string Content { get; set; } = string.Empty;
    public MetadataDto? Metadata { get; set; }
    public CitationDto? Citation { get; set; }
}

public sealed class MetadataDto
{
    public string FileType { get; set; } = string.Empty;
    public Dictionary<string, string?> Attributes { get; set; } = new();
}

public sealed class CitationDto
{
    public string DisplayText { get; set; } = string.Empty;
    public Dictionary<string, string?> LocationDetails { get; set; } = new();
}
