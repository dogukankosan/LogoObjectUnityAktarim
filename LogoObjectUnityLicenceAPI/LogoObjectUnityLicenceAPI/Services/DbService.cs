using LogoObjectUnityLicenceAPI.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;

namespace LogoObjectUnityLicenceAPI.Services
{
    public class DbService
    {
        private readonly string _connStr;
        private readonly IMemoryCache _cache;
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);
        public DbService(IConfiguration config, IMemoryCache cache)
        {
            _connStr = config.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("DefaultConnection bulunamadı.");
            _cache = cache;
        }
        public License? GetLicense(string hardwareId)
        {
            string cacheKey = $"license_{hardwareId}";
            if (_cache.TryGetValue(cacheKey, out License? cached))
                return cached;
            const string sql = @"
                SELECT Id, HardwareId, CustomerName, CustomerEmail,
                       IsActive, ExpiryDate, CreatedAt, UpdatedAt
                FROM   Licenses
                WHERE  HardwareId = @hwId";
            using SqlConnection conn = new SqlConnection(_connStr);
            conn.Open();
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@hwId", hardwareId);
            using SqlDataReader reader = cmd.ExecuteReader();
            License? license = null;
            if (reader.Read())
            {
                license = new License
                {
                    Id = reader.GetInt32(0),
                    HardwareId = reader.GetString(1),
                    CustomerName = reader.GetString(2),
                    CustomerEmail = reader.IsDBNull(3) ? null : reader.GetString(3),
                    IsActive = reader.GetBoolean(4),
                    ExpiryDate = reader.GetDateTime(5),
                    CreatedAt = reader.GetDateTime(6),
                    UpdatedAt = reader.GetDateTime(7)
                };
            }
            // Only cache found licenses; caching misses lets random IDs fill memory
            if (license != null)
                _cache.Set(cacheKey, license, CacheDuration);
            return license;
        }
        public void WriteLog(string? hardwareId, string? requestIp,
                             string result, string? message)
        {
            const string sql = @"
                INSERT INTO ApiLogs (HardwareId, RequestIp, Result, Message, CreatedAt)
                VALUES (@hwId, @ip, @result, @msg, SYSUTCDATETIME())";
            try
            {
                using SqlConnection conn = new SqlConnection(_connStr);
                conn.Open();
                using SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@hwId", (object?)hardwareId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ip", (object?)requestIp ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@result", result);
                cmd.Parameters.AddWithValue("@msg", (object?)message ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
            catch { }
        }
        public void InvalidateCache(string hardwareId)
        {
            _cache.Remove($"license_{hardwareId}");
        }
    }
}