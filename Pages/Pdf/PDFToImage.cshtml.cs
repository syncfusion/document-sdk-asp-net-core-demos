using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Syncfusion.PdfToImageConverter;

namespace EJ2CoreSampleBrowser.Pages.Pdf;

public class PDFToImage : PageModel
{
    public void OnGet()
    {
        
    }

    public string Message = "";
    public IActionResult OnPost(string button)
    {
        if (button == null)
            return null;
            // return View();
        Stream stream = GetPDFDocument();
        if (stream != null)
        {
            PdfToImageConverter imageConverter = new PdfToImageConverter(stream);
            Stream outputStream = new MemoryStream();
            if (imageConverter.PageCount > 0)
            {
                outputStream = imageConverter.Convert(0, false, false);
                outputStream.Position = 0;
                FileStreamResult fileStreamResult = new FileStreamResult(outputStream, "image/png");
                fileStreamResult.FileDownloadName = "Sample.png";
                return fileStreamResult;
            }
        }

        return null;
        // return View();
    }
    private Stream GetPDFDocument()
    {
        if (Request.Form.Files != null && Request.Form.Files.Count != 0)
        {
            MemoryStream stream = new MemoryStream();
            Request.Form.Files[0].CopyTo(stream);
            return stream;
        }
        else
        {
            return null;
        }
    }
}