using System;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Microsoft.AspNetCore.Mvc;
using Syncfusion.Drawing;
using System.IO;
using Syncfusion.Pdf.Parsing;
using Microsoft.AspNetCore.Http;

namespace EJ2CoreSampleBrowser.Controllers.PDF
{
    public partial class PdfController : Controller
    {

        public ActionResult CompressExistingPDF()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CompressExistingPDF(
            bool compressImage = false,
            int imageQuality = 50,
            bool jpxDecodeEnabled = false,
            bool downsampleImages = false,
            string downsampleAlgorithm = "Bicubic",
            int targetDpi = 150,
            bool optPageContents = false,
            bool optFont = false,
            bool removeMetaData = false,
            string Browser = "null")
        {
            RememberCompressionOptions(compressImage, imageQuality, jpxDecodeEnabled, downsampleImages, downsampleAlgorithm, targetDpi, optPageContents, optFont, removeMetaData);

            if (Request.Form.Files != null && Request.Form.Files.Count != 0)
            {
                using (PdfLoadedDocument loadedDocument = new PdfLoadedDocument(Request.Form.Files[0].OpenReadStream()))
                {
                    PdfCompressionOptions options = new PdfCompressionOptions
                    {
                        CompressImages = compressImage,
                        ImageQuality = Math.Clamp(imageQuality, 10, 100),
                        EnableJpxDecode = compressImage && jpxDecodeEnabled,
                        DownsampleImages = compressImage && downsampleImages,
                        TargetDpi = Math.Clamp(targetDpi, 36, 2400),
                        DownsampleAlgorithm = Enum.TryParse<DownsamplingAlgorithm>(downsampleAlgorithm, true, out var algo)
                                                ? algo : DownsamplingAlgorithm.Bicubic,
                        OptimizeFont = optFont,
                        OptimizePageContents = optPageContents,
                        RemoveMetadata = removeMetaData
                    };
                    // The 100.2 package in this branch exposes Compress(options).
                    // Newer builds assign the same object to CompressionOptions.
                    loadedDocument.Compress(options);

                    //If the position is not set to '0' then the PDF will be empty.
                    MemoryStream ms = new MemoryStream();
                    loadedDocument.Save(ms);
                    ms.Position = 0;
                    loadedDocument.Close(true);
                    //Download the PDF document in the browser.
                    FileStreamResult fileStreamResult = new FileStreamResult(ms, "application/pdf");
                    fileStreamResult.FileDownloadName = "Compression.pdf";
                    return fileStreamResult;
                }
            }
            else
            {
                ViewData["lab"] = "Choose a valid PDF file.";
                return View();
            }
        }

        private void RememberCompressionOptions(bool compressImage, int imageQuality, bool jpxDecodeEnabled, bool downsampleImages, string downsampleAlgorithm, int targetDpi, bool optPageContents, bool optFont, bool removeMetaData)
        {
            ViewData["compressImage"] = compressImage;
            ViewData["imageQuality"] = Math.Clamp(imageQuality, 10, 100);
            ViewData["jpxDecodeEnabled"] = jpxDecodeEnabled;
            ViewData["downsampleImages"] = downsampleImages;
            ViewData["downsampleAlgorithm"] = Enum.TryParse<DownsamplingAlgorithm>(downsampleAlgorithm, true, out _)
                ? downsampleAlgorithm
                : "Bicubic";
            ViewData["targetDpi"] = Math.Clamp(targetDpi, 36, 2400);
            ViewData["optPageContents"] = optPageContents;
            ViewData["optFont"] = optFont;
            ViewData["removeMetaData"] = removeMetaData;
        }
    }
}
