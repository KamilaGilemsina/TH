using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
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
    /// Логика взаимодействия для LoadPlanningPage.xaml
    /// </summary>
    public partial class LoadPlanningPage : Page
    {
        private int? editingId = null;
        private bool isAdminOrChief => UserSession.CurrentPrepodavatel.Role == "Администратор" || UserSession.CurrentPrepodavatel.Role == "ЗавКафедрой";

        public LoadPlanningPage()
        {
            InitializeComponent();
            LoadCombos();
            LoadPlans();
            if (UserSession.CurrentPrepodavatel.Role == "Преподаватель")
            {
                btnCopyFromCurrent.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadCombos()
        {
            cmbPredmet.ItemsSource = DBClass.db.Predmety.ToList();
            cmbGruppa.ItemsSource = DBClass.db.Gruppy.ToList();
            cmbGod.ItemsSource = DBClass.db.UchebnyeGody.OrderByDescending(g => g.DataNachala).ToList();
        }

        private void LoadPlans()
        {
            var query = DBClass.db.Plany
                .Where(p => isAdminOrChief ? true : p.PrepodaratelID == UserSession.CurrentPrepodavatel.ID)
                .Select(p => new
                {
                    p.ID,
                    PredmetNazvanie = p.Predmety.Nazvaniye,
                    GruppaNazvanie = p.Gruppy.Nazvaniye,
                    GodName = p.UchebnyeGody.GodName,
                    p.Zaplanirovano,
                    p.Status,
                    p.Komentariy,
                    ApproveVisible = (p.Status == "На согласовании" && isAdminOrChief) ? Visibility.Visible : Visibility.Collapsed
                })
                .ToList();
            dgPlany.ItemsSource = query;
        }

        private void AddPlan_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm()) return;
            var newPlan = new Plany
            {
                PrepodaratelID = UserSession.CurrentPrepodavatel.ID,
                PredmetID = (int)cmbPredmet.SelectedValue,
                GruppaID = (int)cmbGruppa.SelectedValue,
                UchebnyiGodID = (int)cmbGod.SelectedValue,
                Zaplanirovano = decimal.Parse(txtZaplanirovano.Text),
                Status = "На согласовании",
                DataSozdaniya = DateTime.Now
            };
            DBClass.db.Plany.Add(newPlan);
            DBClass.db.SaveChanges();
            LogHelper.Log("ADD", "Plany", newPlan.ID, null,$"Предмет={newPlan.PredmetID}, Часов={newPlan.Zaplanirovano}");
            LoadPlans();
            ClearForm();
        }

        private void CopyFromCurrent_Click(object sender, RoutedEventArgs e)
        {
            int currentTeacherId = UserSession.CurrentPrepodavatel.ID;
            var currentHours = DBClass.db.Chasy
                .Where(c => c.PrepodaratelID == currentTeacherId)
                .ToList();

            int copied = 0;
            foreach (var ch in currentHours)
            {
                bool exists = DBClass.db.Plany.Any(p => p.PrepodaratelID == currentTeacherId &&
                                                        p.PredmetID == ch.PredmetID &&
                                                        p.GruppaID == ch.GruppaID &&
                                                        p.UchebnyiGodID == ch.UchebnyiGodID);
                if (!exists)
                {
                    var plan = new Plany
                    {
                        PrepodaratelID = currentTeacherId,
                        PredmetID = ch.PredmetID,
                        GruppaID = ch.GruppaID,
                        UchebnyiGodID = ch.UchebnyiGodID,
                        Zaplanirovano = ch.Zaplanirovano,
                        Status = "На согласовании",
                        DataSozdaniya = DateTime.Now
                    };
                    DBClass.db.Plany.Add(plan);
                    copied++;
                }
            }
            DBClass.db.SaveChanges();
            MessageBox.Show($"Скопировано {copied} записей в планы.", "Копирование");
            LoadPlans();
        }

        private void DeletePlan_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            var plan = DBClass.db.Plany.Find(id);
            if (plan != null && MessageBox.Show("Удалить план?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                LogHelper.Log("DELETE", "Plany", id,
            $"Предмет={plan.PredmetID}, Часов={plan.Zaplanirovano}", null);
                DBClass.db.Plany.Remove(plan);
                DBClass.db.SaveChanges();
                LoadPlans();
            }
        }

        private void ApprovePlan_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            var plan = DBClass.db.Plany.Find(id);
            if (plan != null && isAdminOrChief)
            {
                plan.Status = "Утверждено";
                DBClass.db.SaveChanges();
                LogHelper.Log("UPDATE", "Plany", id, "Статус: На согласовании", "Статус: Утверждено");
                LoadPlans();
                MessageBox.Show("План утверждён.", "Успех");
            }
        }

        private void DgPlany_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgPlany.SelectedItem == null) return;
            dynamic selected = dgPlany.SelectedItem;
            editingId = selected.ID;
            var plan = DBClass.db.Plany.Find(editingId.Value);
            if (plan != null)
            {
                cmbPredmet.SelectedValue = plan.PredmetID;
                cmbGruppa.SelectedValue = plan.GruppaID;
                cmbGod.SelectedValue = plan.UchebnyiGodID;
                txtZaplanirovano.Text = plan.Zaplanirovano.ToString();
            }
        }

        private void ClearForm_Click(object sender, RoutedEventArgs e) => ClearForm();

        private void ClearForm()
        {
            editingId = null;
            cmbPredmet.SelectedIndex = -1;
            cmbGruppa.SelectedIndex = -1;
            cmbGod.SelectedIndex = -1;
            txtZaplanirovano.Text = "";
        }

        private bool ValidateForm()
        {
            if (cmbPredmet.SelectedValue == null || cmbGruppa.SelectedValue == null || cmbGod.SelectedValue == null)
            {
                MessageBox.Show("Заполните все поля");
                return false;
            }
            if (!decimal.TryParse(txtZaplanirovano.Text, out _))
            {
                MessageBox.Show("Часы должны быть числом");
                return false;
            }
            return true;
        }
    }
}
