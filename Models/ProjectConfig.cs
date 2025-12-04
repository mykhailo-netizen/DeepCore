using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeepCore.Models
{
        public class ProjectConfig
        {
        // Базова інформація
        public string ProjectName { get; set; } = string.Empty;
        public string SiteTitle { get; set; } = string.Empty;
        public string OutputPath { get; set; } = string.Empty;

        // Контакти / футер
        public string BusinessName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string LicenseInfo { get; set; } = string.Empty;

        // Модулі
        public bool UseCatalog { get; set; }
        public bool UseOrders { get; set; }
        public bool UseAccounts { get; set; }
        public bool UseReports { get; set; }

        // Ролі
        public List<string> AdminAreaRoles { get; set; } = new();

        // Дані товарів
        public string ProductsCsvPath { get; set; } = string.Empty;
        public string ProductImagesPath { get; set; } = string.Empty;
    }
  
}
