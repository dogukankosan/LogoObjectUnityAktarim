using LogoObjectUnityWF.Classes;
using LogoObjectUnityWF.Forms;
using System;
using System.Windows.Forms;

namespace LogoObjectUnityWF
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // ── Lisans kontrolü ───────────────────────────────────────────────
            LicenseResult result = LicenseChecker.Check();
            if (!result.Gecerli)
            {
                // Lisans geçersiz — LicenseForm aç
                using (LicenseForm licenseForm = new LicenseForm(
                    result.Mesaj,
                    result.HardwareId ?? HardwareInfo.GetHardwareId()))
                {
                    DialogResult dr = licenseForm.ShowDialog();
                    // Tekrar dene başarılıysa devam et
                    // Kapatıldıysa veya çıkıldıysa uygulamayı kapat
                    if (dr != DialogResult.OK || !licenseForm.LicenseValid)
                    {
                        Application.Exit();
                        return;
                    }
                }
            }
            // ── Lisans geçerli — LoginForm aç ────────────────────────────────
            Application.Run(new LoginForm());
        }
    }
}