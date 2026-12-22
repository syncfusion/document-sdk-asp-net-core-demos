using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.XlsIO;
using Syncfusion.XlsIORenderer;
using System.Text;

namespace EJ2CoreSampleBrowser.Pages.Excel
{
    public class ExcelToMarkdown : PageModel
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        public ExcelToMarkdown(IWebHostEnvironment hostingEnvironment)
        {
            _hostingEnvironment = hostingEnvironment;
        }
        public ActionResult OnPost(string button, IFormFile file)
        {
            if (button == null)
                return null;

            string basePath = _hostingEnvironment.WebRootPath;
            if (button == "Input Template")
            {
                Stream ms = new FileStream(basePath + @"/XlsIO/ExcelToMarkdownTemplate.xlsx", FileMode.Open, FileAccess.Read);
                string ContentType = "Application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                string fileName = "ExcelToMarkdownTemplate.xlsx";
                return File(ms, ContentType, fileName);
            }
            else
            {
                ExcelEngine excelEngine = new ExcelEngine();
                IApplication application = excelEngine.Excel;
                Stream fileStream = null;
                if (file == null)
                {
                    fileStream = new FileStream(basePath + @"/XlsIO/ExcelToMarkdownTemplate.xlsx", FileMode.Open, FileAccess.Read);
                }
                else
                {
                    fileStream = file.OpenReadStream();
                }
                fileStream.Position = 0;

                //Loads Excel document
                IWorkbook workbook = application.Workbooks.Open(fileStream);

                // Initialize XlsIORenderer to preserve drawing elements such as charts and shapes.
                application.XlsIORenderer = new XlsIORenderer();
                MarkdownExportOptions exportOptions = new MarkdownExportOptions();
                exportOptions.PreserveEmptyRow = true;
                exportOptions.UseDisplayText = true;

                //Save workbook
                MemoryStream ms = new MemoryStream();
                string contentType = "text/markdown";
                string fileName = "ExcelToMarkdown.md";
                workbook.SaveAs(ms, exportOptions);
                ms.Position = 0;

                return File(ms, contentType, fileName);
            }
        }
    }
}