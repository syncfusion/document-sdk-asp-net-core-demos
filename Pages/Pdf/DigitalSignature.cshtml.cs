using System;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.Drawing;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Pdf.Parsing;
using Syncfusion.Pdf.Security;

namespace EJ2CoreSampleBrowser.Pages.Pdf;

public class DigitalSignature : PageModel
{
    public string lab { get; set; }

    private readonly IWebHostEnvironment _hostingEnvironment;

    public DigitalSignature(IWebHostEnvironment hostingEnvironment)
    {
        _hostingEnvironment = hostingEnvironment;
    }

    public void OnGet()
    {
    }

    public IActionResult OnPost(
        string Browser,
        string password,
        string Reason,
        string Location,
        string Contact,
        string RadioButtonList2,
        string NewPDF,
        string submit,
        string Cryptographic,
        string Digest_Algorithm,
        string sigAlgorithm,
        bool lockSignature,
        IFormFile pdfdocument,
        IFormFile certificate)
    {
        string basePath = _hostingEnvironment.WebRootPath;
        string dataPath = Path.Combine(basePath, "PDF");

        bool hasPdf = pdfdocument != null && pdfdocument.Length > 0;
        if (hasPdf && !pdfdocument.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
        {
            lab = "NOTE: Please choose a valid .pdf document.";
            return Page();
        }

        bool isMldsaSelected = !string.IsNullOrEmpty(sigAlgorithm) &&
                               !string.Equals(sigAlgorithm, "Auto", StringComparison.OrdinalIgnoreCase);

        bool hasCustomCertificate = !isMldsaSelected && certificate != null && certificate.Length > 0;
        if (hasCustomCertificate)
        {
            bool validExt = certificate.FileName.EndsWith(".pfx", StringComparison.OrdinalIgnoreCase) ||
                            certificate.FileName.EndsWith(".p12", StringComparison.OrdinalIgnoreCase);
            if (!validExt)
            {
                lab = "NOTE: Please upload a valid .pfx or .p12 certificate file.";
                return Page();
            }

            if (string.IsNullOrEmpty(password))
            {
                lab = "NOTE: Please enter the password for the uploaded certificate.";
                return Page();
            }
        }

        string effectiveReason = !string.IsNullOrWhiteSpace(Reason) ? Reason.Trim() : "Signed by syncfusion";
        string effectiveContact = !string.IsNullOrWhiteSpace(Contact) ? Contact.Trim() : "syncfusion@gmail.com";
        string effectiveLocation = !string.IsNullOrWhiteSpace(Location) ? Location.Trim() : "London";
        bool isAuthor = string.Equals(RadioButtonList2, "Author", StringComparison.OrdinalIgnoreCase);

        try
        {
            PdfCertificate pdfCert;
            if (isMldsaSelected)
            {
                pdfCert = LoadMldsaCertificate(sigAlgorithm, dataPath);
            }
            else if (hasCustomCertificate)
            {
                using Stream certStream = certificate.OpenReadStream();
                pdfCert = new PdfCertificate(certStream, password);
            }
            else
            {
                string defaultPfxPath = Path.Combine(dataPath, "PDF.pfx");
                using FileStream pfxFile = new FileStream(defaultPfxPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                pdfCert = new PdfCertificate(pfxFile, "password123");
            }

            string logoPath = Path.Combine(dataPath, "logo.png");
            MemoryStream outputStream = new MemoryStream();

            string defaultPdfPath = Path.Combine(dataPath, "PDF_Succinctly.pdf");
            if (hasPdf || System.IO.File.Exists(defaultPdfPath))
            {
                using Stream pdfStream = hasPdf
                    ? pdfdocument.OpenReadStream()
                    : new FileStream(defaultPdfPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using PdfLoadedDocument ldoc = new PdfLoadedDocument(pdfStream);
                PdfPageBase page = ldoc.Pages[0];
                PdfSignature signature = new PdfSignature(ldoc, page, pdfCert, "Signature");
                signature.Bounds = new RectangleF(new PointF(20, 20), new SizeF(240, 70));
                ApplySignatureSettings(signature, effectiveReason, effectiveContact, effectiveLocation, Cryptographic, Digest_Algorithm, sigAlgorithm, isAuthor, lockSignature);

                if (System.IO.File.Exists(logoPath))
                {
                    using FileStream jpgFile = new FileStream(logoPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                    PdfBitmap bmp = new PdfBitmap(jpgFile);
                    signature.Appearance.Normal.Graphics.DrawImage(bmp, 0, 0);
                }

                ldoc.Save(outputStream);
                ldoc.Close(true);
            }
        

            outputStream.Position = 0;
            return new FileStreamResult(outputStream, "application/pdf")
            {
                FileDownloadName = "SignedPDF.pdf"
            };
        }
        catch (Exception ex)
        {
            lab = "NOTE: Unable to sign the PDF document. " + ex.Message;
            return Page();
        }
    }

    private static PdfCertificate LoadMldsaCertificate(string sigAlgorithm, string certificateFolder)
    {
        (string certFile, string keyFile) = sigAlgorithm == "MLDsa44EcdsaP256Sha256"
            ? ("MLDsa44EcdsaP256Sha256_cert.pem", "MLDsa44EcdsaP256Sha256_key.pem")
            : ("mldsa65-chain.pem", "mldsa65-key.pem");

        string certPem = System.IO.File.ReadAllText(Path.Combine(certificateFolder, certFile));
        string keyPem = System.IO.File.ReadAllText(Path.Combine(certificateFolder, keyFile));
        return PdfCertificate.FromPem(certPem, keyPem);
    }

    private void ApplySignatureSettings(
        PdfSignature signature,
        string reason,
        string contact,
        string location,
        string cryptographic,
        string digestAlgorithm,
        string sigAlgorithm,
        bool isAuthor,
        bool lockSignature)
    {
        signature.Reason = reason;
        signature.ContactInfo = contact;
        signature.LocationInfo = location;

        signature.Certificated = isAuthor;
        if (isAuthor)
        {
            signature.DocumentPermissions = PdfCertificationFlags.ForbidChanges;
        }
        else if (lockSignature)
        {
            signature.IsLocked = true;
        }

        SetCryptographicStandard(cryptographic, signature);
        SetDigest_Algorithm(digestAlgorithm, signature);
        SetSignatureAlgorithm(sigAlgorithm, signature);
    }

    private void SetCryptographicStandard(string cryptographic, PdfSignature signature)
    {
        if (string.Equals(cryptographic, "CAdES", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(cryptographic, "CADES", StringComparison.OrdinalIgnoreCase))
        {
            signature.Settings.CryptographicStandard = CryptographicStandard.CADES;
        }
        else
        {
            signature.Settings.CryptographicStandard = CryptographicStandard.CMS;
        }
    }

    private void SetDigest_Algorithm(string digest_Algorithm, PdfSignature signature)
    {
        switch (digest_Algorithm)
        {
            case "SHA1":
                signature.Settings.DigestAlgorithm = DigestAlgorithm.SHA1;
                break;
            case "SHA384":
                signature.Settings.DigestAlgorithm = DigestAlgorithm.SHA384;
                break;
            case "SHA512":
                signature.Settings.DigestAlgorithm = DigestAlgorithm.SHA512;
                break;
            case "SHA256":
                signature.Settings.DigestAlgorithm = DigestAlgorithm.SHA256;
                break;
            case "SHAKE128":
                signature.Settings.DigestAlgorithm = DigestAlgorithm.SHAKE128;
                break;
            case "SHAKE256":
                signature.Settings.DigestAlgorithm = DigestAlgorithm.SHAKE256;
                break;
            case "RIPEMD160":
                signature.Settings.DigestAlgorithm = DigestAlgorithm.RIPEMD160;
                break;
            default:
                signature.Settings.DigestAlgorithm = DigestAlgorithm.SHA256;
                break;
        }
    }

    private void SetSignatureAlgorithm(string sigAlgorithm, PdfSignature signature)
    {
        if (string.IsNullOrEmpty(sigAlgorithm))
        {
            signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.Auto;
            return;
        }

        switch (sigAlgorithm)
        {
            case "Rsa":
                signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.Rsa;
                break;
            case "Ecdsa":
                signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.Ecdsa;
                break;
            case "MLDsa44":
                signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.MLDsa44;
                break;
            case "MLDsa65":
                signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.MLDsa65;
                break;
            case "MLDsa87":
                signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.MLDsa87;
                break;
            case "MLDsa44Ed25519Sha512":
                signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.MLDsa44Ed25519Sha512;
                break;
            case "MLDsa44Rsa2048PssSha256":
                signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.MLDsa44Rsa2048PssSha256;
                break;
            case "MLDsa44EcdsaP256Sha256":
                signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.MLDsa44EcdsaP256Sha256;
                break;
            case "MLDsa65EcdsaP384Sha512":
                signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.MLDsa65EcdsaP384Sha512;
                break;
            case "MLDsa65Rsa3072PssSha512":
                signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.MLDsa65Rsa3072PssSha512;
                break;
            case "MLDsa87EcdsaP521Sha512":
                signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.MLDsa87EcdsaP521Sha512;
                break;
            case "MLDsa87Ed448Shake256":
                signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.MLDsa87Ed448Shake256;
                break;
            default:
                signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.Auto;
                break;
        }
    }
}