using LogoObjectUnityWF.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;

namespace LogoObjectUnityWF.Classes
{
    // ════════════════════════════════════════════════════════════════════════════
    //  YARDIMCI TİP:  QueryParam
    //  Kullanım:  new QueryParam("@kolon", deger)
    //             new QueryParam("@kolon", deger, encrypt: true)   ← şifreli kayıt
    // ════════════════════════════════════════════════════════════════════════════
    public class QueryParam
    {
        public string Name { get; }
        public object Value { get; }
        public bool Encrypted { get; }
        public QueryParam(string name, object value, bool encrypt = false)
        {
            Name = name;
            Value = value;
            Encrypted = encrypt;
        }
    }
  
    // ════════════════════════════════════════════════════════════════════════════
    //  SqlCRUD  —  Genel amaçlı SQLite CRUD katmanı
    // ════════════════════════════════════════════════════════════════════════════
    public static class SqlCRUD
    {
        // ────────────────────────────────────────────────────────────────────────
        //  SELECT  →  DataTable
        // ────────────────────────────────────────────────────────────────────────
        /// <summary>
        /// Serbest SELECT çalıştırır, DataTable döner.
        /// <para>Örnek: GetTable("SELECT * FROM AppLog WHERE Level=@lv", new QueryParam("@lv","ERROR"))</para>
        /// </summary>
        public static DataTable GetTable(string sql, params QueryParam[] parameters)
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            using (SQLiteCommand cmd = Build(conn, sql, parameters))
            using (SQLiteDataAdapter ada = new SQLiteDataAdapter(cmd))
                ada.Fill(dt);
            return dt;
        }
        /// <summary>
        /// Tek bir satır döner. Sonuç yoksa null.
        /// <para>Örnek: GetRow("SELECT * FROM SqlSettings WHERE Id=@id", new QueryParam("@id",1))</para>
        /// </summary>
        public static DataRow GetRow(string sql, params QueryParam[] parameters)
        {
            DataTable dt = GetTable(sql, parameters);
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }
        /// <summary>
        /// Tek hücre döner. Sonuç yoksa null.
        /// <para>Örnek: GetScalar("SELECT COUNT(*) FROM AppLog")</para>
        /// </summary>
        public static object GetScalar(string sql, params QueryParam[] parameters)
        {
            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            using (SQLiteCommand cmd = Build(conn, sql, parameters))
            {
                object result = cmd.ExecuteScalar();
                return result == DBNull.Value ? null : result;
            }
        }
        // ────────────────────────────────────────────────────────────────────────
        //  INSERT
        // ────────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Tabloya yeni satır ekler, eklenen satırın ROWID'sini döner.
        /// <para>
        /// Örnek:
        /// <code>
        /// Insert("AppLog",
        ///     new QueryParam("@Level",   "INFO"),
        ///     new QueryParam("@Message", "Test log"));
        /// </code>
        /// </para>
        /// </summary>
        public static long Insert(string tableName, params QueryParam[] parameters)
        {
            // Kolon adı = parametre adından @ çıkarılır
            List<string> cols = new List<string>();
            List<string> pars = new List<string>();
            foreach (QueryParam p in parameters)
            {
                cols.Add(p.Name.TrimStart('@'));
                pars.Add(p.Name);
            }
            string sql = $"INSERT INTO {tableName} ({string.Join(", ", cols)}) " +
                         $"VALUES ({string.Join(", ", pars)});";
            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            using (SQLiteCommand cmd = Build(conn, sql, parameters))
            {
                cmd.ExecuteNonQuery();
                return conn.LastInsertRowId;
            }
        }
        // ────────────────────────────────────────────────────────────────────────
        //  UPDATE
        // ────────────────────────────────────────────────────────────────────────

        /// <summary>
        /// WHERE koşullu UPDATE çalıştırır, etkilenen satır sayısını döner.
        /// <para>
        /// Örnek — tek satır ayar tablosu güncellemesi:
        /// <code>
        /// Update("SqlSettings",
        ///     where:  new[] { new QueryParam("@Id", 1) },
        ///     set:    new[] { new QueryParam("@Server",   "127.0.0.1", encrypt:true),
        ///                     new QueryParam("@Database_","LOGO",       encrypt:true),
        ///                     new QueryParam("@Username", "sa",         encrypt:true),
        ///                     new QueryParam("@Password", "1234",       encrypt:true) });
        /// </code>
        /// </para>
        /// </summary>
        public static int Update(string tableName,
                                 QueryParam[] where,
                                 QueryParam[] set)
        {
            List<string> setParts = new List<string>();
            foreach (QueryParam p in set)
                setParts.Add($"{p.Name.TrimStart('@')} = {p.Name}");
            List<string> whereParts = new List<string>();
            foreach (QueryParam p in where)
                whereParts.Add($"{p.Name.TrimStart('@')} = {p.Name}");
            string sql = $"UPDATE {tableName} " +
                         $"SET {string.Join(", ", setParts)} " +
                         $"WHERE {string.Join(" AND ", whereParts)};";
            // SET ve WHERE parametrelerini birleştir
            List<QueryParam> allParams = new List<QueryParam>(set);
            allParams.AddRange(where);
            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            using (SQLiteCommand cmd = Build(conn, sql, allParams.ToArray()))
                return cmd.ExecuteNonQuery();
        }
        // ────────────────────────────────────────────────────────────────────────
        //  DELETE
        // ────────────────────────────────────────────────────────────────────────
        /// <summary>
        /// WHERE koşullu DELETE, etkilenen satır sayısını döner.
        /// <para>Örnek: Delete("AppLog", new QueryParam("@Level","ERROR"))</para>
        /// </summary>
        public static int Delete(string tableName, params QueryParam[] where)
        {
            List<string> whereParts = new List<string>();
            foreach (QueryParam p in where)
                whereParts.Add($"{p.Name.TrimStart('@')} = {p.Name}");
            string sql = $"DELETE FROM {tableName} WHERE {string.Join(" AND ", whereParts)};";
            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            using (SQLiteCommand cmd = Build(conn, sql, where))
                return cmd.ExecuteNonQuery();
        }
        // ────────────────────────────────────────────────────────────────────────
        //  RAW EXECUTE  (özel SQL için)
        // ────────────────────────────────────────────────────────────────────────
        /// <summary>
        /// Serbest SQL çalıştırır, etkilenen satır sayısını döner.
        /// UPDATE/DELETE/PRAGMA gibi durumlar için.
        /// <para>Örnek: Execute("DELETE FROM AppLog WHERE CreatedAt &lt; @date", new QueryParam("@date","2024-01-01"))</para>
        /// </summary>
        public static int Execute(string sql, params QueryParam[] parameters)
        {
            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            using (SQLiteCommand cmd = Build(conn, sql, parameters))
                return cmd.ExecuteNonQuery();
        }
        // ════════════════════════════════════════════════════════════════════════
        //  ÖZEL HAZIR FONKSIYONLAR
        // ════════════════════════════════════════════════════════════════════════
        // ── AppLog ──────────────────────────────────────────────────────────────
        /// <summary>Log satırı ekler.</summary>
        public static void WriteLog(string level, string message, string detail = null)
        {
            try
            {
                Insert("AppLog",
                    new QueryParam("@Level", level?.ToUpper() ?? "INFO"),
                    new QueryParam("@Message", message ?? string.Empty),
                    new QueryParam("@Detail", (object)detail ?? DBNull.Value));
            }
            catch { /* Log yazılamazsa sessizce geç */ }
        }
        /// <summary>Son N log kaydını getirir, opsiyonel seviye filtresi ile.</summary>
        public static DataTable ReadLogs(int limit = 500, string levelFilter = null)
        {
            if (!string.IsNullOrWhiteSpace(levelFilter))
                return GetTable(
                    "SELECT Id, Level, Message, Detail, CreatedAt FROM AppLog WHERE Level=@lv ORDER BY Id DESC LIMIT @lmt;",
                    new QueryParam("@lv", levelFilter.ToUpper()),
                    new QueryParam("@lmt", limit));
            return GetTable(
                "SELECT Id, Level, Message, Detail, CreatedAt FROM AppLog ORDER BY Id DESC LIMIT @lmt;",
                new QueryParam("@lmt", limit));
        }
        /// <summary>Belirtilen günden eski logları temizler, silinen satır sayısını döner.</summary>
        public static int PurgeLogs(int olderThanDays = 30)
        {
            int affected = Execute(
                "DELETE FROM AppLog WHERE CreatedAt < datetime('now', @days, 'localtime');",
                new QueryParam("@days", $"-{olderThanDays} days"));
            WriteLog("INFO", $"Log temizleme: {affected} kayıt silindi ({olderThanDays} günden eski).");
            return affected;
        }
        // ── SqlSettings ─────────────────────────────────────────────────────────
        /// <summary>SQL Server ayarlarını şifreli kaydeder.</summary>
        public static void SaveSqlSettings(string server, string database,
                                           string username, string password)
        {
            Update("SqlSettings",
                where: new[] { new QueryParam("@Id", 1) },
                set: new[]
                {
                    new QueryParam("@Server",    DatabaseManager.Encrypt(server)),
                    new QueryParam("@Database_", DatabaseManager.Encrypt(database)),
                    new QueryParam("@Username",  DatabaseManager.Encrypt(username)),
                    new QueryParam("@Password",  DatabaseManager.Encrypt(password)),
                    new QueryParam("@UpdatedAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
                });
            WriteLog("INFO", "SQL Server ayarları kaydedildi.");
        }
        /// <summary>SQL Server ayarlarını çözülmüş model olarak döner.</summary>
        public static SqlSettingsModel LoadSqlSettings()
        {
            DataRow row = GetRow("SELECT * FROM SqlSettings WHERE Id=1;");
            if (row == null) return new SqlSettingsModel();
            return new SqlSettingsModel
            {
                Server = DatabaseManager.Decrypt(row["Server"].ToString()),
                Database = DatabaseManager.Decrypt(row["Database_"].ToString()),
                Username = DatabaseManager.Decrypt(row["Username"].ToString()),
                Password = DatabaseManager.Decrypt(row["Password"].ToString())
            };
        }
        // ── LogoSettings ────────────────────────────────────────────────────────
        /// <summary>LOGO ayarlarını şifreli kaydeder.</summary>
        public static void SaveLogoSettings(string setupPath, string username,
                                            string password, string firmaNo,
                                            string donemNo, string firmaDB)
        {
            Update("LogoSettings",
                where: new[] { new QueryParam("@Id", 1) },
                set: new[]
                {
                    new QueryParam("@SetupPath", DatabaseManager.Encrypt(setupPath)),
                    new QueryParam("@Username",  DatabaseManager.Encrypt(username)),
                    new QueryParam("@Password",  DatabaseManager.Encrypt(password)),
                    new QueryParam("@FirmaNo",   DatabaseManager.Encrypt(firmaNo)),
                    new QueryParam("@DonemNo",   DatabaseManager.Encrypt(donemNo)),
                    new QueryParam("@FirmaDB",   DatabaseManager.Encrypt(firmaDB)),
                    new QueryParam("@UpdatedAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
                });
            WriteLog("INFO", "LOGO ayarları kaydedildi.");
        }
        /// <summary>LOGO ayarlarını çözülmüş model olarak döner.</summary>
        public static LogoSettingsModel LoadLogoSettings()
        {
            DataRow row = GetRow("SELECT * FROM LogoSettings WHERE Id=1;");
            if (row == null) return new LogoSettingsModel();
            return new LogoSettingsModel
            {
                SetupPath = DatabaseManager.Decrypt(row["SetupPath"].ToString()),
                Username = DatabaseManager.Decrypt(row["Username"].ToString()),
                Password = DatabaseManager.Decrypt(row["Password"].ToString()),
                FirmaNo = DatabaseManager.Decrypt(row["FirmaNo"].ToString()),
                DonemNo = DatabaseManager.Decrypt(row["DonemNo"].ToString()),
                FirmaDB = DatabaseManager.Decrypt(row["FirmaDB"].ToString())
            };
        }
        // ════════════════════════════════════════════════════════════════════════
        //  PRIVATE  —  Komut oluşturucu
        // ════════════════════════════════════════════════════════════════════════
        private static SQLiteCommand Build(SQLiteConnection conn, string sql,
                                           QueryParam[] parameters)
        {
            SQLiteCommand cmd = new SQLiteCommand(sql, conn);
            if (parameters != null)
            {
                foreach (QueryParam p in parameters)
                {
                    // Encrypted flag varsa değer zaten şifreli gelir,
                    // burada ek işlem yapmıyoruz (Encrypt çağrısı caller'da yapılır).
                    cmd.Parameters.AddWithValue(p.Name, p.Value ?? DBNull.Value);
                }
            }
            return cmd;
        }
    }
    // ════════════════════════════════════════════════════════════════════════════
    //  MODEL SINIFLAR
    // ════════════════════════════════════════════════════════════════════════════
}