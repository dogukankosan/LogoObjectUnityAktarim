using Newtonsoft.Json;
using System;
using System.Configuration;
using System.IO;
using System.Net;

namespace LogoObjectUnityWF.Classes
{
    public static class LicenseChecker
    {
        private static string ApiUrl
        {
            get
            {
                string val = ConfigurationManager.AppSettings["LicenseApiUrl"];
                return string.IsNullOrWhiteSpace(val) ? "http://localhost:5100" : val;
            }
        }
        private static int TimeoutMs
        {
            get
            {
                string val = ConfigurationManager.AppSettings["LicenseApiTimeout"];
                int result;
                return int.TryParse(val, out result) ? result : 10000;
            }
        }
        private static int GetTimeout()
        {
            string val = ConfigurationManager.AppSettings["LicenseApiTimeout"];
            int result;
            return int.TryParse(val, out result) ? result : 10000;
        }
        public static LicenseResult Check()
        {
            string hardwareId = string.Empty;
            try
            {
                hardwareId = HardwareInfo.GetHardwareId();
                string url = string.Format("{0}/api/license/check?hardwareId={1}", ApiUrl, hardwareId);
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Timeout = TimeoutMs;
                request.Accept = "application/json";
                request.Method = "GET";
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(
                           response.GetResponseStream(), System.Text.Encoding.UTF8))
                {
                    string json = reader.ReadToEnd();
                    LicenseApiResponse result = JsonConvert.DeserializeObject<LicenseApiResponse>(json);
                    return new LicenseResult
                    {
                        Gecerli = result.Gecerli,
                        Mesaj = result.Mesaj,
                        FirmaAdi = result.FirmaAdi,
                        HardwareId = hardwareId,
                        SonKullanmaTarihi = result.SonKullanmaTarihi
                    };
                }
            }
            catch (WebException ex)
            {
                WebExceptionStatus status = ex.Status;
                if (status == WebExceptionStatus.ConnectFailure ||
                    status == WebExceptionStatus.Timeout ||
                    status == WebExceptionStatus.NameResolutionFailure)
                {
                    return new LicenseResult
                    {
                        Gecerli = false,
                        Mesaj = "Lisans sunucusuna bağlanılamadı.\nİnternet bağlantınızı kontrol edin.",
                        HardwareId = hardwareId
                    };
                }
                return new LicenseResult
                {
                    Gecerli = false,
                    Mesaj = "Sunucu hatası: " + ex.Message,
                    HardwareId = hardwareId
                };
            }
            catch (Exception ex)
            {
                return new LicenseResult
                {
                    Gecerli = false,
                    Mesaj = "Lisans kontrolü sırasında hata oluştu:\n" + ex.Message,
                    HardwareId = hardwareId
                };
            }
        }
    }
    public class LicenseApiResponse
    {
        public bool Gecerli { get; set; }
        public string Mesaj { get; set; }
        public string FirmaAdi { get; set; }
        public DateTime? KayitTarihi { get; set; }
        public DateTime? SonKullanmaTarihi { get; set; }
    }
    public class LicenseResult
    {
        public bool Gecerli { get; set; }
        public string Mesaj { get; set; }
        public string FirmaAdi { get; set; }
        public string HardwareId { get; set; }
        public DateTime? SonKullanmaTarihi { get; set; }
    }
}