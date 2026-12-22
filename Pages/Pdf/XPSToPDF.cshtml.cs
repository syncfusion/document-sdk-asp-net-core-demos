using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Syncfusion.Pdf;
using Syncfusion.XPS;
namespace EJ2CoreSampleBrowser.Pages.Pdf;

public class XPSToPDF : PageModel
{
    public void OnGet()
    {
        
    }
    private readonly IWebHostEnvironment _hostingEnvironment;
    public XPSToPDF(IWebHostEnvironment hostingEnvironment)
    {
        _hostingEnvironment = hostingEnvironment;
    }
    public ActionResult OnPost(string createPDF)
    {
        string dataPath = _hostingEnvironment.WebRootPath + @"/PDF/";

        //Load XPS file to stream
        FileStream inputStream = new FileStream(dataPath + "XPStoPDF.xps", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);

        XPSToPdfConverter converter = new XPSToPdfConverter();

        //Convert XPS document into PDF document
        PdfDocument document = converter.Convert(inputStream);

        //Save PDF document
        MemoryStream stream = new MemoryStream();

        document.Save(stream);

        //Close the PDF document
        document.Close(true);

        stream.Position = 0;

        //Download the PDF document in the browser.
        FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
        fileStreamResult.FileDownloadName = "XPSToPDF.pdf";
        return fileStreamResult;
    }
}