using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;

namespace EJ2CoreSampleBrowser.Pages.Word;

public class HTMLToWord : PageModel
{
    private readonly IWebHostEnvironment _hostingEnvironment;
    public HTMLToWord(IWebHostEnvironment hostingEnvironment)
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
            //return View();
        Stream stream = GetWordDocumentForWordConversion();

        if (stream != null)
        {
            try
            {
                FormatType formatType = FormatType.Html;
                if (Request.Form.Files != null && Request.Form.Files.Count != 0)
                {
                    string inputExtension = Path.GetExtension(Request.Form.Files[0].FileName).ToLower();
                    if (inputExtension == ".mhtml" || inputExtension == ".mht")
                        formatType = FormatType.Mhtml;
                }
                string output = (Request.Form.Files != null && Request.Form.Files.Count != 0) ? Path.GetFileNameWithoutExtension(Request.Form.Files[0].FileName) : "HTMLToWord";

                //Opens an existing document from file system through constructor of WordDocument class
                using (WordDocument document = new WordDocument(stream, formatType))
                {
                    FormatType type = FormatType.Docx;
                    string filename = output + ".docx";
                    string contenttype = "application/vnd.ms-word.document.12";

                    //Saves the Word document to MemoryStream
                    MemoryStream outputStream = new MemoryStream();
                    document.Save(outputStream, type);
                    outputStream.Position = 0;
                    return File(outputStream, contenttype, filename);
                }
            }
            catch
            {
                Message = string.Format("The input document could not be processed completely, Could you please email the document to support@syncfusion.com for troubleshooting.");
                return null;
            }
        }
        return null;
        //return View();
    }

    /// <summary>
    /// Gets HTML document for Word Conversion
    /// </summary>
    /// <returns>HTML file for conversion</returns>
    private Stream GetWordDocumentForWordConversion()
    {
        if (Request.Form.Files != null && Request.Form.Files.Count != 0)
        {
            // Gets the extension from file.
            string extension = Path.GetExtension(Request.Form.Files[0].FileName).ToLower();

            // Compares extension with supported extensions.
            if (extension == ".html" || extension == ".htm" || extension == ".mhtml" || extension == ".mht")
            {
                MemoryStream stream = new MemoryStream();
                Request.Form.Files[0].CopyTo(stream);
                return stream;
            }
            else
            {
                Message = string.Format("Please choose HTML or MHTML format document to convert to Word");
                return null;
            }
        }
        else
        {
            //Opens an existing document from stream through constructor of `WordDocument` class
            FileStream fileStreamPath = new FileStream(_hostingEnvironment.WebRootPath + @"/Word/HTMLToWord.html", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            return fileStreamPath;
        }
    }
}