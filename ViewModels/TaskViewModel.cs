using System;
using CommunityToolkit.Mvvm.ComponentModel;
using TodoApp.Models;

namespace TodoApp.ViewModels
{

    public partial class TaskViewModel : ObservableObject
    {
        public TaskItem Model { get; }
        private readonly Action<TaskItem>? _onChanged;

        public Guid Id => Model.Id;

        [ObservableProperty]
        private string title;

        [ObservableProperty]
        private string description;

        [ObservableProperty]
        private DateTime dueDate;

        [ObservableProperty]
        private bool isCompleted;

        public TaskViewModel(TaskItem model, Action<TaskItem>? onChanged = null)
        {
            Model = model;
            _onChanged = onChanged;
            title = model.Title;
            description = model.Description;
            dueDate = model.DueDate;
            isCompleted = model.IsCompleted;
        }

        partial void OnTitleChanged(string value)
        {
            Model.Title = value;
            _onChanged?.Invoke(Model);
        }

        partial void OnDescriptionChanged(string value)
        {
            Model.Description = value;
            _onChanged?.Invoke(Model);
        }

        partial void OnDueDateChanged(DateTime value)
        {
            Model.DueDate = value;
            _onChanged?.Invoke(Model);
            OnPropertyChanged(nameof(IsOverdue));
            OnPropertyChanged(nameof(IsDueSoon));
        }

        partial void OnIsCompletedChanged(bool value)
        {
            Model.IsCompleted = value;
            _onChanged?.Invoke(Model);
            OnPropertyChanged(nameof(IsOverdue));
            OnPropertyChanged(nameof(IsDueSoon));
        }

        public bool IsOverdue => !IsCompleted && DueDate.Date < DateTime.Today;

        public bool IsDueSoon => !IsCompleted && DueDate.Date >= DateTime.Today && DueDate.Date <= DateTime.Today.AddDays(2);
    }
}
