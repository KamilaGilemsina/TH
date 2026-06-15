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
using System.Windows.Navigation;
using System.Windows.Shapes;
using TH.DB;
using TH.DB.HelpClass;
using TH.Windows;

namespace TH.Pages
{
    /// <summary>
    /// Логика взаимодействия для AdministrationPage.xaml
    /// </summary>
    public partial class AdministrationPage : Page
    {
        public AdministrationPage()
        {
            InitializeComponent();
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadTeachers();
            LoadSubjects();
            LoadGroups();
            LoadYears();
        }
        private void LoadTeachers()
        {
            dgPrepodavateli.ItemsSource = DBClass.db.Prepodavateli.ToList();
        }

        private void AddTeacher_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new TeacherEditWindow();
            if (dialog.ShowDialog() == true)
            {
                LoadTeachers();
            }
        }

        private void DeleteTeacher_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            var teacher = DBClass.db.Prepodavateli.Find(id);
            if (teacher == null) return;

            bool usedInChasy = DBClass.db.Chasy.Any(c => c.PrepodaratelID == id);
            bool usedInPlany = DBClass.db.Plany.Any(p => p.PrepodaratelID == id);
            bool usedInHistory = DBClass.db.HistoryChasy.Any(h => h.PrepodaratelID == id);
            bool usedInAudit = DBClass.db.AuditLog.Any(a => a.UserID == id);

            if (usedInChasy || usedInPlany || usedInHistory || usedInAudit)
            {
                MessageBox.Show("Невозможно удалить преподавателя, так как он уже участвует в учебном процессе (часы, планы, журналы).",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить преподавателя '{teacher.FIO}'?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                DBClass.db.Prepodavateli.Remove(teacher);
                DBClass.db.SaveChanges();
                LogHelper.Log("DELETE", "Prepodavateli", id, teacher.FIO, null);
                LoadTeachers();
            }
        }

        private void SaveAllTeachers_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                dgPrepodavateli.CommitEdit();
                DBClass.db.SaveChanges();
                LogHelper.Log("UPDATE", "Prepodavateli", 0, null, "Массовое сохранение");
                MessageBox.Show("Изменения сохранены");
                LoadTeachers();
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException ex)
            {
                var sqlEx = ex.InnerException?.InnerException as System.Data.SqlClient.SqlException;
                if (sqlEx != null && sqlEx.Number == 2627) 
                {
                    MessageBox.Show("Ошибка: такой логин уже существует. Измените логин преподавателя на уникальный и попробуйте снова.",
                                    "Конфликт данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}");
                }
                LoadTeachers();
            }
        }

        private void LoadSubjects()
        {
            dgPredmety.ItemsSource = DBClass.db.Predmety.ToList();
        }

        private void AddSubject_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SubjectEditWindow();
            if (dialog.ShowDialog() == true)
                LoadSubjects();
        }

        private void DeleteSubject_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            var subject = DBClass.db.Predmety.Find(id);
            if (subject == null) return;

            bool usedInChasy = DBClass.db.Chasy.Any(c => c.PredmetID == id);
            bool usedInPlany = DBClass.db.Plany.Any(p => p.PredmetID == id);

            if (usedInChasy || usedInPlany)
            {
                MessageBox.Show("Невозможно удалить предмет, так как он используется в учебной нагрузке или планах. Сначала удалите все связанные записи.",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить предмет '{subject.Nazvaniye}'?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                DBClass.db.Predmety.Remove(subject);
                DBClass.db.SaveChanges();
                LogHelper.Log("DELETE", "Predmety", id, subject.Nazvaniye, null);
                LoadSubjects();
            }
        }

        private void SaveAllSubjects_Click(object sender, RoutedEventArgs e)
        {
            dgPredmety.CommitEdit();
            DBClass.db.SaveChanges();
            LogHelper.Log("UPDATE", "Predmety", 0, null, "Массовое сохранение");
            MessageBox.Show("Изменения сохранены");
            LoadSubjects();
        }

        private void LoadGroups()
        {
            dgGruppy.ItemsSource = DBClass.db.Gruppy.ToList();
        }

        private void AddGroup_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new GroupEditWindow();
            if (dialog.ShowDialog() == true)
                LoadGroups();
        }
        private void DataGrid_RowEditEnding(object sender, DataGridRowEditEndingEventArgs e)
        {
            DBClass.db.SaveChanges();
        }
        private void DeleteGroup_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            var group = DBClass.db.Gruppy.Find(id);
            if (group == null) return;

            bool usedInChasy = DBClass.db.Chasy.Any(c => c.GruppaID == id);
            bool usedInPlany = DBClass.db.Plany.Any(p => p.GruppaID == id);

            if (usedInChasy || usedInPlany)
            {
                MessageBox.Show("Невозможно удалить группу, так как она используется в учебной нагрузке или планах.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить группу '{group.Nazvaniye}'?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                DBClass.db.Gruppy.Remove(group);
                DBClass.db.SaveChanges();
                LogHelper.Log("DELETE", "Gruppy", id, group.Nazvaniye, null);
                LoadGroups();
            }
        }

        private void SaveAllGroups_Click(object sender, RoutedEventArgs e)
        {
            dgGruppy.CommitEdit();
            DBClass.db.SaveChanges();
            LogHelper.Log("UPDATE", "Gruppy", 0, null, "Массовое сохранение");
            MessageBox.Show("Изменения в группах сохранены");
            LoadGroups();
        }
        private void LoadYears()
        {
            dgGody.ItemsSource = DBClass.db.UchebnyeGody.ToList();
        }

        private void AddYear_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new YearEditWindow();
            if (dialog.ShowDialog() == true)
                LoadYears();
        }

        private void DeleteYear_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            var year = DBClass.db.UchebnyeGody.Find(id);
            if (year == null) return;

            bool usedInChasy = DBClass.db.Chasy.Any(c => c.UchebnyiGodID == id);
            bool usedInPlany = DBClass.db.Plany.Any(p => p.UchebnyiGodID == id);

            if (usedInChasy || usedInPlany)
            {
                MessageBox.Show("Невозможно удалить учебный год, так как он используется в нагрузке или планах.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить учебный год '{year.GodName}'?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                DBClass.db.UchebnyeGody.Remove(year);
                DBClass.db.SaveChanges();
                LogHelper.Log("DELETE", "UchebnyeGody", id, year.GodName, null);
                LoadYears();
            }
        }

        private void SaveAllYears_Click(object sender, RoutedEventArgs e)
        {
            dgGody.CommitEdit();
            DBClass.db.SaveChanges();
            LogHelper.Log("UPDATE", "UchebnyeGody", 0, null, "Массовое сохранение");
            MessageBox.Show("Изменения в учебных годах сохранены");
            LoadYears();
        }
    }
}
