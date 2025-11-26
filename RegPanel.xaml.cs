using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Printing;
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
    /// Логика взаимодействия для RegPanel.xaml
    /// </summary>
    public partial class RegPanel : Page
    {
        public Doctor doctor = new();
        public RegPanel()
        {
            InitializeComponent();
            doctor = new Doctor();
            DataContext = doctor;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
                if (!(name.Text == "" || lastName.Text == "" || middleName.Text == "" || special.Text == "" || password.Text == "" || returnPassword.Text == ""))
                {
                    if (password.Text == returnPassword.Text)
                    {
                        doctor.GenerateId(doctor);
                        MessageBox.Show("Вы зарегистрированы!");
                        NavigationService.Navigate(new MainPage(doctor));
                    }
                    else
                        MessageBox.Show("Пароли не совпадают");
                }
                else
                {
                    MessageBox.Show("Заполните все поля");
                }

        }
        private void EnterButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }
    }
}
