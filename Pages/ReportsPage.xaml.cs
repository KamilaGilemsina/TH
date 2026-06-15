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

namespace TH.Pages
{
    /// <summary>
    /// Логика взаимодействия для ReportsPage.xaml
    /// </summary>
    public partial class ReportsPage : Page
    {
        public ReportsPage()
        {
            InitializeComponent();
            cmbGod.ItemsSource = DBClass.db.UchebnyeGody.ToList();
        }

        private void GenerateReport_Click(object sender, RoutedEventArgs e)
        {
            if (cmbGod.SelectedValue == null) return;
            int godId = (int)cmbGod.SelectedValue;
            int teacherId = UserSession.CurrentPrepodavatel.ID;

            var query = DBClass.db.Chasy
                .Where(c => c.PrepodaratelID == teacherId && c.UchebnyiGodID == godId)
                .Select(c => new
                {
                    Nazvaniye = c.Predmety.Nazvaniye,
                    Gruppa = c.Gruppy.Nazvaniye,
                    c.Zaplanirovano,
                    c.Fakticheski,
                    Ekzamen = c.Ekzamen ? "Да" : "Нет"
                }).ToList();

            dgReport.ItemsSource = query;
            decimal totalPlan = query.Sum(x => x.Zaplanirovano);
            decimal totalFact = query.Sum(x => x.Fakticheski);
            txtTotal.Text = $"Итого: запланировано {totalPlan} ч., фактически {totalFact} ч.";
        }

        private void ExportExcel_Click(object sender, RoutedEventArgs e)
        {
            if (dgReport.ItemsSource == null)
            {
                MessageBox.Show("Сначала сформируйте отчёт", "Экспорт в Excel");
                return;
            }

            ExcelExporter.ExportDataGridToExcel(dgReport, "TeacherHoursReport");
        }
    }
}
