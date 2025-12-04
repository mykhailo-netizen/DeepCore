using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using DeepCore.TemplateEngine;

namespace DeepCore
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>

    using DeepCore.Models;
    using DeepCore.Services;
    using DeepCore.TemplateEngine;

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private ProjectConfig _config = new();

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            {
                // 1) базові поля
                _config.ProjectName = tbProjectName.Text.Trim();
                _config.SiteTitle = tbSiteTitle.Text.Trim();
                _config.OutputPath = tbOutputPath.Text.Trim();

                _config.BusinessName = tbBusinessName.Text.Trim();
                _config.Email = tbEmail.Text.Trim();
                _config.Phone = tbPhone.Text.Trim();
                _config.Address = tbAddress.Text.Trim();
                _config.LicenseInfo = tbLicenseInfo.Text.Trim();

                // 2) модулі
                _config.UseCatalog = cbCatalog.IsChecked == true;
                _config.UseOrders = cbOrders.IsChecked == true;
                _config.UseAccounts = cbAccounts.IsChecked == true;
                _config.UseReports = cbReports.IsChecked == true;

                // 3) ролі адмін-зони
                _config.AdminAreaRoles.Clear();
                if (cbRoleAdmin.IsChecked == true) _config.AdminAreaRoles.Add("Admin");
                if (cbRoleManager.IsChecked == true) _config.AdminAreaRoles.Add("Manager");

                // 4) дані товарів
                _config.ProductsCsvPath = tbProductsCsvPath.Text.Trim();
                _config.ProductImagesPath = tbProductImagesPath.Text.Trim();

                // 5) валідація мінімуму
                if (string.IsNullOrWhiteSpace(_config.ProjectName) ||
                    string.IsNullOrWhiteSpace(_config.OutputPath))
                {
                    MessageBox.Show("Вкажіть назву проєкту та шлях виводу.");
                    return;
                }

                try
                {
                    ConfigService.Save(_config);
                    TemplateService.Generate(_config);
                    MessageBox.Show("Проєкт успішно згенеровано.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка генерації: " + ex.Message);
                }
            }

        }
    }
}