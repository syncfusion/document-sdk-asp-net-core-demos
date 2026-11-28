using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SkiaSharp;
using Syncfusion.Presentation;
using System.IO;

namespace EJ2CoreSampleBrowser.Pages.Markdown;

public class MarkdownToPPTXConverter : PageModel
{
    public void OnGet()
    {
        
    }

    public string Message { get; set; }
    private readonly IWebHostEnvironment _hostingEnvironment;

    public MarkdownToPPTXConverter(IWebHostEnvironment hostingEnvironment)
    {
        _hostingEnvironment = hostingEnvironment;
    }

    public ActionResult OnPost(string button)
    {
        if (button == null)
            return null;

        Stream stream = GetMarkdownDocument();
        if (stream != null)
        {
            try
            {
                string output = (Request.Form.Files != null && Request.Form.Files.Count != 0) ? Path.GetFileNameWithoutExtension(Request.Form.Files[0].FileName) : "MarkdownToPPTX";
                IPresentation presentation = Presentation.Open(stream);
                stream.Dispose();
                stream = null;
                MemoryStream pptxStream = new MemoryStream();
                // Convert Markdown to PowerPoint
                presentation.Save(pptxStream);
                pptxStream.Position = 0;
                presentation.Close();

                return File(pptxStream, "application/vnd.openxmlformats-officedocument.presentationml.presentation", output + ".pptx");
            }
            catch
            {
                Message = string.Format("The input document could not be processed completely, Could you please email the document to support@syncfusion.com for troubleshooting.");
            }
        }

        return null;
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
                FileStream fileStream = new FileStream("Input.md", FileMode.Create);
                Request.Form.Files[0].CopyTo(fileStream);
                return fileStream;
            }
            else
            {
                Message = string.Format("Please choose Markdown format document to convert to PowerPoint Presentation");
                return null;
            }
        }
        else
        {
            //Opens an existing Markdown document from stream
            FileStream fileStreamPath = new FileStream(_hostingEnvironment.WebRootPath + @"/Markdown/MarkdownToPPTX.md", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            return fileStreamPath;
        }
    }
}