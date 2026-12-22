using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;

namespace EJ2CoreSampleBrowser.Pages.Word;

public class EPUBtoWord : PageModel
{
    private readonly IWebHostEnvironment _hostingEnvironment;
    public EPUBtoWord(IWebHostEnvironment hostingEnvironment)
    {
        _hostingEnvironment = hostingEnvironment;
    }
    public void OnGet()
    {

    }
    public string Message { get; set; }
    public ActionResult OnPost(string button)
    {
        if (button == null)
            return null;
        Stream stream = GetInputDocument();

        if (stream != null)
        {
            try
            {
                string output = (Request.Form.Files != null && Request.Form.Files.Count != 0) ? Path.GetFileNameWithoutExtension(Request.Form.Files[0].FileName) : "EPUBToWord";

                //Opens an existing document from stream through constructor of WordDocument class
                using (WordDocument document = new WordDocument(stream, FormatType.EPub))
                {
                    string filename = output + ".docx";

                    //Saves the document to MemoryStream
                    MemoryStream outputStream = new MemoryStream();
                    document.Save(outputStream, FormatType.Docx);
                    outputStream.Position = 0;
                    return File(outputStream, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", filename);
                }
            }
            catch
            {
                Message = string.Format("The input document could not be processed completely, Could you please email the document to support@syncfusion.com for troubleshooting.");
                return null;
            }
        }
        return null;
    }

    /// <summary>
    /// Gets the input document for conversion
    /// </summary>
    private Stream GetInputDocument()
    {
        if (Request.Form.Files != null && Request.Form.Files.Count != 0)
        {
            // Gets the extension from file.
            string extension = Path.GetExtension(Request.Form.Files[0].FileName).ToLower();

            // Compares extension with supported extensions.
            if (extension == ".epub")
            {
                MemoryStream stream = new MemoryStream();
                Request.Form.Files[0].CopyTo(stream);
                return stream;
            }
            else
            {
                Message = string.Format("Please choose EPUB format document to convert to Word");
                return null;
            }
        }
        else
        {
            FileStream fileStreamPath = new FileStream(_hostingEnvironment.WebRootPath + @"/Word/EPUBToWord.epub", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            return fileStreamPath;
        }
    }
}
