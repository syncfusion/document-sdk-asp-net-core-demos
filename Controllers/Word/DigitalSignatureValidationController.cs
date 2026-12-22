using EJ2CoreSampleBrowser.Models;
using Microsoft.AspNetCore.Mvc;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.Office;
using System.Text;

namespace EJ2CoreSampleBrowser.Controllers.Word
{
    public partial class WordController : Controller
    {
        public ActionResult DigitalSignatureValidation()
        {
            SignatureValidationMessage message = new SignatureValidationMessage();
            message.Message = string.Empty;
            return View("DigitalSignatureValidation", message);
        }

        [HttpPost]
        public ActionResult DigitalSignatureValidation(string SignatureValidation)
        {
            SignatureValidationMessage message = new SignatureValidationMessage();
            if (Request.Form.Files != null && Request.Form.Files.Count != 0)
            {
                var extension = Path.GetExtension(Request.Form.Files[0].FileName).ToLower();
                string outputFileName = Path.GetFileNameWithoutExtension(Request.Form.Files[0].FileName);
                if (extension == ".docx")
                {
                    MemoryStream stream = new MemoryStream();
                    Request.Form.Files[0].CopyTo(stream);
                    WordDocument document = new WordDocument(stream, FormatType.Docx);
                    stream.Dispose();
                    stream = null;
                    StringBuilder builder = new StringBuilder();
                    if (document.DigitalSignatures.Count > 0)
                    {
                        builder.AppendLine("The following digital signatures were found in " + Request.Form.Files[0].FileName);
                        int index = 1;
                        foreach (OfficeDigitalSignature signature in document.DigitalSignatures)
                        {
                            bool isValid = signature.IsValid;
                            builder.AppendLine();
                            builder.AppendLine($"{index:D3}:");
                            if (isValid)
                                builder.AppendLine("The signature is valid");
                            else
                                builder.AppendLine("The signature is invalid");
                            //Signature details
                            builder.AppendLine("Signed at : " + signature.SigningTime);
                            builder.AppendLine("Subject name : " + signature.Certificate.Subject);
                            builder.AppendLine("Issuer name : " + signature.Certificate.Issuer);
                            builder.AppendLine("Valid From : " + signature.Certificate.ValidFrom);
                            builder.AppendLine("Valid To : " + signature.Certificate.ValidTo);
                            builder.AppendLine(); // Empty line between signatures
                            index++;
                        }
                    }
                    else
                        builder.AppendLine("No digital signatures were found in " + Request.Form.Files[0].FileName);
                    //Close the document
                    document.Dispose();
                    message.Message = builder.ToString();
                    return View("DigitalSignatureValidation", message);
                }
                else
                {
                    message.Message = string.Format("Please choose DOCX document to validate digital signature");
                }
            }
            else
            {
                message.Message =
                    string.Format("Browse a DOCX document and then click the button to validate digital signature");
            }

            return View("DigitalSignatureValidation", message);
        }
    }
}
