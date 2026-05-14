using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogoObjectUnityWF.Models
{
    public class UserModel
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;   // çözülmüş
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "user";         // "admin" | "user"
        public string Theme { get; set; } = "dark";         // "dark"  | "light"
        public bool IsActive { get; set; } = true;
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
        public bool IsAdmin => Role == "admin";
    }
}