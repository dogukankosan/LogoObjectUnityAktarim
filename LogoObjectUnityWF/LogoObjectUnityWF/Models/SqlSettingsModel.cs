using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogoObjectUnityWF.Models
{
    public class SqlSettingsModel
    {
        public string Server { get; set; } = string.Empty;
        public string Database { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool IsConfigured =>
            !string.IsNullOrWhiteSpace(Server) &&
            !string.IsNullOrWhiteSpace(Database);
        public string ToConnectionString(int timeoutSec = 300) =>
            $"Data Source={Server};Initial Catalog={Database};" +
            $"User Id={Username};Password={Password};Connection Timeout={timeoutSec};";
    }
}