using Microsoft.AspNetCore.Mvc; 
using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.Office;
using Syncfusion.XlsIO;

namespace EJ2CoreSampleBrowser.Pages.Excel;

public class DigitalSignature : PageModel
{
    public void OnGet()
    {

    }

    public string lab;
    private readonly IWebHostEnvironment _hostingEnvironment;
    public DigitalSignature(IWebHostEnvironment hostingEnvironment)
    {
        _hostingEnvironment = hostingEnvironment;
    }

    public ActionResult OnPost(
        string password,
        string comment,
        string submit,
        string SignatureStandard,
        IFormFile excelDocument,
        IFormFile certificate)
    {
        string basePath = _hostingEnvironment.WebRootPath;
        string wordDataPath = Path.Combine(basePath, "Word");

        bool isUploadedDocument = submit == "Sign Excel Workbook";

        if (isUploadedDocument)
        {
            if (!ValidateInputs(excelDocument, certificate, password))
            {
                lab = "NOTE: Fill all fields and then sign Excel workbook";
                return null;
            }
        }

        using (ExcelEngine excelEngine = new ExcelEngine())
        {
            IApplication application = excelEngine.Excel;
            application.DefaultVersion = ExcelVersion.Xlsx;

            IWorkbook workbook = null;
            OfficeDigitalSignatureCertificate sigCertificate = null;

            if (isUploadedDocument)
            {
                workbook = application.Workbooks.Open(excelDocument.OpenReadStream());
                sigCertificate = CreateCertificate(certificate, password);
            }
            else
            {
                workbook = application.Workbooks.Create(1);
                IWorksheet worksheet = workbook.Worksheets[0];
                worksheet.Range["A1"].Text = "INVOICE";
                worksheet.Range["A1"].CellStyle.Font.Bold = true;
                worksheet.Range["A1"].CellStyle.Font.Size = 24;
                worksheet.Range["A3"].Text = "This invoice has been generated for the goods and services provided as per our agreement.";
                worksheet.Range["A4"].Text = "We value your business and look forward to serving you again in the future.";

                sigCertificate = new OfficeDigitalSignatureCertificate(
                    Path.Combine(wordDataPath, "certificate.pfx"),
                    "password123");
            }

            SignWorkbook(workbook, sigCertificate, comment, SignatureStandard);

            return DownloadWorkbook(workbook);
        }
    }

    private bool ValidateInputs(
        IFormFile excelDocument,
        IFormFile certificate,
        string password)
    {
        return excelDocument != null &&
               excelDocument.Length > 0 &&
               certificate != null &&
               certificate.Length > 0 &&
               certificate.FileName.EndsWith(".pfx", StringComparison.OrdinalIgnoreCase) &&
               !string.IsNullOrEmpty(password);
    }

    private OfficeDigitalSignatureCertificate CreateCertificate(
        IFormFile certificate,
        string password)
    {
        string tempCertificatePath = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid() + Path.GetExtension(certificate.FileName));

        using (FileStream fs = new FileStream(
            tempCertificatePath,
            FileMode.Create))
        {
            certificate.OpenReadStream().CopyTo(fs);
        }

        return new OfficeDigitalSignatureCertificate(
            tempCertificatePath,
            password);
    }

    private void SignWorkbook(
        IWorkbook workbook,
        OfficeDigitalSignatureCertificate certificate,
        string comment,
        string signatureStandard)
    {
        SignatureSettings settings = new SignatureSettings();

        if (!string.IsNullOrEmpty(comment))
            settings.Comments = comment;

        if (signatureStandard != "XML-DSig")
            settings.XmlDsigLevel = XmlDsigLevel.XAdEsEpes;

        workbook.AddDigitalSignature(certificate, settings);
    }

    private ActionResult DownloadWorkbook(IWorkbook workbook)
    {
        MemoryStream ms = new MemoryStream();
        workbook.SaveAs(ms);
        ms.Position = 0;
        return File(
            ms,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "DigitalSignature.xlsx");
    }
}
