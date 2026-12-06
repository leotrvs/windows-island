using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace WindowsIsland
{
    // The Cloudflare API token, in a file encrypted for this Windows user (DPAPI), as with the Discord data. It never goes into
    // settings.json, a log or a message, and is only sent to api.cloudflare.com.
    static class CloudflareSecrets
    {
        static string FilePath
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WindowsIsland", "cloudflare.dat"); }
        }

        public static string LoadToken()
        {
            try
            {
                if (!File.Exists(FilePath)) return "";
                return Encoding.UTF8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(FilePath), null, DataProtectionScope.CurrentUser));
            }
            catch (Exception)
            {
                return ""; // Unreadable (another user, a damaged file): start clean
            }
        }

        public static void SaveToken(string token)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                File.WriteAllBytes(FilePath, ProtectedData.Protect(Encoding.UTF8.GetBytes(token ?? ""), null, DataProtectionScope.CurrentUser));
            }
            catch (Exception)
            {
            }
        }

        public static void Delete()
        {
            try { if (File.Exists(FilePath)) File.Delete(FilePath); }
            catch (Exception) { }
        }
    }
}
