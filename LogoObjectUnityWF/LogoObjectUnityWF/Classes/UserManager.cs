using LogoObjectUnityWF.Models;
using System;
using System.Data;

namespace LogoObjectUnityWF.Classes
{
    public static class UserManager
    {
        // ── Giriş ────────────────────────────────────────────────────────────────
        public static LoginResult Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return Fail("Kullanıcı adı ve şifre boş bırakılamaz.");
            DataRow row = SqlCRUD.GetRow(
                "SELECT * FROM Users WHERE Username = @u COLLATE NOCASE;",
                new QueryParam("@u", username.Trim()));
            if (row == null)
                return Fail("Kullanıcı bulunamadı.");
            if (!Convert.ToBoolean(Convert.ToInt32(row["IsActive"])))
                return Fail("Bu hesap pasif durumdadır.");
            string storedPlain = DatabaseManager.Decrypt(row["Password"].ToString());
            if (storedPlain != password)
                return Fail("Şifre hatalı.");
            UserModel user = RowToModel(row);
            SqlCRUD.WriteLog("INFO", $"Giriş başarılı: {user.Username} ({user.Role})");
            return new LoginResult { Success = true, Message = "Giriş başarılı.", User = user };
        }
        // ── Tüm kullanıcıları getir ──────────────────────────────────────────────
        public static DataTable GetAll()
        {
            return SqlCRUD.GetTable(
                "SELECT Id, Username, FullName, Role, Theme, IsActive, CreatedAt, UpdatedAt " +
                "FROM Users ORDER BY Id;");
        }
        // ── Tek kullanıcı getir ──────────────────────────────────────────────────
        public static UserModel GetById(int id)
        {
            DataRow row = SqlCRUD.GetRow(
                "SELECT * FROM Users WHERE Id = @id;",
                new QueryParam("@id", id));
            return row == null ? null : RowToModel(row);
        }
        public static UserModel GetByUsername(string username)
        {
            DataRow row = SqlCRUD.GetRow(
                "SELECT * FROM Users WHERE Username = @u COLLATE NOCASE;",
                new QueryParam("@u", username.Trim()));
            return row == null ? null : RowToModel(row);
        }
        // ── Kullanıcı oluştur ────────────────────────────────────────────────────
        public static long CreateUser(UserModel model)
        {
            ValidateModel(model);
            long id = SqlCRUD.Insert("Users",
                new QueryParam("@Username", model.Username.Trim()),
                new QueryParam("@Password", DatabaseManager.Encrypt(model.Password)),
                new QueryParam("@FullName", model.FullName ?? string.Empty),
                new QueryParam("@Role", model.Role ?? "user"),
                new QueryParam("@Theme", model.Theme ?? "dark"),
                new QueryParam("@IsActive", model.IsActive ? 1 : 0));
            SqlCRUD.WriteLog("INFO", $"Kullanıcı oluşturuldu: {model.Username} ({model.Role})");
            return id;
        }
        // ── Kullanıcı güncelle (şifre hariç) ────────────────────────────────────
        public static int UpdateUser(UserModel model)
        {
            ValidateModel(model);
            // Mevcut kullanıcıyı çek
            if (Session.Current?.Id == model.Id && !model.IsActive)
                throw new InvalidOperationException("Kendi hesabınızı pasife alamazsınız.");
            UserModel existing = GetById(model.Id);
            if (existing == null) return 0;
            // Aktif admin koruması:
            // Eğer mevcut kullanıcı aktif admin ise
            // ve güncellemeyle pasife alınıyor veya rolü değiştiriliyorsa izin verme
            if (existing.IsAdmin && existing.IsActive)
            {
                object activeAdminCount = SqlCRUD.GetScalar(
                    "SELECT COUNT(*) FROM Users WHERE Role='admin' AND IsActive=1;");
                bool roleDegraded = model.Role != "admin";
                bool beingDeactivated = !model.IsActive;
                if ((roleDegraded || beingDeactivated) && Convert.ToInt32(activeAdminCount) <= 1)
                    throw new InvalidOperationException(
                        "Sistemdeki son aktif admin kullanıcısına müdahale edilemez.\n" +
                        "Önce başka bir admin tanımlayın.");
            }
            int affected = SqlCRUD.Update("Users",
                where: new[] { new QueryParam("@Id", model.Id) },
                set: new[]
                {
            new QueryParam("@Username",  model.Username.Trim()),
            new QueryParam("@FullName",  model.FullName ?? string.Empty),
            new QueryParam("@Role",      model.Role     ?? "user"),
            new QueryParam("@Theme",     model.Theme    ?? "dark"),
            new QueryParam("@IsActive",  model.IsActive ? 1 : 0),
            new QueryParam("@UpdatedAt", Now())
                });
            SqlCRUD.WriteLog("INFO", $"Kullanıcı güncellendi: Id={model.Id}");
            return affected;
        }
        // ── Şifre güncelle ───────────────────────────────────────────────────────
        public static int ChangePassword(int userId, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword))
                throw new ArgumentException("Yeni şifre boş olamaz.");
            if (newPassword.Length < 3)
                throw new ArgumentException("Şifre en az 3 karakter olmalıdır.");
            int affected = SqlCRUD.Update("Users",
                where: new[] { new QueryParam("@Id", userId) },
                set: new[]
                {
                    new QueryParam("@Password",  DatabaseManager.Encrypt(newPassword)),
                    new QueryParam("@UpdatedAt", Now())
                });
            SqlCRUD.WriteLog("INFO", $"Şifre değiştirildi: UserId={userId}");
            return affected;
        }
        // ── Aktif / Pasif ────────────────────────────────────────────────────────
        public static int SetActive(int userId, bool isActive)
        {
            UserModel u = GetById(userId);
            if (u == null) return 0;
            if (!isActive)
            {
                // Kullanıcı kendini pasife alamaz
                if (Session.Current?.Id == userId)
                    throw new InvalidOperationException("Kendi hesabınızı pasife alamazsınız.");
                // Admin pasife alınıyorsa başka aktif admin kalmalı
                if (u.IsAdmin)
                {
                    object adminCount = SqlCRUD.GetScalar(
                        "SELECT COUNT(*) FROM Users WHERE Role='admin' AND IsActive=1 AND Id != @id;",
                        new QueryParam("@id", userId));
                    if (Convert.ToInt32(adminCount) == 0)
                        throw new InvalidOperationException("Sistemde en az 1 aktif admin olmalıdır.");
                }
                // Sistemde en az 1 aktif kullanıcı kalmalı
                object activeCount = SqlCRUD.GetScalar(
                    "SELECT COUNT(*) FROM Users WHERE IsActive=1 AND Id != @id;",
                    new QueryParam("@id", userId));
                if (Convert.ToInt32(activeCount) == 0)
                    throw new InvalidOperationException("Sistemde en az 1 aktif kullanıcı olmalıdır.");
            }
            int affected = SqlCRUD.Update("Users",
                where: new[] { new QueryParam("@Id", userId) },
                set: new[]
                {
                    new QueryParam("@IsActive",  isActive ? 1 : 0),
                    new QueryParam("@UpdatedAt", Now())
                });

            SqlCRUD.WriteLog("INFO", $"Kullanıcı {(isActive ? "aktif" : "pasif")} yapıldı: UserId={userId}");
            return affected;
        }
        // ── Tema kaydet ──────────────────────────────────────────────────────────
        public static int SaveTheme(int userId, string theme)
        {
            if (theme != "dark" && theme != "light")
                throw new ArgumentException("Geçersiz tema. 'dark' veya 'light' olmalıdır.");
            return SqlCRUD.Update("Users",
                where: new[] { new QueryParam("@Id", userId) },
                set: new[]
                {
                    new QueryParam("@Theme",     theme),
                    new QueryParam("@UpdatedAt", Now())
                });
        }
        // ── Kullanıcı sil ────────────────────────────────────────────────────────
        public static int DeleteUser(int userId)
        {
            UserModel u = GetById(userId);
            if (u == null) return 0;
            // Kullanıcı kendini silemez
            if (Session.Current?.Id == userId)
                throw new InvalidOperationException("Kendi hesabınızı silemezsiniz.");
            // Sistemde en az 1 kullanıcı kalmalı
            object totalCount = SqlCRUD.GetScalar("SELECT COUNT(*) FROM Users;");
            if (Convert.ToInt32(totalCount) <= 1)
                throw new InvalidOperationException("Sistemde en az 1 kullanıcı olmalıdır.");
            // Admin siliniyorsa — silinecek admin hariç başka aktif admin var mı?
            if (u.IsAdmin)
            {
                object adminCount = SqlCRUD.GetScalar(
                    "SELECT COUNT(*) FROM Users WHERE Role='admin' AND IsActive=1 AND Id != @id;",
                    new QueryParam("@id", userId));
                if (Convert.ToInt32(adminCount) == 0)
                    throw new InvalidOperationException(
                        "Sistemde en az 1 aktif admin olmalıdır.\n" +
                        "Bu kullanıcıyı silmeden önce başka bir admin tanımlayın.");
            }
            int affected = SqlCRUD.Delete("Users", new QueryParam("@Id", userId));
            SqlCRUD.WriteLog("INFO", $"Kullanıcı silindi: {u.Username}");
            return affected;
        }
        // ════════════════════════════════════════════════════════════════════════
        //  PRIVATE
        // ════════════════════════════════════════════════════════════════════════
        private static UserModel RowToModel(DataRow row)
        {
            return new UserModel
            {
                Id = Convert.ToInt32(row["Id"]),
                Username = row["Username"].ToString(),
                Password = DatabaseManager.Decrypt(row["Password"].ToString()),
                FullName = row["FullName"].ToString(),
                Role = row["Role"].ToString(),
                Theme = row["Theme"].ToString(),
                IsActive = Convert.ToBoolean(Convert.ToInt32(row["IsActive"])),
                CreatedAt = row["CreatedAt"].ToString(),
                UpdatedAt = row["UpdatedAt"].ToString()
            };
        }
        private static void ValidateModel(UserModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Username))
                throw new ArgumentException("Kullanıcı adı boş olamaz.");
            if (model.Username.Trim().Length < 3)
                throw new ArgumentException("Kullanıcı adı en az 3 karakter olmalıdır.");
            if (model.Id == 0 && string.IsNullOrWhiteSpace(model.Password))
                throw new ArgumentException("Şifre boş olamaz.");
            if (!string.IsNullOrWhiteSpace(model.Password) && model.Password.Length < 3)
                throw new ArgumentException("Şifre en az 3 karakter olmalıdır.");
            if (model.Role != "admin" && model.Role != "user")
                throw new ArgumentException("Rol 'admin' veya 'user' olmalıdır.");
            // Aynı kullanıcı adı başkasına ait olamaz
            object existingId = SqlCRUD.GetScalar(
                "SELECT Id FROM Users WHERE Username = @u COLLATE NOCASE;",
                new QueryParam("@u", model.Username.Trim()));
            if (existingId != null && Convert.ToInt32(existingId) != model.Id)
                throw new ArgumentException($"'{model.Username}' kullanıcı adı zaten kullanılıyor.");
        }
        private static string Now() =>
            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        private static LoginResult Fail(string msg) =>
            new LoginResult { Success = false, Message = msg, User = null };
    }
}