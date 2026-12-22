using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Drawing;
namespace EJ2CoreSampleBrowser.Pages.Pdf;

public class SVGToPDF : PageModel
{
    public void OnGet()
    {

    }
    private readonly IWebHostEnvironment _hostingEnvironment;
    public string Message { get; set; }
    public SVGToPDF(IWebHostEnvironment hostingEnvironment)
    {
        _hostingEnvironment = hostingEnvironment;
    }
    public ActionResult OnPost(string createPDF)
    {
        if (string.IsNullOrEmpty(createPDF))
            return Page();

        Stream stream = GetSvgDocument();
        try
        {
            //Convert the SVG file to PDF template.
            SvgConverter converter = new SvgConverter();
            PdfTemplate temp = converter.Convert(stream);

            //Create a new PDF document and draw the PDF template to the page.
            PdfDocument document = new PdfDocument();
            document.PageSettings.Margins.All = 0;
            document.PageSettings.Size = new SizeF(temp.Width, temp.Height);
            PdfPage page = document.Pages.Add();

            //Draw the PDF template to the page.
            page.Graphics.DrawPdfTemplate(temp, new PointF(0, 0), new SizeF(temp.Width, temp.Height));

            //Save PDF document
            MemoryStream ms = new MemoryStream();

            document.Save(ms);

            //Close the PDF document
            document.Close(true);

            ms.Position = 0;

            //Download the PDF document in the browser.
            FileStreamResult fileStreamResult = new FileStreamResult(ms, "application/pdf");
            fileStreamResult.FileDownloadName = "SVGToPDF.pdf";
            return fileStreamResult;
        }
        catch
        {
            Message = string.Format("The input document could not be processed completely, Could you please email the file to support@syncfusion.com for troubleshooting.");
            return Page();
        }
        finally
        {
            stream?.Dispose();
        }
    }
    private Stream GetSvgDocument()
    {
        if (Request.Form.Files != null && Request.Form.Files.Count != 0)
        {
            // FILE SIZE LIMIT (10 MB)
            const long MAX_FILE_SIZE = 10 * 1024 * 1024;

            IFormFile file = Request.Form.Files[0];

            // Check file size
            if (file.Length > MAX_FILE_SIZE)
            {
                Message = string.Format("The uploaded SVG file exceeds the maximum allowed size of 10 MB. File size: {0:F2} MB.", file.Length / (1024.0 * 1024.0));
                return null;
            }

            // Gets the extension from file.
            string extension = Path.GetExtension(file.FileName).ToLower();

            // Compares extension with supported extensions.
            if (extension == ".svg")
            {
                MemoryStream stream = new MemoryStream();
                file.CopyTo(stream);
                stream.Position = 0;
                return stream;
            }
            else
            {
                Message = string.Format("Please choose SVG format file to convert to PDF");
                return null;
            }
        }
        else
        {
            string dataPath = _hostingEnvironment.WebRootPath + @"/PDF/";

            //Load SVG file to stream
            return new FileStream(dataPath + "SVGtoPDF.svg", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        }
    }
}