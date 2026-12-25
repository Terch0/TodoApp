using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using TodoApp.Models;
using TodoApp.Repositories;
using TodoApp.Services;

namespace TodoApp.ViewModels
{
    public enum FilterMode
    {
        All,
        Completed,
        Incomplete
    }

    public partial class MainViewModel : ObservableObject
    {
        private readonly ITaskRepository _repository;
        private readonly ObservableCollection<TaskViewModel> _allTasks = new();
        public ObservableCollection<TaskViewModel> Tasks { get; } = new();

        [ObservableProperty]
        private TaskViewModel? selectedTask;

        [ObservableProperty]
        private string inputTitle = string.Empty;

        [ObservableProperty]
        private string inputDescription = string.Empty;

        [ObservableProperty]
        private DateTime inputDueDate = DateTime.Today;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private string statusMessage = string.Empty;

        [ObservableProperty]
        private string dueSoonBanner = string.Empty;

        [ObservableProperty]
        private FilterMode currentFilter = FilterMode.All;

        public MainViewModel() : this(new TaskRepository())
        {
        }

        public MainViewModel(ITaskRepository repository)
        {
            _repository = repository;
            ReloadFromRepository();
            RefreshDueSoonBanner();
        }

        private void ReloadFromRepository()
        {
            _allTasks.Clear();
            foreach (var task in _repository.GetAll())
                _allTasks.Add(new TaskViewModel(task, m => _repository.Update(m)));

            ApplyFilterAndSort();
        }

        [RelayCommand]
        private void AddTask()
        {
            if (!ValidateInput()) return;

            var task = new TaskItem
            {
                Title = InputTitle.Trim(),
                Description = InputDescription.Trim(),
                DueDate = InputDueDate,
                IsCompleted = false
            };

            _repository.Add(task);
            _allTasks.Add(new TaskViewModel(task, m => _repository.Update(m)));
            ApplyFilterAndSort();
            ClearForm();
            StatusMessage = $"Задача \"{task.Title}\" добавлена.";
            RefreshDueSoonBanner();
        }

        [RelayCommand]
        private void UpdateTask()
        {
            if (SelectedTask == null)
            {
                ErrorMessage = "Выберите задачу в списке, чтобы её отредактировать.";
                return;
            }
            if (!ValidateInput()) return;

            SelectedTask.Title = InputTitle.Trim();
            SelectedTask.Description = InputDescription.Trim();
            SelectedTask.DueDate = InputDueDate;

            ApplyFilterAndSort();
            StatusMessage = "Задача обновлена.";
            RefreshDueSoonBanner();
        }

        [RelayCommand]
        private void DeleteTask()
        {
            if (SelectedTask == null)
            {
                ErrorMessage = "Выберите задачу в списке, чтобы её удалить.";
                return;
            }

            var id = SelectedTask.Id;
            var title = SelectedTask.Title;
            _repository.Remove(id);

            var toRemove = _allTasks.FirstOrDefault(t => t.Id == id);
            if (toRemove != null) _allTasks.Remove(toRemove);

            ApplyFilterAndSort();
            ClearForm();
            StatusMessage = $"Задача \"{title}\" удалена.";
            RefreshDueSoonBanner();
        }

        [RelayCommand]
        private void ToggleComplete()
        {
            if (SelectedTask == null)
            {
                ErrorMessage = "Выберите задачу, чтобы изменить её статус.";
                return;
            }
            SelectedTask.IsCompleted = !SelectedTask.IsCompleted;
            ApplyFilterAndSort();
            RefreshDueSoonBanner();
        }

        [RelayCommand]
        private void ClearForm()
        {
            InputTitle = string.Empty;
            InputDescription = string.Empty;
            InputDueDate = DateTime.Today;
            SelectedTask = null;
            ErrorMessage = string.Empty;
        }

        [RelayCommand]
        private void SortByDueDate()
        {
            var sorted = Tasks.OrderBy(t => t.DueDate).ToList();
            Tasks.Clear();
            foreach (var t in sorted) Tasks.Add(t);
        }

        [RelayCommand]
        private void SetFilter(string mode)
        {
            CurrentFilter = mode switch
            {
                "Completed" => FilterMode.Completed,
                "Incomplete" => FilterMode.Incomplete,
                _ => FilterMode.All
            };
            ApplyFilterAndSort();
        }

        [RelayCommand]
        private void ExportCsv()
        {
            var dialog = new SaveFileDialog
            {
                Filter = "CSV файлы (*.csv)|*.csv",
                FileName = "tasks.csv"
            };

            if (dialog.ShowDialog() == true)
            {
                CsvExportService.Export(_allTasks.Select(t => t.Model), dialog.FileName);
                StatusMessage = $"Список экспортирован в {dialog.FileName}";
            }
        }

        partial void OnSelectedTaskChanged(TaskViewModel? value)
        {
            if (value == null) return;
            InputTitle = value.Title;
            InputDescription = value.Description;
            InputDueDate = value.DueDate;
            ErrorMessage = string.Empty;
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(InputTitle))
            {
                ErrorMessage = "Название задачи не может быть пустым.";
                return false;
            }
            ErrorMessage = string.Empty;
            return true;
        }

        private void ApplyFilterAndSort()
        {
            var source = CurrentFilter switch
            {
                FilterMode.Completed => _allTasks.Where(t => t.IsCompleted),
                FilterMode.Incomplete => _allTasks.Where(t => !t.IsCompleted),
                _ => _allTasks.AsEnumerable()
            };

            var ordered = source.OrderBy(t => t.DueDate).ToList();

            Tasks.Clear();
            foreach (var t in ordered) Tasks.Add(t);
        }

        private void RefreshDueSoonBanner()
        {
            var dueSoon = _allTasks.Where(t => t.IsDueSoon).Select(t => t.Title).ToList();
            DueSoonBanner = dueSoon.Count == 0
                ? string.Empty
                : $"⚠ Скоро дедлайн: {string.Join(", ", dueSoon)}";
        }
    }
}
