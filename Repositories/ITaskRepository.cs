using System;
using System.Collections.Generic;
using TodoApp.Models;

namespace TodoApp.Repositories
{
    public interface ITaskRepository
    {
        IReadOnlyList<TaskItem> GetAll();
        void Add(TaskItem task);
        void Update(TaskItem task);
        void Remove(Guid id);
        void Load();
        void Save();
    }
}
