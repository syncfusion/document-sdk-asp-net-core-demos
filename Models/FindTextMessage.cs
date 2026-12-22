using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EJ2CoreSampleBrowser.Models
{
    public class FindTextMessage
    {
        public string Message { get; set; }
    }
    public class UserRegisterationModel
    {
        public string Name { get; set; }
        public string Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string EmailID { get; set; }
        public string StateDropdown { get; set; }
        public bool Newsletter { get; set; }

        public string BarcodeSymbology { get; set; } = "PDF417";

        public IEnumerable<SelectListItem> States { get; set; }

        public IEnumerable<SelectListItem> GenderOptions { get; set; }

        public IEnumerable<SelectListItem> BarcodeSymbologies { get; set; }
    }
}
