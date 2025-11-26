using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace pract8_trpo
{
    /// <summary>
    /// Логика взаимодействия для AddPacientPage.xaml
    /// </summary>
    public partial class AddPacientPage : Page
    {
        Pacient pacient = new Pacient();
        AppointmentStories pacAS;
        public ObservableCollection<AppointmentStories> PacientAppointmentStory { get; set; } = new();
        public AddPacientPage()
        {
            InitializeComponent();
            pacAS = new AppointmentStories();

            
            DataContext = pacient;
            DataContext = pacAS;

        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            pacient.GenerateId(pacient);
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
