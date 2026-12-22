using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EJ2CoreSampleBrowser.Pages.JavaScriptPdf
{
    public class Annotations : PageModel
    {
        public string Title => "JavaScript PDF Library : Annotations : Syncfusion";

        public void OnGet()
        {
            // If you need to pass server values to the page, set properties here.
            // For this sample, everything runs in the browser via ej.pdf.
        }
    }
}