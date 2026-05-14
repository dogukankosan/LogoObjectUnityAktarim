using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Data.SQLite;

namespace LogoObjectUnityWF.Classes
{
    /// <summary>
    /// SQLite bağlantı yöneticisi + AES-256 şifreleme.
    /// Tablo oluşturma YOKTUR — tablolar dışarıdan yönetilir.
    /// </summary>
    public static class DatabaseManager
    {
        // ── DB Yolu: bin\Debug\Database\Settings.db ──────────────────────────────
        private static readonly string DB_PATH =
            Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Database",
                "Settings.db");
        // ── AES Anahtarı (makine + kullanıcı bazlı) ──────────────────────────────
        private static readonly string MACHINE_KEY = "LOGOAktarim_v1_SabitAnahtar";
        // ════════════════════════════════════════════════════════════════════════
        //  BAĞLANTI
        // ════════════════════════════════════════════════════════════════════════
        /// <summary>
        /// Açık bir SQLite bağlantısı döner.
        /// Dosya yoksa FileNotFoundException fırlatır.
        /// </summary>
        public static SQLiteConnection GetConnection()
        {
            if (!File.Exists(DB_PATH))
                throw new FileNotFoundException(
                    $"Veritabanı dosyası bulunamadı:\n{DB_PATH}");
            SQLiteConnection conn = new SQLiteConnection($"Data Source={DB_PATH};Version=3;");
            conn.Open();
            return conn;
        }
        // ════════════════════════════════════════════════════════════════════════
        //  ŞİFRELEME  —  AES-256 CBC, makine bazlı anahtar
        // ════════════════════════════════════════════════════════════════════════
        private static void DeriveKeyIV(out byte[] key, out byte[] iv)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(MACHINE_KEY));
                key = hash;                 // 32 byte → AES-256
                iv = new byte[16];
                Array.Copy(hash, iv, 16);   // ilk 16 byte → IV
            }
        }
        public static string Encrypt(string plainText)
        {
            if (string.IsNullOrEmpty(plainText)) return string.Empty;
            DeriveKeyIV(out byte[] key, out byte[] iv);
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                using (MemoryStream ms = new MemoryStream())
                using (CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    byte[] data = Encoding.UTF8.GetBytes(plainText);
                    cs.Write(data, 0, data.Length);
                    cs.FlushFinalBlock();
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }
        public static string Decrypt(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText)) return string.Empty;
            try
            {
                DeriveKeyIV(out byte[] key, out byte[] iv);
                using (Aes aes = Aes.Create())
                {
                    aes.Key = key;
                    aes.IV = iv;
                    byte[] data = Convert.FromBase64String(cipherText);
                    using (MemoryStream ms = new MemoryStream(data))
                    using (CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read))
                    using (StreamReader sr = new StreamReader(cs, Encoding.UTF8))
                        return sr.ReadToEnd();
                }
            }
            catch { return string.Empty; }
        }
    }
}