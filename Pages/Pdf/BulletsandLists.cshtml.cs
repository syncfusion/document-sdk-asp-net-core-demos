using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Pdf.Lists;
using Microsoft.AspNetCore.Mvc;
using Syncfusion.Drawing;

namespace EJ2CoreSampleBrowser.Pages.Pdf;

public class BulletsandLists : PageModel
{
    public void OnGet()
    {
        
    }
    private readonly IWebHostEnvironment _hostingEnvironment;
    public BulletsandLists(IWebHostEnvironment hostingEnvironment)
    {
        _hostingEnvironment = hostingEnvironment;
    }

    public ActionResult OnPost(string InsideBrowser)
    {
        //Create a new PDF document
        PdfDocument document = new PdfDocument();
        document.PageSettings.Margins.All = 40;

        //Add a page
        PdfPage page = document.Pages.Add();
        PdfGraphics graphics = page.Graphics;
        float pageWidth = graphics.ClientSize.Width;
        float pageHeight = graphics.ClientSize.Height;
        float contentWidth = pageWidth - 70;

        //Fonts
        PdfFont titleFont = new PdfStandardFont(PdfFontFamily.Helvetica, 20, PdfFontStyle.Bold);
        PdfFont subtitleFont = new PdfStandardFont(PdfFontFamily.Helvetica, 10, PdfFontStyle.Regular);
        PdfFont sectionFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12, PdfFontStyle.Bold);
        PdfFont listFont = new PdfStandardFont(PdfFontFamily.Helvetica, 10, PdfFontStyle.Regular);
        PdfFont nestedListFont = new PdfStandardFont(PdfFontFamily.Helvetica, 9, PdfFontStyle.Italic);
        PdfFont badgeFont = new PdfStandardFont(PdfFontFamily.Helvetica, 8, PdfFontStyle.Bold);
        PdfFont footerFont = new PdfStandardFont(PdfFontFamily.Helvetica, 8, PdfFontStyle.Italic);

        //Brushes
        PdfBrush whiteBrush = new PdfSolidBrush(new PdfColor(255, 255, 255));
        PdfBrush blackBrush = new PdfSolidBrush(new PdfColor(0, 0, 0));
        PdfBrush darkBlueBrush = new PdfSolidBrush(new PdfColor(24, 74, 124));
        PdfBrush tealBrush = new PdfSolidBrush(new PdfColor(0, 121, 107));
        PdfBrush darkGrayBrush = new PdfSolidBrush(new PdfColor(55, 55, 55));
        PdfBrush pageBackgroundBrush = new PdfSolidBrush(new PdfColor(248, 251, 250));
        PdfBrush headerBackgroundBrush = new PdfSolidBrush(new PdfColor(19, 78, 94));
        PdfBrush lightTealBrush = new PdfSolidBrush(new PdfColor(223, 242, 239));
        PdfBrush paleBlueBrush = new PdfSolidBrush(new PdfColor(230, 240, 248));
        PdfBrush footerBackgroundBrush = new PdfSolidBrush(new PdfColor(231, 243, 241));
        PdfBrush decorativeTealBrush = new PdfSolidBrush(new PdfColor(26, 148, 132));
        PdfBrush decorativeBlueBrush = new PdfSolidBrush(new PdfColor(54, 116, 166));

        //Pens
        PdfPen borderPen = new PdfPen(new PdfColor(195, 219, 216), 0.75f);
        PdfPen badgePen = new PdfPen(new PdfColor(0, 121, 107), 0.5f);

        //Brochure background and decorative elements
        graphics.DrawRectangle(pageBackgroundBrush, new RectangleF(0, 0, pageWidth, pageHeight));
        graphics.DrawRectangle(headerBackgroundBrush, new RectangleF(0, 0, pageWidth, 100));
        graphics.DrawRectangle(decorativeTealBrush, new RectangleF(0, 100, 8, pageHeight - 100));
        graphics.DrawEllipse(decorativeTealBrush, new RectangleF(pageWidth - 88, -28, 112, 112));
        graphics.DrawEllipse(decorativeBlueBrush, new RectangleF(pageWidth - 51, 48, 46, 46));
        graphics.DrawEllipse(lightTealBrush, new RectangleF(pageWidth - 112, 63, 21, 21));
        graphics.DrawRectangle(decorativeTealBrush, new RectangleF(8, 100, pageWidth - 8, 4));

        //Header content
        graphics.DrawString("SMART TRAVEL PLANNER", titleFont, whiteBrush, new RectangleF(28, 22, pageWidth - 155, 28));
        graphics.DrawString("Plan with confidence. Pack with purpose. Travel responsibly.", subtitleFont, lightTealBrush, new RectangleF(29, 58, pageWidth - 175, 20));

        //Layout configuration
        PdfStringFormat listFormat = new PdfStringFormat();
        listFormat.LineSpacing = 4f;
        float sectionGap = 10;
        float sectionHeadingHeight = 24;
        float currentY = 120;

        //Section 1: Before You Travel
        DrawSectionHeading(graphics, "01", "Before You Travel", currentY, pageWidth, contentWidth, paleBlueBrush, borderPen, badgePen, tealBrush, whiteBrush, darkBlueBrush, badgeFont, sectionFont, sectionHeadingHeight);
        currentY += sectionHeadingHeight + 8;
        PdfOrderedList preparationList = new PdfOrderedList();
        preparationList.Marker.Style = PdfNumberStyle.Numeric;
        preparationList.Marker.Brush = blackBrush;
        preparationList.Font = listFont;
        preparationList.Brush = blackBrush;
        preparationList.StringFormat = listFormat;
        preparationList.Indent = 15;
        preparationList.TextIndent = 10;
        preparationList.Items.Add("Choose the destination and confirm the travel dates.");
        preparationList.Items.Add("Prepare a realistic budget for transport, accommodation, food, and activities.");
        preparationList.Items.Add("Book transportation and accommodation in advance.");
        preparationList.Items.Add("Verify identification documents, permits, and destination requirements.");
        preparationList.Items.Add("Create a flexible itinerary and share it with a trusted contact.");
        PdfLayoutResult result = preparationList.Draw(page, new RectangleF(42, currentY, pageWidth - 72, pageHeight - currentY));
        currentY = result.Bounds.Y + result.Bounds.Height + sectionGap;

        //Section 2: Packing Essentials
        DrawSectionHeading(graphics, "02", "Packing Essentials", currentY, pageWidth, contentWidth, lightTealBrush, borderPen, badgePen, tealBrush, whiteBrush, darkBlueBrush, badgeFont, sectionFont, sectionHeadingHeight);
        currentY += sectionHeadingHeight + 8;
        PdfUnorderedList packingList = new PdfUnorderedList();
        packingList.Marker.Style = PdfUnorderedMarkerStyle.Disk;
        packingList.Marker.Brush = blackBrush;
        packingList.Font = listFont;
        packingList.Brush = blackBrush;
        packingList.StringFormat = listFormat;
        packingList.Indent = 15;
        packingList.TextIndent = 10;
        packingList.Items.Add("Travel documents");
        packingList.Items.Add("Clothing and personal items");
        packingList.Items.Add("Technology and accessories");

        //Nested lists for each category
        string[][] packingItems =
        {
            new[] { "Passport, identification card, and required permits", "Transportation and accommodation confirmations", "Emergency contacts and travel insurance details" },
            new[] { "Weather-appropriate and comfortable clothing", "Reusable water bottle and personal care essentials", "Compact first-aid supplies and required medication" },
            new[] { "Mobile phone, charger, and portable power bank", "Universal travel adapter and charging cables", "Offline maps, digital tickets, and document backups" }
        };
        for (int i = 0; i < packingItems.Length; i++)
        {
            PdfUnorderedList subList = new PdfUnorderedList();
            subList.Marker.Style = PdfUnorderedMarkerStyle.Circle;
            subList.Marker.Brush = darkGrayBrush;
            subList.Font = nestedListFont;
            subList.Brush = darkGrayBrush;
            subList.StringFormat = listFormat;
            subList.Indent = 22;
            subList.TextIndent = 10;
            foreach (string item in packingItems[i])
            {
                subList.Items.Add(item);
            }
            packingList.Items[i].SubList = subList;
        }
        result = packingList.Draw(page, new RectangleF(42, currentY, pageWidth - 72, pageHeight - currentY));
        currentY = result.Bounds.Y + result.Bounds.Height + sectionGap;

        //Section 3: Travel Responsibly
        DrawSectionHeading(graphics, "03", "Travel Responsibly", currentY, pageWidth, contentWidth, paleBlueBrush, borderPen, badgePen, tealBrush, whiteBrush, darkBlueBrush, badgeFont, sectionFont, sectionHeadingHeight);
        currentY += sectionHeadingHeight + 8;
        string[] responsibleTravelItems =
        {
            "Support local businesses, guides, markets, and community-based experiences.",
            "Carry reusable essentials and avoid unnecessary single-use items.",
            "Respect local customs, public spaces, wildlife, and natural environments.",
            "Use public transportation, shared mobility, or walking whenever practical."
        };

        //Draw the items with a custom image marker
        string imagePath = Path.Combine(_hostingEnvironment.WebRootPath, "PDF", "travel-marker.png");
        using (FileStream imageStream = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        {
            PdfImage markerImage = PdfImage.FromStream(imageStream);
            float markerSize = 16;
            float markerX = 46;
            float textX = 70;
            float itemHeight = 25;
            foreach (string item in responsibleTravelItems)
            {
                graphics.DrawImage(markerImage, new RectangleF(markerX, currentY, markerSize, markerSize));
                graphics.DrawString(item, listFont, blackBrush, new RectangleF(textX, currentY, pageWidth - textX - 24, itemHeight));
                currentY += itemHeight;
            }
        }

        //Footer
        graphics.DrawRectangle(footerBackgroundBrush, new RectangleF(8, pageHeight - 42, pageWidth - 8, 42));
        graphics.DrawRectangle(decorativeTealBrush, new RectangleF(8, pageHeight - 42, pageWidth - 8, 1));
        graphics.DrawString("Good planning creates more time for meaningful experiences.", footerFont, darkBlueBrush, new RectangleF(28, pageHeight - 27, pageWidth - 90, 15));

        //Save the PDF to the MemoryStream
        MemoryStream ms = new MemoryStream();
        document.Save(ms);

        //If the position is not set to '0' then the PDF will be empty.
        ms.Position = 0;

        //Close the PDF document.
        document.Close(true);

        //Download the PDF document in the browser.
        FileStreamResult fileStreamResult = new FileStreamResult(ms, "application/pdf");
        fileStreamResult.FileDownloadName = "BulletsAndLists.pdf";
        return fileStreamResult;
    }

    //Draws a section heading with a numbered badge and title
    private static void DrawSectionHeading(PdfGraphics graphics, string number, string title, float y, float pageWidth, float contentWidth,
        PdfBrush backgroundBrush, PdfPen borderPen, PdfPen badgePen, PdfBrush tealBrush, PdfBrush whiteBrush, PdfBrush titleBrush,
        PdfFont badgeFont, PdfFont sectionFont, float headingHeight)
    {
        DrawRoundedRectangle(graphics, new RectangleF(25, y, pageWidth - 50, headingHeight), 5, borderPen, backgroundBrush);
        DrawRoundedRectangle(graphics, new RectangleF(30, y + 4, 28, 16), 4, badgePen, tealBrush);
        graphics.DrawString(number, badgeFont, whiteBrush, new RectangleF(37, y + 7, 17, 10));
        graphics.DrawString(title, sectionFont, titleBrush, new RectangleF(67, y + 5, contentWidth - 45, 16));
    }

    //Draws a rectangle with rounded corners
    private static void DrawRoundedRectangle(PdfGraphics graphics, RectangleF bounds, float radius, PdfPen pen, PdfBrush brush)
    {
        float d = radius * 2;
        PdfPath path = new PdfPath();
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        graphics.DrawPath(pen, brush, path);
    }
}
