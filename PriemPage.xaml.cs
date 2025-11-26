using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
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

namespace pract8_trpo
{
    /// <summary>
    /// Логика взаимодействия для PriemPage.xaml
    /// </summary>
    public partial class PriemPage : Page
    {
        private Pacient pacient;
        private Doctor doctor;
        AppointmentStories pacAS;
        public Pacient? SelectedPacient { get; set; }
        public ObservableCollection<Pacient> Pacients { get; set; } = new ObservableCollection<Pacient>();
        public ObservableCollection<AppointmentStories> PacientAppointmentStory { get; set; } = new();
        public PriemPage(ObservableCollection<Pacient> PacientList, Pacient pac, Doctor doctor)
        {
            pacient = pac;
            InitializeComponent();
            this.doctor = doctor;
            Pacients = PacientList;

            pacAS = new AppointmentStories();
            list.DataContext = pacient;
            info.DataContext = pacient;
            Pri.DataContext = pacAS;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            doctor.Addmission(pacient, pacAS.Date, doctor.Id, pacAS.Diagnosis, pacAS.Recomendations);
            NavigationService.GoBack();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
