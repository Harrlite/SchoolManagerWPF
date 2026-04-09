using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;

namespace SchoolManagerWPF
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Student> Students { get; set; }
        private readonly string _filePath = "students.json";

        public MainWindow()
        {
            InitializeComponent();
            Students = new ObservableCollection<Student>();
            StudentsGrid.ItemsSource = Students;
            LoadFromFile();
        }

        private void LoadFromFile()
        {
            if (File.Exists(_filePath))
            {
                string json = File.ReadAllText(_filePath);
                var list = JsonSerializer.Deserialize<ObservableCollection<Student>>(json);
                if (list != null)
                {
                    Students.Clear();
                    foreach (var s in list) Students.Add(s);
                }
            }
        }

        private void SaveToFile()
        {
            string json = JsonSerializer.Serialize(Students, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LastNameBox.Text) || string.IsNullOrWhiteSpace(FirstNameBox.Text))
            {
                MessageBox.Show("Фамилия и имя обязательны!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int newId = Students.Count > 0 ? Students.Max(s => s.Id) + 1 : 1;

            var student = new Student
            {
                Id = newId,
                LastName = LastNameBox.Text.Trim(),
                FirstName = FirstNameBox.Text.Trim(),
                Class = ClassBox.Text.Trim(),
                BirthDate = BirthDatePicker.SelectedDate ?? DateTime.Now.AddYears(-10) // значение по умолчанию
            };
            Students.Add(student);
            SaveToFile();
            ClearInputs();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (StudentsGrid.SelectedItem is Student selected)
            {
                selected.LastName = LastNameBox.Text.Trim();
                selected.FirstName = FirstNameBox.Text.Trim();
                selected.Class = ClassBox.Text.Trim();
                selected.BirthDate = BirthDatePicker.SelectedDate ?? selected.BirthDate;
                StudentsGrid.Items.Refresh();
                SaveToFile();
                ClearInputs();
            }
            else
                MessageBox.Show("Выберите ученика для редактирования.");
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (StudentsGrid.SelectedItem is Student selected)
            {
                if (MessageBox.Show($"Удалить {selected.LastName} {selected.FirstName}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    Students.Remove(selected);
                    SaveToFile();
                }
            }
            else
                MessageBox.Show("Выберите ученика для удаления.");
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e) => SaveToFile();

        private void ClearInputs()
        {
            LastNameBox.Clear();
            FirstNameBox.Clear();
            ClassBox.Clear();
            BirthDatePicker.SelectedDate = null;
        }
    }
}