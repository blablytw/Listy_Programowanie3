using System.IO;
using System.Text.Json;

namespace Library.Services;

public static class AppConfig
{
    public static string ConnectionString
    {
        get
        {
            string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            return doc.RootElement.GetProperty("ConnectionStrings").GetProperty("Library").GetString()!;
        }
    }
}
