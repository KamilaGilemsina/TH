using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TH.DB;
using TH.DB.HelpClass;

namespace TH.Pages
{
    /// <summary>
    /// Логика взаимодействия для ApprovalPage.xaml
    /// </summary>
    public partial class ApprovalPage : Page
    {
        public List<KeyValuePair<string, string>> Statuses { get; set; }

        public ApprovalPage()
        {
            InitializeComponent();
            Statuses = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("На согласовании", "На согласовании"),
                new KeyValuePair<string, string>("Утверждено", "Утверждено"),
                new KeyValuePair<string, string>("Отклонено", "Отклонено")
            };
            this.DataContext = this;
            LoadData();
        }

        private void LoadData()
        {
            var data = DBClass.db.Chasy
            .Include("Prepodavateli")
            .Include("Predmety")
            .Include("Gruppy")
            .Where(c => c.Status == "На согласовании")
            .ToList();
            dgChasy.ItemsSource = data;
        }

        private void SaveChanges_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LogHelper.Log("UPDATE", "Chasy", 0, null, "Массовое обновление статусов");
                DBClass.db.SaveChanges();
                MessageBox.Show("Изменения сохранены", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                txtComment.Clear();
                LoadData(); 
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
