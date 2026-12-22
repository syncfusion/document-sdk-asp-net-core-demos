using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;

namespace EJ2CoreSampleBrowser.Pages.Word;

public class WordtoEPUB : PageModel
{
    public void OnGet()
    {

    }
    public string Message { get; set; }
    public ActionResult OnPost(string button)
    {
        if (button == null)
            return null;
        if (Request.Form.Files != null && Request.Form.Files.Count != 0)
        {
            // Gets the extension from file.
            string extension = Path.GetExtension(Request.Form.Files[0].FileName).ToLower();

            // Compares extension with supported extensions.
            if (extension == ".doc" || extension == ".docx" || extension == ".rtf" || extension == ".dot" || extension == ".dotm" || extension == ".dotx" || extension == ".docm" || extension == ".xml")
            {
                try
                {
                    string filename = Path.GetFileNameWithoutExtension(Request.Form.Files[0].FileName) + ".epub";
                    using (MemoryStream stream = new MemoryStream())
                    {
                        Request.Form.Files[0].CopyTo(stream);
                        stream.Position = 0;
                        //Opens an existing document from stream through constructor of WordDocument class
                        using (WordDocument document = new WordDocument(stream, FormatType.Automatic))
                        {
                            //Saves the document to MemoryStream
                            MemoryStream outputStream = new MemoryStream();
                            document.Save(outputStream, FormatType.EPub);
                            outputStream.Position = 0;
                            return File(outputStream, "application/epub+zip", filename);
                        }
                    }
                }
                catch
                {
                    Message = string.Format("The input document could not be processed completely, Could you please email the document to support@syncfusion.com for troubleshooting.");
                }
            }
            else
            {
                Message = string.Format("Please choose Word format document to convert to EPUB");
            }
        }
        else
        {
            Message = string.Format("Browse a Word document and then click the button to convert as an EPUB document");
        }
        return null;
    }
}
