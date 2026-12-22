using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.EJ2.Notifications;
using Syncfusion.Presentation;
namespace EJ2CoreSampleBrowser.Pages.PowerPoint;

public class UpdatePlaceholders : PageModel
{
    public void OnGet()
    {
    }
    public string Message { get; set; }
    private readonly IWebHostEnvironment _hostingEnvironment;
    public UpdatePlaceholders(IWebHostEnvironment hostingEnvironment)
    {
        _hostingEnvironment = hostingEnvironment;
    }
    [HttpPost]
    public ActionResult OnPost(string button, string customerName, string price,
        string updateImagepath)
    {
        if (button == null)
            return null;
        //Retrieve the current application environment.
        //Open the existing presentation.
        string basePath = _hostingEnvironment.WebRootPath;
        string dataPath = basePath + @"/PowerPoint/UpdatePlaceholders.pptx";
        string contenttype = "application/vnd.openxmlformats-officedocument.presentationml.presentation";
        FileStream fileStreamInput = new FileStream(dataPath, FileMode.Open, FileAccess.Read);
        if (button == "View Input Template")
            return File(fileStreamInput, contenttype, "Input Template Placeholder.pptx");
        try
        {
            IPresentation presentation = Presentation.Open(dataPath);
            fileStreamInput.Dispose();
            fileStreamInput = null;
            // Maintain placeholder keys and their replacement values as arrays
            string[] placeholders = { "{CustomerName}", "{Price}" };
            string[] replacementValues = { customerName, price };

            // Iterate through the placeholder array and perform replacement in a single loop
            for (int index = 0; index < placeholders.Length; index++)
            {
                //Finds all the occurrences of a particular text in the PowerPoint presentation
                ITextSelection[] textSelections = presentation.FindAll(placeholders[index], false, false);
                foreach (ITextSelection textSelection in textSelections)
                {
                    //Gets the found text as a single text part
                    ITextPart textPart = textSelection.GetAsOneTextPart();
                    //Replaces the text
                    textPart.Text = replacementValues[index];
                }
            }
            // Iterate through all slides in the presentation
            foreach (ISlide slide in presentation.Slides)
            {
                // Iterate through each shape in the slide
                for (int i = 0; i < slide.Shapes.Count; i++)
                {
                    IShape shape = slide.Shapes[i] as IShape;
                    // Check for picture with specific alt text
                    if (shape.SlideItemType is SlideItemType.Placeholder && shape.PlaceholderFormat.Type == PlaceholderType.Picture)
                    {
                        // Check if the picture has the specific alt text
                        if (shape.Description == "{ProfileImage}")
                        {
                            // Replace the image
                            Stream pictureStream = GetImage();
                            if (pictureStream != null)
                            {
                                MemoryStream memoryStream = new MemoryStream();
                                pictureStream.CopyTo(memoryStream);
                                slide.Shapes.AddPicture(memoryStream, shape.Left, shape.Top, shape.Width, shape.Height);
                                slide.Shapes.Remove(shape);
                                // Close the picture stream
                                pictureStream.Dispose();
                                memoryStream.Close();
                            }
                        }
                    }
                }
            }
            MemoryStream ms = new MemoryStream();
            //Saves the presentation to the memory stream.
            presentation.Save(ms);
            //Set the position of the stream to beginning.
            ms.Position = 0;
            //Initialize the file stream to download the presentation.
            FileStreamResult fileStreamResult = new FileStreamResult(ms,
                "application/vnd.openxmlformats-officedocument.presentationml.presentation");
            //Set the file name.
            fileStreamResult.FileDownloadName = "UpdatePlaceholders.pptx";
            return fileStreamResult;
        }
        catch (Exception)
        {
        }
        return null;
    }
    /// <summary>
    /// This method will returns the Input image or the Default image as Stream
    /// </summary>
    private Stream GetImage()
    {
        if (Request.Form.Files != null && Request.Form.Files.Count != 0)
        {
            // Gets the extension from file.
            string extension = Path.GetExtension(Request.Form.Files[0].FileName).ToLower();
            // Compares extension with supported extensions.
            if (extension == ".jpg" || extension == ".jpeg" || extension == ".png" || extension == ".gif" || extension == ".wmf" || extension == ".emf")
            {
                MemoryStream stream = new MemoryStream();
                Request.Form.Files[0].CopyTo(stream);
                stream.Position = 0;
                return stream;
            }
            else
            {
                Message = string.Format("Please choose image file to update update placeholders");
                return null;
            }
        }
        else
        {
            //Opens an existing document from stream
            FileStream fileStreamPath = new FileStream(_hostingEnvironment.WebRootPath + @"/PowerPoint/Nancy.png", FileMode.Open);
            return fileStreamPath;
        }
    }
}
