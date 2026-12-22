using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;

namespace EJ2CoreSampleBrowser.Pages.Word;
public class WordToHTML : PageModel
{
    private readonly IWebHostEnvironment _hostingEnvironment;
    public WordToHTML(IWebHostEnvironment hostingEnvironment)
    {
        _hostingEnvironment = hostingEnvironment;
    }
    public void OnGet()
    {

    }
    public string Message { get; set; }
    public ActionResult OnPost(string button, string Group1)
    {
        if (button == null)
            return null;
            //return View();
        Stream stream = GetWordDocumentForHTMLConversion();

        if (stream != null)
        {
            try
            {
                string output = (Request.Form.Files != null && Request.Form.Files.Count != 0) ? Path.GetFileNameWithoutExtension(Request.Form.Files[0].FileName) : "WordToHTML";

                //Opens an existing document from file system through constructor of WordDocument class
                using (WordDocument document = new WordDocument(stream, FormatType.Automatic))
                {
                    bool isMhtml = Group1 == "Mhtml";
                    FormatType type = isMhtml ? FormatType.Mhtml : FormatType.Html;
                    string filename = output + (isMhtml ? ".mhtml" : ".html");
                    string contenttype = isMhtml ? "multipart/related" : "application/html";

                    //Saves the Word document to MemoryStream
                    MemoryStream outputStream = new MemoryStream();
                    document.Save(outputStream, type);
                    document.Close();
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
    /// Gets Word document for HTML Conversion
    /// </summary>
    /// <returns></returns>
    private Stream GetWordDocumentForHTMLConversion()
    {
        if (Request.Form.Files != null && Request.Form.Files.Count != 0)
        {
            // Gets the extension from file.
            string extension = Path.GetExtension(Request.Form.Files[0].FileName).ToLower();

            // Compares extension with supported extensions.
            if (extension == ".doc" || extension == ".docx")
            {
                MemoryStream stream = new MemoryStream();
                Request.Form.Files[0].CopyTo(stream);
                return stream;
            }
            else
            {
                Message = string.Format("Please choose Word format document to convert to HTML");
                return null;
            }
        }
        else
        {
            //Opens an existing document from stream through constructor of `WordDocument` class
            FileStream fileStreamPath = new FileStream(_hostingEnvironment.WebRootPath + @"/Word/WordToHTML.docx", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            return fileStreamPath;
        }
    }
}