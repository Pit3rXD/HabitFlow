using HabitFlow.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.IO;

namespace HabitFlow.ViewModel
{
    public class HabitListViewModel : INotifyPropertyChanged
    {
        private string _newHabitName;
        public ObservableCollection<Habit> ActiveHabits { get; set; }
        public ObservableCollection<Habit> CompletedHabits { get; set; }

        public string NewHabitName
        {
            get => _newHabitName;
            set
            {
                if (_newHabitName != value)
                {
                    _newHabitName = value;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }
        public ICommand AddHabitCommand { get; }
        public ICommand CompleteHabitCommand { get; }
        public ICommand DeleteHabitCommand { get; }

        public HabitListViewModel()
        {
            ActiveHabits = new ObservableCollection<Habit>();
            CompletedHabits = new ObservableCollection<Habit>();

            LoadHabits();

            AddHabitCommand = new RelayCommand(
                execute: (obj) =>
                {
                    ActiveHabits.Add(new Habit { Name = NewHabitName, IsCompleted = false });
                    NewHabitName = string.Empty;
                    Savehabits();
                },
                canExecute: (obj) =>
                {
                    return !string.IsNullOrWhiteSpace(NewHabitName);
                }
            );

            CompleteHabitCommand = new RelayCommand(
                execute: (obj) =>
                {
                    if (obj is Habit habit)
                    {
                        ActiveHabits.Remove(habit);
                        habit.IsCompleted = true;
                        CompletedHabits.Add(habit);
                        Savehabits();
                    }
                },
                canExecute: (obj) => obj is Habit
            );

            DeleteHabitCommand = new RelayCommand(
                execute: (obj) =>
                {
                    if (obj is Habit habit)
                    {
                        if (ActiveHabits.Contains(habit))
                        {
                            ActiveHabits.Remove(habit);
                        }
                        if(CompletedHabits.Contains(habit))
                        {
                            CompletedHabits.Remove(habit);
                        }
                    }
                },
                canExecute: (obj) => obj is Habit
            );
        }
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));


        public void Savehabits()
        {
            var data = new
            {
                Active = ActiveHabits,
                Completed = CompletedHabits
            };
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText("habits.json", json);
        }

        public void LoadHabits()
        {
            if (File.Exists("habits.json"))
            {
                string json = File.ReadAllText("habits.json");
                var data = JsonSerializer.Deserialize<HabitData>(json);

                ActiveHabits.Clear();
                CompletedHabits.Clear();

                foreach (var habit in data.Active)
                    ActiveHabits.Add(habit);

                foreach (var habit in data.Completed)
                    CompletedHabits.Add(habit);
            }
        }

    }
}
