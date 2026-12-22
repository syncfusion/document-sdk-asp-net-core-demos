using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Microsoft.AspNetCore.Mvc;

namespace EJ2CoreSampleBrowser.Pages.Markdown;

public class MarkdownToWordConverter : PageModel
{
    public void OnGet()
    {
        
    }
    public string Message { get; set; }
    private readonly IWebHostEnvironment _hostingEnvironment;

    public MarkdownToWordConverter(IWebHostEnvironment hostingEnvironment)
    {
        _hostingEnvironment = hostingEnvironment;
    }

    public ActionResult OnPost(string Group1)
    {
        if (Group1 == null)
            return null;
            // return View();
        Stream stream = GetMarkdownDocument();
        if (stream != null)
        {
            try
            {
                string output = (Request.Form.Files != null && Request.Form.Files.Count != 0)
                    ? Path.GetFileNameWithoutExtension(Request.Form.Files[0].FileName)
                    : "MarkdownToWord";
                WordDocument document = new WordDocument(stream, FormatType.Markdown);
                stream.Dispose();
                stream = null;
                FormatType type = FormatType.Docx;
                string filename = output + ".docx";
                string contenttype = "application/vnd.ms-word.document.12";

                #region Document SaveOption
                //Save as Html format
                if (Group1 == "WordDoc")
                {
                    type = FormatType.Doc;
                    filename = output + ".doc";
                    contenttype = "application/msword";
                }
                //Save as .xml format
                else if (Group1 == "WordML")
                {
                    type = FormatType.WordML;
                    filename = output + ".xml";
                    contenttype = "application/msword";
                }
                //Save as Rtf format
                else if (Group1 == "RTF")
                {
                    type = FormatType.Rtf;
                    filename = output + ".rtf";
                    contenttype = "application/vnd.ms-word.document.12";
                }
                #endregion Document SaveOption

                MemoryStream ms = new MemoryStream();
                document.Save(ms, type);
                document.Close();
                ms.Position = 0;
                return File(ms, contenttype, filename);
            }
            catch
            {
                Message =
                    string.Format(
                        "The input document could not be processed completely, Could you please email the document to support@syncfusion.com for troubleshooting.");
            }
        }

        return null;
        // return View();
    }
    private Stream GetMarkdownDocument()
    {
        if (Request.Form.Files != null && Request.Form.Files.Count != 0)
        {
            // Gets the extension from file.
            string extension = Path.GetExtension(Request.Form.Files[0].FileName).ToLower();

            // Compares extension with supported extensions.
            if (extension == ".md")
            {
                MemoryStream stream = new MemoryStream();
                Request.Form.Files[0].CopyTo(stream);
                return stream;
            }
            else
            {
                Message = string.Format("Please choose Markdown format document to convert to Word");
                return null;
            }
        }
        else
        {
            //Opens an existing document from stream through constructor of `WordDocument` class
            FileStream fileStreamPath = new FileStream(_hostingEnvironment.WebRootPath + @"/Markdown/MarkdownToWord.md", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            return fileStreamPath;
        }
    }
}