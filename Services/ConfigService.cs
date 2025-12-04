using System.IO;
using System.Text.Json;
using DeepCore.Models;

namespace DeepCore.Services
{
    public static class ConfigService
    {
        public static void Save(ProjectConfig config)
        {
            var dir = Path.Combine(config.OutputPath, config.ProjectName);
            Directory.CreateDirectory(dir);

            var path = Path.Combine(dir, "deepcore.config.json");
            var json = JsonSerializer.Serialize(config, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(path, json);
        }
    }
}
