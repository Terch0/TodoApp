using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using TodoApp.Models;

namespace TodoApp.Repositories
{

    public class TaskRepository : ITaskRepository
    {
        private readonly string _filePath;
        private List<TaskItem> _tasks = new();

        public TaskRepository(string filePath = "tasks.json")
        {
            _filePath = filePath;
            Load();
        }

        public IReadOnlyList<TaskItem> GetAll() => _tasks.AsReadOnly();

        public void Add(TaskItem task)
        {
            _tasks.Add(task);
            Save();
        }

        public void Update(TaskItem task)
        {
            var idx = _tasks.FindIndex(t => t.Id == task.Id);
            if (idx >= 0)
            {
                _tasks[idx] = task;
                Save();
            }
        }

        public void Remove(Guid id)
        {
            _tasks.RemoveAll(t => t.Id == id);
            Save();
        }

        public void Load()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    var json = File.ReadAllText(_filePath);
                    _tasks = JsonConvert.DeserializeObject<List<TaskItem>>(json) ?? new List<TaskItem>();
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to load tasks.json: {ex.Message}");
                _tasks = new List<TaskItem>();
            }
        }

        public void Save()
        {
            var json = JsonConvert.SerializeObject(_tasks, Formatting.Indented);
            File.WriteAllText(_filePath, json);
        }
    }
}
