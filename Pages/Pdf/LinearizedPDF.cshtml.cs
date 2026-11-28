using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Parsing;

namespace EJ2CoreSampleBrowser.Pages.Pdf;

public class LinearizedPDF : PageModel
{
    public void OnGet()
    {

    }
    private readonly IWebHostEnvironment _hostingEnvironment;
    public string Message { get; set; }
    public LinearizedPDF(IWebHostEnvironment hostingEnvironment)
    {
        _hostingEnvironment = hostingEnvironment;
    }
    public ActionResult OnPost(string linearizePDF, IFormFile file)
    {
        string dataPath = _hostingEnvironment.WebRootPath + @"/PDF/";
        Stream inputStream;
        string fileName;

        if (file != null && file.Length > 0)
        {
            // FILE SIZE LIMIT (10 MB)
            const long MAX_FILE_SIZE = 10 * 1024 * 1024;
            if (file.Length > MAX_FILE_SIZE)
            {
                Message = string.Format("The uploaded PDF file exceeds the maximum allowed size of 10 MB. File size: {0:F2} MB.", file.Length / (1024.0 * 1024.0));
                return Page();
            }

            inputStream = file.OpenReadStream();
            fileName = Path.GetFileName(file.FileName);
        }
        else
        {
            inputStream = new FileStream(dataPath + "PDF_Succinctly.pdf", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            fileName = "PDF_Succinctly.pdf";
        }

        //Load the existing PDF document
        PdfLoadedDocument document = new PdfLoadedDocument(inputStream);

        //Linearize the PDF document for optimized web viewing
        document.FileStructure.IsLinearized = true;

        //Save linearized PDF document
        MemoryStream stream = new MemoryStream();

        document.Save(stream);

        //Close the PDF document
        document.Close(true);
        inputStream.Dispose();

        stream.Position = 0;

        //Download the PDF document in the browser.
        FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
        fileStreamResult.FileDownloadName = fileName;
        return fileStreamResult;
    }
}
