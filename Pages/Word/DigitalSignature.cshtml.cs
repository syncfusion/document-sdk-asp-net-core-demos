using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocIORenderer;
using Syncfusion.Drawing;
using Syncfusion.Office;

namespace EJ2CoreSampleBrowser.Pages.Word;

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
    string submitExisting,
    string SignatureStandard,
    string SignatureType,
    string GenerateSaveAs,
    string ExistingSaveAs,
    IFormFile wordDocument,
    IFormFile certificate,
    IFormFile image)
    {
        string basePath = _hostingEnvironment.WebRootPath;
        string dataPath = Path.Combine(basePath, "Word");

        bool isUploadedDocument = submitExisting != null;
        bool isInvisibleSignature = SignatureType == "Invisible";

        if (isUploadedDocument)
        {
            if (!ValidateInputs(wordDocument, certificate, password, image, isInvisibleSignature))
            {
                lab = "NOTE: Fill all fields and then sign Word document";
                return null;
            }
        }

        WordDocument document = null;
        OfficeDigitalSignatureCertificate sigCertificate = null;
        try
        {
            if (isUploadedDocument)
            {
                document = new WordDocument(
                    wordDocument.OpenReadStream(),
                    FormatType.Docx);
                sigCertificate = CreateCertificate(certificate, password);
            }
            else
            {
                document = new WordDocument();
                IWSection section = document.AddSection();
                WTextBody body = section.Body;
                IWTextRange textRange = body.AddParagraph().AppendText("INVOICE");
                textRange.CharacterFormat.Bold = true;
                textRange.CharacterFormat.FontSize = 24;
                body.AddParagraph();
                textRange = body.AddParagraph().AppendText("This invoice has been generated for the goods and services provided as per our agreement.\r\nWe value your business and look forward to serving you again in the future.");
                body.AddParagraph();
                sigCertificate = new OfficeDigitalSignatureCertificate(
                    Path.Combine(dataPath, "Certificate.pfx"),
                    "password123");
            }

            if (isInvisibleSignature)
            {
                SignInvisibleDocument(
                    document,
                    sigCertificate,
                    comment,
                    SignatureStandard);
            }
            else
            {
                AddSignatureLine(document);
                byte[] signatureImage;
                if (isUploadedDocument)
                    signatureImage = GetImageBytes(image);
                else
                {
                    signatureImage = GetImageBytes(
                        Path.Combine(
                            basePath,
                            "images",
                            "Word",
                            "Signature.png"));
                }

                SignVisibleDocument(
                    document,
                    sigCertificate,
                    signatureImage,
                    comment,
                    SignatureStandard);
            }

            return DownloadDocument(document, (isUploadedDocument ? ExistingSaveAs : GenerateSaveAs) == "PDF");
        }
        finally
        {
            document?.Close();
        }
    }
    private bool ValidateInputs(
    IFormFile wordDocument,
    IFormFile certificate,
    string password,
    IFormFile image,
    bool isInvisibleSignature)
    {
        return wordDocument != null &&
               wordDocument.Length > 0 &&
               certificate != null &&
               certificate.Length > 0 &&
               certificate.FileName.EndsWith(".pfx", StringComparison.OrdinalIgnoreCase) &&
               !string.IsNullOrEmpty(password) &&
               (isInvisibleSignature || (image != null && image.Length > 0));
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
    private void SignInvisibleDocument(
    WordDocument document,
    OfficeDigitalSignatureCertificate certificate,
    string comment,
    string signatureStandard)
    {
        SignatureSettings settings = new SignatureSettings
        {
            Comments = comment != null ?  comment : string.Empty,
            XmlDsigLevel = GetXmlDsigLevel(signatureStandard)
        };

        document.AddDigitalSignature(certificate, settings);
    }
    private void SignVisibleDocument(
    WordDocument document,
    OfficeDigitalSignatureCertificate certificate,
    byte[] signatureImage,
    string comment,
    string signatureStandard)
    {
        WPicture picture = GetSignatureLinePicture(document);

        if (picture == null)
            throw new Exception("Signature line not found.");

        SignatureSettings settings = new SignatureSettings
        {
            SignatureLineId = picture.SignatureLine.Id,
            SignTime = DateTime.Now,
            SignatureLineImage = signatureImage,
            Comments = comment != null ? comment : string.Empty,
            XmlDsigLevel = GetXmlDsigLevel(signatureStandard)
        };

        document.AddDigitalSignature(certificate, settings);
    }
    private void AddSignatureLine(WordDocument document)
    {
        SignatureLineSettings settings = new SignatureLineSettings
        {
            Signer = "John Doe",
            SignerTitle = "Manager",
            Email = "john.doe@company.com",
            ShowDate = true
        };

        document.LastSection
                .AddParagraph()
                .AppendSignatureLine(settings, 192, 96);
    }

    private WPicture GetSignatureLinePicture(WordDocument document)
    {
        WPicture picture = null;

        foreach (WSection section in document.Sections)
        {
            foreach (WParagraph paragraph in section.Paragraphs)
            {
                foreach (Entity entity in paragraph.ChildEntities)
                {
                    if (entity is WPicture currentPicture &&
                        currentPicture.IsSignatureLine)
                    {
                        picture = currentPicture;
                        break;
                    }
                }

                if (picture != null)
                    break;
            }

            if (picture != null)
                break;
        }
        return picture;
    }

    private byte[] GetImageBytes(IFormFile image)
    {
        using (MemoryStream ms = new MemoryStream())
        {
            image.OpenReadStream().CopyTo(ms);
            return ms.ToArray();
        }
    }

    private byte[] GetImageBytes(string imagePath)
    {
        using (FileStream fs = new FileStream(
            imagePath,
            FileMode.Open,
            FileAccess.Read))
        {
            using (MemoryStream ms = new MemoryStream())
            {
                fs.CopyTo(ms);
                return ms.ToArray();
            }
        }
    }

    private XmlDsigLevel GetXmlDsigLevel(string signatureStandard)
    {
        return signatureStandard == "XML-DSig"
            ? XmlDsigLevel.XmlDSig
            : XmlDsigLevel.XAdEsEpes;
    }

    private ActionResult DownloadDocument(WordDocument document, bool saveAsPdf)
    {
        MemoryStream ms = new MemoryStream();
        if (saveAsPdf)
        {
            // Signs as DOCX first, then converts the signed DOCX to PDF.
            using MemoryStream signedDocx = new MemoryStream();
            document.Save(signedDocx, FormatType.Docx);
            signedDocx.Position = 0;
            using WordDocument signedDocument = new WordDocument(signedDocx, FormatType.Docx);
            using DocIORenderer renderer = new DocIORenderer();
            using Syncfusion.Pdf.PdfDocument pdf = renderer.ConvertToPDF(signedDocument);
            pdf.Save(ms);
            ms.Position = 0;
            return File(ms, "application/pdf", "DigitalSignature.pdf");
        }
        document.Save(ms, FormatType.Docx);
        ms.Position = 0;
        return File(
            ms,
            "application/msword",
            "DigitalSignature.docx");
    }
}
