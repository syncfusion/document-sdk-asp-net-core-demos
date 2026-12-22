using System;
using System.Collections.Generic;
using EJ2CoreSampleBrowser.Models;
using EJ2CoreSampleBrowser.Services;
using Microsoft.AspNetCore.Mvc;
using Syncfusion.Pdf.Parsing;


// For more information on enabling MVC for empty projects, visit http://go.microsoft.com/fwlink/?LinkID=397860

namespace EJ2CoreSampleBrowser.Controllers.PDF
{
    public partial class PdfController : Controller
    {
        // GET: /FindText/
        public IActionResult FindText()
        {
            FindTextMessage message = new FindTextMessage();
            message.Message = string.Empty;
            return View("FindText", message);
        }
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly CustomRateLimiter _rateLimiter;
        public PdfController(IWebHostEnvironment hostingEnvironment, CustomRateLimiter rateLimiter)
        {
            _hostingEnvironment = hostingEnvironment;
            _rateLimiter = rateLimiter;
        }
        [HttpPost]
        public IActionResult FindTextJson(string findText)
        {
            string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            string rateLimitKey = $"FindText_{User.Identity?.Name ?? ipAddress}";
            if (!_rateLimiter.TryAcquire(rateLimitKey))
            {
                return StatusCode(StatusCodes.Status429TooManyRequests, new
                {
                    message = new FindTextMessage { Message = "Too many requests. Please wait a minute and try again." }
                });
            }

            try
            {
                Stream fileStream = GetSplitPDFDocument();
                FindTextMessage message = new FindTextMessage();

                if (fileStream == null)
                {
                    message.Message = "Please choose a valid PDF document to find the text.";
                    return BadRequest(new { message });
                }

                // FILE SIZE LIMIT (10 MB)
                const long MAX_FILE_SIZE = 10 * 1024 * 1024;
                if (fileStream != null && fileStream.Length > MAX_FILE_SIZE)
                {
                    message.Message = "The uploaded PDF file exceeds the maximum allowed size of 10 MB.";
                    fileStream.Dispose();
                    return BadRequest(new { message });
                }

                PdfLoadedDocument loadedDocument = new PdfLoadedDocument(fileStream);
                Dictionary<int, List<Syncfusion.Drawing.RectangleF>> matchRects = new Dictionary<int, List<Syncfusion.Drawing.RectangleF>>();
                bool matchFound = loadedDocument.FindText(findText, out matchRects);
                List<Syncfusion.Drawing.RectangleF> rectCoords = null;
                string findTextResults = null;
                int textCounts = 0;

                if (matchFound)
                {
                    // Iterate through the matchedText bounds dictionary.
                    foreach (KeyValuePair<int, List<Syncfusion.Drawing.RectangleF>> matchedText in matchRects)
                    {
                        int pageIndex = matchedText.Key;
                        rectCoords = matchedText.Value;
                        for (int j = 0; j < rectCoords.Count; j++)
                        {
                            textCounts++;
                            findTextResults += "Occurrence " + textCounts + " is on page " + (pageIndex + 1) + " with the following coordinates: X:" + rectCoords[j].X + "; Y:" + rectCoords[j].Y + "; Width:" + rectCoords[j].Width + "; Height:" + rectCoords[j].Height + Environment.NewLine;
                        }
                    }

                    var text = " The text \"" + findText + "\" appears " + textCounts + " times in this document \n";
                    message.Message = text + findTextResults;
                }
                else
                {
                    message.Message = "No such word found in the PDF document.";
                }

                loadedDocument.Close(true);
                fileStream.Dispose();
                return Json(new { message });
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = new FindTextMessage { Message = "An error occurred while searching the PDF document." }
                });
            }
        }

        private Stream GetSplitPDFDocument()
        {
            if (Request.Form.Files != null && Request.Form.Files.Count != 0)
            {
                // Gets the extension from file.
                string extension = Path.GetExtension(Request.Form.Files[0].FileName).ToLower();

                // Compares extension with supported extensions.
                if (extension == ".pdf")
                {
                    MemoryStream stream = new MemoryStream();
                    Request.Form.Files[0].CopyTo(stream);
                    stream.Position = 0;
                    return stream;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                //Opens an existing document from stream through constructor of `WordDocument` class
                FileStream fileStreamPath = new FileStream(_hostingEnvironment.WebRootPath + @"/PDF/PDF_Succinctly.pdf", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                return fileStreamPath;
            }
        }
    }
}
