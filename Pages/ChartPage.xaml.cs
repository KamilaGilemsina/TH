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
using LiveCharts;
using LiveCharts.Wpf;

namespace TH.Pages
{
    /// <summary>
    /// Логика взаимодействия для ChartPage.xaml
    /// </summary>
    public partial class ChartPage : Page
    {
        public ChartPage()
        {
            InitializeComponent();
            this.DataContext = this;
            LoadChart();
        }

        public SeriesCollection SeriesCollection { get; set; }
        public List<string> Labels { get; set; }
        public Func<double, string> Formatter { get; set; }

        private void LoadChart()
        {
            int teacherId = UserSession.CurrentPrepodavatel.ID;
            var data = DBClass.db.Chasy
                .Where(c => c.PrepodaratelID == teacherId)
                .GroupBy(c => c.Predmety.Nazvaniye)
                .Select(g => new
                {
                    Subject = g.Key,
                    TotalPlan = g.Sum(x => x.Zaplanirovano),
                    TotalFact = g.Sum(x => x.Fakticheski)
                }).ToList();

            Labels = data.Select(d => d.Subject).ToList();
            SeriesCollection = new SeriesCollection
            {
                new ColumnSeries { Title = "Запланировано", Values = new ChartValues<decimal>(data.Select(d => d.TotalPlan)) },
                new ColumnSeries { Title = "Фактически", Values = new ChartValues<decimal>(data.Select(d => d.TotalFact)) }
            };
            Formatter = value => value.ToString("N0");
        }
    }
}
