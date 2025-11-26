using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Printing;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace pract8_trpo
{
    public class Doctor
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string Special { get; set; }
        public int Password { get; set; }
        public List<int> listId = new List<int>();
        public void Save(Doctor doctor)
        {
            var json = JsonSerializer.Serialize(doctor);
            string folderPath = @"..\Doctor";
            string filePath = System.IO.Path.Combine(folderPath, "doc.txt");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
            File.WriteAllText($"D_{doctor.Id}.txt", json);
        }
        public void GenerateId(Doctor doctor)
        {
            listId.Clear();
            Random rand = new Random();
            string[] all = Directory.GetFiles(@"C:\Users\User\Desktop\отчеты\pract8_trpo-main\pract8_trpo\bin\Debug\net8.0-windows", "*.txt", SearchOption.TopDirectoryOnly);
            doctor.Id = "";
            for (int i = 0; i < 5; i++)
            {
                doctor.Id += rand.Next(0, 9);
            }
            for (int i = 0; i < all.Length; i++)
            {
                if (!(all.Contains(doctor.Id)))
                {
                    Save(doctor);
                }
            }
        }
        public void Addmission(Pacient pac, string date, string docId, string diagnosis, string recomendations)
        {
            pac.AppointmentStories.Add(new AppointmentStories
            {
                Date = date,
                DoctorId = docId,
                Diagnosis = diagnosis,
                Recomendations = recomendations
            });
            string directoryPath = @"C:\Users\User\Desktop\отчеты\pract8_trpo-main\pract8_trpo\bin\Debug\net8.0-windows";
            string filePath = Path.Combine(directoryPath, $"P_{pac.IdP}.txt");

            var jsonString = JsonSerializer.Serialize(pac);
            File.WriteAllText(filePath, jsonString, Encoding.UTF8);
        }
        public bool Login(Doctor doctor, TextBox inputBox)
        {
            string[] all = Directory.GetFiles(@"C:\Users\User\Desktop\отчеты\pract8_trpo-main\pract8_trpo", "*.txt", SearchOption.TopDirectoryOnly);
            for (int i = 0; i < all.Length; i++)
            {
                string temp = System.IO.Path.GetFileName(all[i]);
                if (temp.Contains(doctor.Id))
                {
                    var userJson = File.ReadAllText($"D_{doctor.Id}.txt");
                    doctor = JsonSerializer.Deserialize<Doctor>(userJson);
                    int input = int.Parse(inputBox.Text);
                    if (input == doctor.Password)
                    {

                        MessageBox.Show("Вы вошли!" + doctor.Id);
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Неверный пароль");
                        return false;
                    }
                }
                if (!(temp.Contains(doctor.Id)) && i == all.Length - 1)
                {
                    MessageBox.Show("Неверный id");
                    return false;
                }
            }
            return false;
        }
    }
    }
