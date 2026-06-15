using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;
using TH.DB;
using TH.DB.HelpClass;

namespace TH.Windows
{
    /// <summary>
    /// Логика взаимодействия для YearEditWindow.xaml
    /// </summary>
    public partial class YearEditWindow : Window
    {
        public YearEditWindow()
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGodName.Text))
            {
                MessageBox.Show("Введите название учебного года", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!dpDataNachala.SelectedDate.HasValue || !dpDataOkonchaniya.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите даты начала и окончания", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (DBClass.db.UchebnyeGody.Any(y => y.GodName == txtGodName.Text))
            {
                MessageBox.Show("Учебный год с таким названием уже существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newYear = new UchebnyeGody
            {
                GodName = txtGodName.Text,
                DataNachala = dpDataNachala.SelectedDate.Value,
                DataOkonchaniya = dpDataOkonchaniya.SelectedDate.Value
            };

            DBClass.db.UchebnyeGody.Add(newYear);
            DBClass.db.SaveChanges();
            LogHelper.Log("ADD", "UchebnyeGody", newYear.ID, null, newYear.GodName);

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
