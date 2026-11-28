using LogoObjectUnityLicenceAPI.Models;
using LogoObjectUnityLicenceAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace LogoObjectUnityLicenceAPI.Controllers
{
    [ApiController]
    [Route("api/license")]
    public class LicenseController : ControllerBase
    {
        private readonly DbService _db;
        public LicenseController(DbService db)
        {
            _db = db;
        }
        // GET /api/license/check?hardwareId=XXXX
        [HttpGet("check")]
        public IActionResult Check([FromQuery] string hardwareId)
        {
            string? ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            // ── Parametre kontrolü ────────────────────────────────────────────
            if (string.IsNullOrWhiteSpace(hardwareId))
            {
                _db.WriteLog(null, ip, "ERROR", "hardwareId parametresi boş.");
                return BadRequest(new LicenseResponse
                {
                    Gecerli = false,
                    Mesaj = "hardwareId parametresi zorunludur."
                });
            }
            // ── Format kontrolü (DB ve log'a gitmeden çöp istekleri ele) ─────────
            if (!IsValidHardwareId(hardwareId))
            {
                return BadRequest(new LicenseResponse
                {
                    Gecerli = false,
                    Mesaj = "hardwareId formatı geçersiz."
                });
            }
            try
            {
                License? license = _db.GetLicense(hardwareId);
                // ── Kayıt bulunamadı ──────────────────────────────────────────
                if (license == null)
                {
                    _db.WriteLog(hardwareId, ip, "INVALID", "Kayıtlı lisans bulunamadı.");
                    return Ok(new LicenseResponse
                    {
                        Gecerli = false,
                        Mesaj = "Bu donanım için lisans kaydı bulunamadı."
                    });
                }
                // ── Pasif lisans ──────────────────────────────────────────────
                if (!license.IsActive)
                {
                    _db.WriteLog(hardwareId, ip, "INVALID", "Lisans pasif.");
                    return Ok(new LicenseResponse
                    {
                        Gecerli = false,
                        Mesaj = "Lisansınız pasif durumda. Lütfen yetkili ile iletişime geçin.",
                        FirmaAdi = license.CustomerName
                    });
                }
                // ── Süresi dolmuş ─────────────────────────────────────────────
                if (license.ExpiryDate < DateTime.UtcNow)
                {
                    _db.WriteLog(hardwareId, ip, "INVALID",
                        $"Lisans süresi dolmuş. Bitiş: {license.ExpiryDate:yyyy-MM-dd}");
                    return Ok(new LicenseResponse
                    {
                        Gecerli = false,
                        Mesaj = $"Lisans süreniz {license.ExpiryDate:dd.MM.yyyy} tarihinde dolmuştur.",
                        FirmaAdi = license.CustomerName,
                        SonKullanmaTarihi = license.ExpiryDate
                    });
                }
                // ── Geçerli ───────────────────────────────────────────────────
                _db.WriteLog(hardwareId, ip, "VALID", null);
                return Ok(new LicenseResponse
                {
                    Gecerli = true,
                    Mesaj = "Lisans geçerli.",
                    FirmaAdi = license.CustomerName,
                    KayitTarihi = license.CreatedAt,
                    SonKullanmaTarihi = license.ExpiryDate
                });
            }
            catch (Exception ex)
            {
                _db.WriteLog(hardwareId, ip, "ERROR", ex.Message);
                return StatusCode(500, new LicenseResponse
                {
                    Gecerli = false,
                    Mesaj = "Sunucu hatası oluştu. Lütfen tekrar deneyin."
                });
            }
        }
        // Hardware ID: 1-128 chars, letters/digits/'-'/'_' (client sends SHA-256 hex)
        private static bool IsValidHardwareId(string value)
        {
            if (value.Length > 128)
                return false;
            foreach (char c in value)
            {
                if (!(char.IsAsciiLetterOrDigit(c) || c == '-' || c == '_'))
                    return false;
            }
            return true;
        }
    }
}