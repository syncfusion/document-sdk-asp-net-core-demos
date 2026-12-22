using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.XlsIO;
using System.Text;

namespace EJ2CoreSampleBrowser.Pages.Markdown
{
    public class MarkdownToExcelConverter : PageModel
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        public MarkdownToExcelConverter(IWebHostEnvironment hostingEnvironment)
        {
            _hostingEnvironment = hostingEnvironment;
        }
        public ActionResult OnPost(string button, IFormFile file)
        {
            if (button == null)
                return null;

            string basePath = _hostingEnvironment.WebRootPath;
            ExcelEngine excelEngine = new ExcelEngine();
            IApplication application = excelEngine.Excel;
            Stream fileStream = null;
            if (file == null)
            {
                fileStream = new FileStream(basePath + @"/Markdown/MarkdownToExcelTemplate.md", FileMode.Open, FileAccess.Read);
            }
            else
            {
                fileStream = file.OpenReadStream();
            }
            fileStream.Position = 0;

            application.PreserveCSVDataTypes = true;
            //Loads Excel document
            IWorkbook workbook = application.Workbooks.Open(fileStream, ExcelOpenType.Markdown);
            IWorksheet sheet = workbook.Worksheets[0];
            sheet.UsedRange.AutofitColumns();
            sheet.Calculate();

            //Save workbook
            MemoryStream ms = new MemoryStream();
            string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            string fileName = "MarkdownToExcel.xlsx";
            workbook.Version = ExcelVersion.Xlsx;
            workbook.SaveAs(ms);
            ms.Position = 0;

            return File(ms, contentType, fileName);
        }
    }
}