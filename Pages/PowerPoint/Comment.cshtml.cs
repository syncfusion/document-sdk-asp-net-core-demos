using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Syncfusion.Presentation;
using Syncfusion.OfficeChart;

namespace EJ2CoreSampleBrowser.Pages.PowerPoint;

public class Comment : PageModel
{
    public void OnGet()
    {
        
    }
    private readonly IWebHostEnvironment _hostingEnvironment;

    public Comment(IWebHostEnvironment hostingEnvironment)
    {
        _hostingEnvironment = hostingEnvironment;
    }
    [HttpPost]
    public ActionResult OnPost(string button)
    {
        if (button == null)
            return null;
            // return View();
        string basePath = _hostingEnvironment.WebRootPath;
        IPresentation presentation = Presentation.Open(basePath + @"/PowerPoint/Images.pptx");
        AddModernComments(presentation);

        MemoryStream ms = new MemoryStream();

        //Saves the presentation to the memory stream.
        presentation.Save(ms);
        //Set the position of the stream to beginning.
        ms.Position = 0;

        //Initialize the file stream to download the presentation.
        FileStreamResult fileStreamResult = new FileStreamResult(ms, "application/vnd.openxmlformats-officedocument.presentationml.presentation");
        //Set the file name.
        fileStreamResult.FileDownloadName = "Comment.pptx";

        return fileStreamResult;
    }

    private void AddModernComments(IPresentation presentation)
    {
        #region Slide 1

        ISlide slide1 = presentation.Slides[0];
        IShape shape1 = (IShape)slide1.Shapes[0];
        shape1.Left = 1.27 * 72;
        shape1.Top = 0.85 * 72;
        shape1.Width = 10.86 * 72;
        shape1.Height = 3.74 * 72;

        //Adds modern comment to particular slide item.
        IComment shapeComment = slide1.Comments.Add(0.5, 0.04, "Author1", "A1",
            "Fill the background of the shape with Blue color.", DateTime.Now, shape1);

        string shapeText = "Essential Presentation Library";
        string selectedText = "Essential Presentation";
        int expectedSelectionStart = shapeText.IndexOf(selectedText, StringComparison.Ordinal);

        ITextBody textFrame = shape1.TextBody;
        IParagraph paragraph = textFrame.Paragraphs[0];
        paragraph.HorizontalAlignment = HorizontalAlignmentType.Left;
        paragraph.Text = shapeText;
        paragraph.Font.CapsType = TextCapsType.All;
        paragraph.Font.FontName = "Calibri Light (Headings)";
        paragraph.Font.FontSize = 54;
        paragraph.Font.Color = ColorObject.Black;

        //Adds modern comment to particular text.
        IComment textComment = slide1.Comments.Add(0.5, 0.04, "Author1", "A1",
           "Essential Presentation is available from 13.1 versions of Essential Studio.", DateTime.Now, shape1);
        textComment.TextSelectionStart = expectedSelectionStart;
        textComment.TextSelectionLength = selectedText.Length;
        
        //Author2 add reply to a parent comment.
        IComment replyComment = slide1.Comments.Add("Author2", "A2", "Does it support rendering of slides as images or PDF?", DateTime.Now,
            textComment);
        //Author1 add reply to a parent comment.
        slide1.Comments.Add("Author1", "A1", "Yes, you may render slides as images and PDF.", DateTime.Now, textComment);
        
        //Marks the comment status as Resolved.
        textComment.ModernCommentStatus = ModernCommentStatus.Resolved;

        string basePath = _hostingEnvironment.WebRootPath;
        //Create an instance for the image as a stream.
        FileStream imageStream =
            new FileStream(basePath + @"/PowerPoint/CycleLogo.jpg", FileMode.Open, FileAccess.Read);
        //Add a picture to the shape collection.
        IPicture picture = slide1.Shapes.AddPicture(imageStream, 608, 355, 328, 123);

        //Add comment to the slide item - Image.
        IComment pictureComment = slide1.Comments.Add(0.5, 0.04, "Author1", "A1",
           "Replace the current image with 'Person with Tab' image", DateTime.Now, picture);

        #endregion

        #region Slide2

        ISlide slide2 = presentation.Slides.Add(SlideLayoutType.Blank);

        IPresentationChart chart = slide2.Shapes.AddChart(230, 80, 500, 400);

        //Specifies the chart title

        chart.ChartTitle = "Sales Analysis";

        //Sets chart data - Row1

        chart.ChartData.SetValue(1, 2, "Jan");

        chart.ChartData.SetValue(1, 3, "Feb");

        chart.ChartData.SetValue(1, 4, "March");

        //Sets chart data - Row2

        chart.ChartData.SetValue(2, 1, 2010);

        chart.ChartData.SetValue(2, 2, 60);

        chart.ChartData.SetValue(2, 3, 70);

        chart.ChartData.SetValue(2, 4, 80);

        //Sets chart data - Row3

        chart.ChartData.SetValue(3, 1, 2011);

        chart.ChartData.SetValue(3, 2, 80);

        chart.ChartData.SetValue(3, 3, 70);

        chart.ChartData.SetValue(3, 4, 60);

        //Sets chart data - Row4

        chart.ChartData.SetValue(4, 1, 2012);

        chart.ChartData.SetValue(4, 2, 60);

        chart.ChartData.SetValue(4, 3, 70);

        chart.ChartData.SetValue(4, 4, 80);

        //Creates a new chart series with the name

        IOfficeChartSerie serieJan = chart.Series.Add("Jan");

        //Sets the data range of chart serie – start row, start column, end row, end column

        serieJan.Values = chart.ChartData[2, 2, 4, 2];

        //Creates a new chart series with the name

        IOfficeChartSerie serieFeb = chart.Series.Add("Feb");

        //Sets the data range of chart serie – start row, start column, end row, end column

        serieFeb.Values = chart.ChartData[2, 3, 4, 3];

        //Creates a new chart series with the name

        IOfficeChartSerie serieMarch = chart.Series.Add("March");

        //Sets the data range of chart series – start row, start column, end row, end column

        serieMarch.Values = chart.ChartData[2, 4, 4, 4];

        //Sets the data range of the category axis

        chart.PrimaryCategoryAxis.CategoryLabels = chart.ChartData[2, 1, 4, 1];

        //Specifies the chart type

        chart.ChartType = OfficeChartType.Column_Clustered_3D;

        //Add comment to the slide item - Chart.
        slide2.Comments.Add(0.35, 0.04, "Author2", "A2", "Do all 3D-chart types support in Presentation library?",
            DateTime.Now, slide2.Shapes[0]);

        #endregion
    }
}