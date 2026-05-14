using LogoObjectUnityWF.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogoObjectUnityWF.Models
{
    public static class Session
    {
        public static UserModel Current { get; private set; }
        public static void Login(UserModel user) => Current = user;
        public static void Logout() => Current = null;
        public static bool IsLoggedIn => Current != null;
        public static bool IsAdmin => Current?.IsAdmin == true;
    }
}