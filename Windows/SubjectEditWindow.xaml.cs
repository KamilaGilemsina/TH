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
    /// Логика взаимодействия для SubjectEditWindow.xaml
    /// </summary>
    public partial class SubjectEditWindow : Window
    {
        public SubjectEditWindow()
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название предмета", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int kredity = 3;
            if (!string.IsNullOrWhiteSpace(txtKredity.Text) && !int.TryParse(txtKredity.Text, out kredity))
            {
                MessageBox.Show("Кредиты должны быть целым числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newSubject = new Predmety
            {
                Nazvaniye = txtName.Text,
                Kredity = kredity,
                Kafedra = string.IsNullOrWhiteSpace(txtKafedra.Text) ? null : txtKafedra.Text
            };

            DBClass.db.Predmety.Add(newSubject);
            DBClass.db.SaveChanges();
            LogHelper.Log("ADD", "Predmety", newSubject.ID, null, newSubject.Nazvaniye);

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
