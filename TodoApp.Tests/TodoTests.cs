using System;
using System.IO;
using System.Linq;
using TodoApp.Models;
using TodoApp.Repositories;
using TodoApp.Services;
using TodoApp.ViewModels;
using Xunit;

namespace TodoApp.Tests
{
    public class TodoTests : IDisposable
    {
        // У каждого теста своя временная папка, настоящий tasks.json не затрагивается
        private readonly string _dir;
        private readonly string _file;

        public TodoTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(_dir);
            _file = Path.Combine(_dir, "tasks.json");
        }

        public void Dispose() => Directory.Delete(_dir, true);

        private MainViewModel CreateViewModel() => new(new TaskRepository(_file));

        private static void Add(MainViewModel vm, string title, int days = 0)
        {
            vm.InputTitle = title;
            vm.InputDueDate = DateTime.Today.AddDays(days);
            vm.AddTaskCommand.Execute(null);
        }

        [Fact]
        public void AddTask_ValidTitle_AddsTaskAndClearsForm()
        {
            var vm = CreateViewModel();

            Add(vm, "  Сдать отчёт  ");

            Assert.Equal("Сдать отчёт", Assert.Single(vm.Tasks).Title);
            Assert.Equal(string.Empty, vm.InputTitle);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void AddTask_EmptyTitle_ShowsError(string title)
        {
            var vm = CreateViewModel();

            Add(vm, title);

            Assert.Empty(vm.Tasks);
            Assert.NotEmpty(vm.ErrorMessage);
        }

        [Fact]
        public void UpdateTask_ChangesTitle()
        {
            var vm = CreateViewModel();
            Add(vm, "Старое");

            vm.SelectedTask = vm.Tasks[0];
            vm.InputTitle = "Новое";
            vm.UpdateTaskCommand.Execute(null);

            Assert.Equal("Новое", new TaskRepository(_file).GetAll()[0].Title);
        }

        [Fact]
        public void DeleteTask_RemovesTask()
        {
            var vm = CreateViewModel();
            Add(vm, "Удалить меня");

            vm.SelectedTask = vm.Tasks[0];
            vm.DeleteTaskCommand.Execute(null);

            Assert.Empty(vm.Tasks);
            Assert.Empty(new TaskRepository(_file).GetAll());
        }

        [Fact]
        public void SetFilter_ShowsOnlyMatchingTasks()
        {
            var vm = CreateViewModel();
            Add(vm, "Первая", 1);
            Add(vm, "Вторая", 2);
            vm.Tasks[0].IsCompleted = true;

            vm.SetFilterCommand.Execute("Completed");
            Assert.Equal("Первая", Assert.Single(vm.Tasks).Title);

            vm.SetFilterCommand.Execute("Incomplete");
            Assert.Equal("Вторая", Assert.Single(vm.Tasks).Title);

            vm.SetFilterCommand.Execute("All");
            Assert.Equal(2, vm.Tasks.Count);
        }

        [Fact]
        public void Tasks_AreSortedByDueDate()
        {
            var vm = CreateViewModel();
            Add(vm, "Поздняя", 10);
            Add(vm, "Ранняя", 1);

            Assert.Equal(new[] { "Ранняя", "Поздняя" }, vm.Tasks.Select(t => t.Title));
        }

        [Fact]
        public void Tasks_ArePreservedAfterRestart()
        {
            var vm = CreateViewModel();
            Add(vm, "Сохранить");
            vm.Tasks[0].IsCompleted = true;

            var restarted = CreateViewModel();

            var task = Assert.Single(restarted.Tasks);
            Assert.Equal("Сохранить", task.Title);
            Assert.True(task.IsCompleted);
        }

        [Fact]
        public void ExportCsv_EscapesCommasAndQuotes()
        {
            var path = Path.Combine(_dir, "tasks.csv");
            var task = new TaskItem { Title = "Купить хлеб, молоко", Description = "Магазин \"У дома\"" };

            CsvExportService.Export(new[] { task }, path);

            var csv = File.ReadAllText(path);
            Assert.Contains("\"Купить хлеб, молоко\"", csv);
            Assert.Contains("\"Магазин \"\"У дома\"\"\"", csv);
        }
    }
}
