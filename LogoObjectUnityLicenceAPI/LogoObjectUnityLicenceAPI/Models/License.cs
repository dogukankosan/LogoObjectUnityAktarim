namespace LogoObjectUnityLicenceAPI.Models
{
    // ── DB'den gelen lisans kaydı ─────────────────────────────────────────────
    public class License
    {
        public int Id { get; set; }
        public string HardwareId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public bool IsActive { get; set; }
        public DateTime ExpiryDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
    // ── API yanıtı (istemciye gönderilen) ────────────────────────────────────
    public class LicenseResponse
    {
        public bool Gecerli { get; set; }
        public string Mesaj { get; set; }
        public string FirmaAdi { get; set; }
        public DateTime? KayitTarihi { get; set; }
        public DateTime? SonKullanmaTarihi { get; set; }
    }
}