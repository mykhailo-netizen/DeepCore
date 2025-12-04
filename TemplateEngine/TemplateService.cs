using System.IO;
using System.Text.Json;
using DeepCore.Models;

namespace DeepCore.TemplateEngine
{
    public static class TemplateService
    {
        // корінь шаблону BusinessSystem (каталог, де .sln, Controllers, Views і т.д.)
        private const string TemplateRoot = @"C:\Users\onili\source\repos\BusinessSystem";

        public static void Generate(ProjectConfig config)
        {
            var targetRoot = Path.Combine(config.OutputPath, config.ProjectName);

            // 1. Копіюємо весь шаблон
            CopyDirectory(TemplateRoot, targetRoot);

            // 2. Підставляємо токени в текстових файлах
            ReplaceTokens(targetRoot, config);

            // 3. Записуємо настройки бізнесу
            WriteSettingsJson(targetRoot, config);

            // 4. Записуємо ролі адмін-зони
            WriteRolesJson(targetRoot, config);

            // 5. Копіюємо CSV + картинки товарів
            ImportProductsAssets(targetRoot, config);

            // 6. Вимикаємо непотрібні модулі
            ApplyModules(targetRoot, config);
        }

        private static void CopyDirectory(string sourceDir, string targetDir)
        {
            Directory.CreateDirectory(targetDir);

            foreach (var file in Directory.GetFiles(sourceDir))
            {
                var dest = Path.Combine(targetDir, Path.GetFileName(file));
                File.Copy(file, dest, overwrite: true);
            }

            foreach (var dir in Directory.GetDirectories(sourceDir))
            {
                var dest = Path.Combine(targetDir, Path.GetFileName(dir));
                CopyDirectory(dir, dest);
            }
        }

        private static void ReplaceTokens(string root, ProjectConfig config)
        {
            foreach (var file in Directory.GetFiles(root, "*.*", SearchOption.AllDirectories))
            {
                // Якщо треба – обмеж по розширеннях
                var ext = Path.GetExtension(file).ToLowerInvariant();
                if (ext is not (".cs" or ".cshtml" or ".json" or ".config" or ".csproj"))
                    continue;

                var text = File.ReadAllText(file);

                text = text
                    .Replace("__PROJECT_TITLE__", config.SiteTitle)
                    .Replace("__PROJECT_NAME__", config.ProjectName)
                    .Replace("__BUSINESS_NAME__", config.BusinessName);

                File.WriteAllText(file, text);
            }
        }

        private static void WriteSettingsJson(string targetRoot, ProjectConfig config)
        {
            var settingsPath = Path.Combine(targetRoot, "deepcore.settings.json");
            var settingsJson = JsonSerializer.Serialize(new
            {
                config.BusinessName,
                config.Email,
                config.Phone,
                config.Address,
                config.LicenseInfo
            }, new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(settingsPath, settingsJson);
        }

        private static void WriteRolesJson(string targetRoot, ProjectConfig config)
        {
            var rolesPath = Path.Combine(targetRoot, "deepcore.roles.json");
            var rolesJson = JsonSerializer.Serialize(config.AdminAreaRoles,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(rolesPath, rolesJson);
        }

        private static void ImportProductsAssets(string targetRoot, ProjectConfig config)
        {
            // CSV
            if (!string.IsNullOrWhiteSpace(config.ProductsCsvPath) &&
                File.Exists(config.ProductsCsvPath))
            {
                File.Copy(
                    config.ProductsCsvPath,
                    Path.Combine(targetRoot, "deepcore.items.csv"),
                    overwrite: true);
            }

            // Зображення
            if (!string.IsNullOrWhiteSpace(config.ProductImagesPath) &&
                Directory.Exists(config.ProductImagesPath))
            {
                var destImgs = Path.Combine(targetRoot, "wwwroot", "images", "products");
                CopyDirectory(config.ProductImagesPath, destImgs);
            }
        }

        // опис модулів
        private class ModuleMap
        {
            public string Id { get; set; } = "";
            public List<string> Paths { get; set; } = new();
        }

        private static void ApplyModules(string targetRoot, ProjectConfig config)
        {
            var mapPath = Path.Combine(targetRoot, "modules.map.json");
            if (!File.Exists(mapPath)) return;

            var json = File.ReadAllText(mapPath);
            var modules = JsonSerializer.Deserialize<List<ModuleMap>>(json) ?? new();

            var disabled = new List<string>();
            if (!config.UseCatalog) disabled.Add("Catalog");
            if (!config.UseOrders) disabled.Add("Orders");
            if (!config.UseAccounts) disabled.Add("Accounts");
            if (!config.UseReports) disabled.Add("Reports");

            foreach (var m in modules.Where(m => disabled.Contains(m.Id)))
            {
                foreach (var rel in m.Paths)
                {
                    var full = Path.Combine(targetRoot, rel);
                    if (Directory.Exists(full)) Directory.Delete(full, true);
                    else if (File.Exists(full)) File.Delete(full);
                }
            }
        }
    }
}
