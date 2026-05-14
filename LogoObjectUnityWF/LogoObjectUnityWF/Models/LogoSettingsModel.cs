using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogoObjectUnityWF.Models
{
    public class LogoSettingsModel
    {
        public string SetupPath { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FirmaNo { get; set; } = string.Empty;
        public string DonemNo { get; set; } = string.Empty;
        public string FirmaDB { get; set; } = string.Empty;
        public bool IsConfigured =>
            !string.IsNullOrWhiteSpace(SetupPath) &&
            !string.IsNullOrWhiteSpace(Username);
        public string FirmaPrefix => FirmaNo.PadLeft(3, '0');
        public string DonemPrefix => DonemNo.PadLeft(2, '0');
    }
}