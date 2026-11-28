using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.Presentation;
using Syncfusion.PresentationRenderer;
using System.IO;

namespace EJ2CoreSampleBrowser.Pages.PowerPoint;

public class PPTXToMarkdown : PageModel
{
    public void OnGet()
    {
        
    }

    public string Message { get; set; }
    private readonly IWebHostEnvironment _hostingEnvironment;

    public PPTXToMarkdown(IWebHostEnvironment hostingEnvironment)
    {
        _hostingEnvironment = hostingEnvironment;
    }

    public ActionResult OnPost(string button)
    {
        if (button == null)
            return null;
        
        Stream stream = GetPresentationDocument();
        if (stream != null)
        {
            try
            {
                string output = (Request.Form.Files != null && Request.Form.Files.Count != 0) ? Path.GetFileNameWithoutExtension(Request.Form.Files[0].FileName) : "PPTXToMarkdown";
                
                IPresentation presentation = Presentation.Open(stream);
                stream.Dispose();
                stream = null;
                // Initialize PresentationRenderer to preserve drawing elements such as charts, SmartArt, OLE objects, text boxes, shapes, and group shapes.
                presentation.PresentationRenderer = new PresentationRenderer();
                MemoryStream fileStream = new MemoryStream();
                // Convert PowerPoint to Markdown
                presentation.Save(fileStream, FormatType.Markdown);
                fileStream.Position = 0;           
                presentation.Close();
                return File(fileStream, "text/markdown", output + ".md");
            }
            catch
            {
                Message = string.Format("The input document could not be processed completely, Could you please email the document to support@syncfusion.com for troubleshooting.");
            }
        }

        return null;
    }

    private Stream GetPresentationDocument()
    {
        if (Request.Form.Files != null && Request.Form.Files.Count != 0)
        {
            // Gets the extension from file.
            string extension = Path.GetExtension(Request.Form.Files[0].FileName).ToLower();

            // Compares extension with supported extensions.
            if (extension == ".pptx")
            {
                FileStream fileStream = new FileStream("Input.pptx", FileMode.Create);
                Request.Form.Files[0].CopyTo(fileStream);
                fileStream.Position = 0;
                return fileStream;
            }
            else
            {
                Message = string.Format("Please choose PowerPoint Presentation document (PPTX) to convert to Markdown");
                return null;
            }
        }
        else
        {
            //Opens an existing document from stream
            FileStream fileStreamPath = new FileStream(_hostingEnvironment.WebRootPath + @"/PowerPoint/PPTXToMarkdown.pptx", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            return fileStreamPath;
        }
    }
}