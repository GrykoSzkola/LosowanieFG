using LosowanieFG.Models;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace LosowanieFG.Views
{
    public partial class MainPage : ContentPage
    {
        private ObservableCollection<Class> classes = new ObservableCollection<Class>();
        private Class currentClass;
        private int luckyNumber;

        public MainPage()
        {
            InitializeComponent();
            LoadClasses();
            LoadLuckyNumber();
            ClassPicker.ItemsSource = classes;
            ClassPicker.ItemDisplayBinding = new Binding("ClassName");
        }

        private void LoadLuckyNumber()
        {
            int maxStudents = Math.Max(1, classes.Any() ? classes.Max(c => c.Students.Count) : 1);
            var random = new Random();
            luckyNumber = random.Next(1, maxStudents + 1);
            Preferences.Set("LuckyNumber", luckyNumber);
            LuckyNumberLabel.Text = $"Szczęśliwy numerek: {luckyNumber}";
        }

        private void LoadClasses()
        {
            classes.Clear();
            foreach (var cls in FileService.LoadAllClasses())
                classes.Add(cls);
        }

        private void ClassPicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ClassPicker.SelectedItem is Class selected)
            {
                currentClass = selected;
                UpdateStudentNumbers();
                StudentsCollectionView.ItemsSource = currentClass.Students;
                RefreshStudentList();
                UpdateRecentDrawsLabel();
            }
        }

        private void AddClass_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NewClassEntry.Text))
                return;
            string className = NewClassEntry.Text.Trim();
            if (classes.Any(c => c.ClassName == className))
            {
                DisplayAlert("blad", "Klasa już istnieje", "OK");
                return;
            }
            var newClass = new Class { ClassName = className };
            classes.Add(newClass);
            FileService.SaveClass(newClass);
            NewClassEntry.Text = string.Empty;
            ClassPicker.SelectedItem = newClass;

            LoadLuckyNumber();
        }

        private void AddStudent_Clicked(object sender, EventArgs e)
        {
            if (currentClass == null)
            {
                DisplayAlert("blad", "Najpierw wybierz klasę", "OK");
                return;
            }
            if (string.IsNullOrWhiteSpace(NewStudentEntry.Text))
                return;
            var student = new Student { Name = NewStudentEntry.Text.Trim() };
            currentClass.Students.Add(student);
            UpdateStudentNumbers();
            RefreshStudentList();
            FileService.SaveClass(currentClass);
            NewStudentEntry.Text = string.Empty;

            LoadLuckyNumber();
        }

        private void CheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            if (currentClass != null)
                FileService.SaveClass(currentClass);
        }

        private void DrawButton_Clicked(object sender, EventArgs e)
        {
            if (currentClass == null)
            {
                DisplayAlert("blad", "Wybierz klasę", "OK");
                return;
            }

            var availableIds = currentClass.GetAvailableStudentIds(luckyNumber);
            if (availableIds.Count == 0)
            {
                DrawResultLabel.Text = "brak dostępnych uczniów";
                return;
            }

            var random = new Random();
            int index = random.Next(availableIds.Count);
            var drawnId = availableIds[index];
            var drawnStudent = currentClass.Students.First(s => s.Id == drawnId);

            currentClass.AddToRecentDraw(drawnId);

            FileService.SaveClass(currentClass);

            DrawResultLabel.Text = $"Wylosowano: {drawnStudent.Name}";
            UpdateRecentDrawsLabel();
        }

        private void UpdateRecentDrawsLabel()
        {
            if (currentClass == null || currentClass.RecentDrawQueue.Count == 0)
            {
                RecentDrawsLabel.Text = "brak";
                return;
            }

            var names = currentClass.RecentDrawQueue
                .Select(id => currentClass.Students.FirstOrDefault(s => s.Id == id)?.Name ?? "?")
                .ToList();
            RecentDrawsLabel.Text = string.Join(" → ", names);
        }

        private void UpdateStudentNumbers()
        {
            if (currentClass == null) return;
            for (int i = 0; i < currentClass.Students.Count; i++)
            {
                currentClass.Students[i].Number = i + 1;
            }
        }

        private void RemoveSpecificStudent_Clicked(object sender, EventArgs e)
        {
            if (currentClass == null) return;
            var button = sender as Button;
            var studentId = (Guid)button.CommandParameter;
            var student = currentClass.Students.FirstOrDefault(s => s.Id == studentId);
            if (student != null)
            {
                currentClass.Students.Remove(student);
                currentClass.RemoveFromRecentDraw(studentId);
                UpdateStudentNumbers();
                RefreshStudentList();
                FileService.SaveClass(currentClass);

                LoadLuckyNumber();
            }
        }

        private void RefreshStudentList()
        {
            if (StudentsCollectionView == null) return;

            var items = StudentsCollectionView.ItemsSource;
            StudentsCollectionView.ItemsSource = null;
            StudentsCollectionView.ItemsSource = currentClass?.Students;
        }
    }
}