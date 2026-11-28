using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Microsoft.AspNetCore.Mvc;
using Syncfusion.Drawing;

namespace EJ2CoreSampleBrowser.Pages.Pdf;

public class RTLSupport : PageModel
{
    public void OnGet()
    {
        
    }
    private readonly IWebHostEnvironment _hostingEnvironment;
    public RTLSupport(IWebHostEnvironment hostingEnvironment)
    {
        _hostingEnvironment = hostingEnvironment;
    }

    public ActionResult OnPost(string InsideBrowser)
    {
        string basePath = _hostingEnvironment.WebRootPath;
        string dataPath = string.Empty;
        dataPath = basePath + @"/PDF/";

        //Create a new PDF document
        PdfDocument document = new PdfDocument();

        //Add a page
        PdfPage page = document.Pages.Add();

        //Create font
        FileStream fontFileStream = new FileStream(dataPath + "NotoNaskhArabic-Regular.ttf", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        PdfFont font = new PdfTrueTypeFont(fontFileStream, 13);

        FileStream fontFileStream1 = new FileStream(dataPath + "NotoSansHebrew-Medium.ttf", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        PdfFont font1 = new PdfTrueTypeFont(fontFileStream1, 13);

        //Read the text from text file
        FileStream rtlText = new FileStream(dataPath + "arabic.txt", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        StreamReader reader = new StreamReader(rtlText, System.Text.Encoding.Unicode);

        FileStream rtlText1 = new FileStream(dataPath + "hebrew.txt", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        StreamReader reader1 = new StreamReader(rtlText1, System.Text.Encoding.Unicode);
        string text = reader.ReadToEnd();
        reader.Dispose();

        string text1 = reader1.ReadToEnd();
        reader1.Dispose();

        //Create a brush
        PdfBrush brush = new PdfSolidBrush(new PdfColor(0, 0, 0));
        PdfPen pen = new PdfPen(new PdfColor(0, 0, 0));
        SizeF clipBounds = page.Graphics.ClientSize;
        RectangleF rect = new RectangleF(0, 0, clipBounds.Width, clipBounds.Height);
        RectangleF rect1 = new RectangleF(0, 240, clipBounds.Width, clipBounds.Height);

        //Set the property for RTL text
        PdfStringFormat format = new PdfStringFormat();
        format.TextDirection = PdfTextDirection.RightToLeft;
        format.Alignment = PdfTextAlignment.Right;
        format.ParagraphIndent = 35f;

        //Draw text.
        page.Graphics.DrawString(text, font, brush, rect, format);
        page.Graphics.DrawString(text1, font1, brush, rect1, format);
        MemoryStream stream = new MemoryStream();
        document.Save(stream);
        document.Close();
        stream.Position = 0;
        //Download the PDF document in the browser.
        FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
        fileStreamResult.FileDownloadName = "RTLText.pdf";
        return fileStreamResult;
    }
}