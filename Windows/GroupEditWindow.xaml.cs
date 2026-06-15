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
    /// Логика взаимодействия для GroupEditWindow.xaml
    /// </summary>
    public partial class GroupEditWindow : Window
    {
        public GroupEditWindow()
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название группы", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int kurs = 1;
            if (!string.IsNullOrWhiteSpace(txtKurs.Text) && !int.TryParse(txtKurs.Text, out kurs))
            {
                MessageBox.Show("Курс должен быть целым числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newGroup = new Gruppy
            {
                Nazvaniye = txtName.Text,
                Kurs = kurs,
                Napravlenie = string.IsNullOrWhiteSpace(txtNapravlenie.Text) ? null : txtNapravlenie.Text
            };

            DBClass.db.Gruppy.Add(newGroup);
            DBClass.db.SaveChanges();
            LogHelper.Log("ADD", "Gruppy", newGroup.ID, null, newGroup.Nazvaniye);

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
