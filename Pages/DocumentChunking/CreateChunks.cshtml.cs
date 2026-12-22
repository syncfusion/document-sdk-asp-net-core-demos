using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using EJ2CoreSampleBrowser.Services;

namespace EJ2CoreSampleBrowser.Pages.DocumentChunking;

public class CreateChunks : PageModel
{
    private readonly DocumentChunkingService _chunkingService;
    private readonly IWebHostEnvironment _hostingEnvironment;

    public CreateChunks(DocumentChunkingService chunkingService, IWebHostEnvironment hostingEnvironment)
    {
        _chunkingService = chunkingService;
        _hostingEnvironment = hostingEnvironment;
    }

    public void OnGet()
    {
    }

    public IActionResult OnPost(IFormFile file, string mode)
    {
        try
        {
            // When no file is uploaded, chunk the default handbook PDF document
            // (same pattern as other samples' default template files).
            if (file == null || file.Length == 0)
            {
                string defaultPath = Path.Combine(_hostingEnvironment.WebRootPath, "DocumentChunking", "Greenfield_Institute_College_Handbook.pdf");
                if (!System.IO.File.Exists(defaultPath))
                    return new JsonResult(new { error = "Default document was not found on the server." }) { StatusCode = 404 };
                return new JsonResult(new { results = _chunkingService.ChunkServerFile("Greenfield_Institute_College_Handbook.pdf", defaultPath, mode) });
            }

            return new JsonResult(new { results = _chunkingService.Chunk(file, mode) });
        }
        catch (Exception exception) when (exception is NotSupportedException || exception is InvalidDataException)
        {
            return new JsonResult(new { error = exception.Message }) { StatusCode = 400 };
        }
        catch (Exception exception)
        {
            return new JsonResult(new { error = "Chunking failed: " + exception.Message }) { StatusCode = 500 };
        }
    }
}
