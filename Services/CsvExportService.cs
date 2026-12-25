using System.Collections.Generic;
using System.IO;
using System.Text;
using TodoApp.Models;

namespace TodoApp.Services
{
    public static class CsvExportService
    {
        public static void Export(IEnumerable<TaskItem> tasks, string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Id,Title,Description,DueDate,IsCompleted");

            foreach (var t in tasks)
            {
                sb.AppendLine(string.Join(",",
                    t.Id.ToString(),
                    Escape(t.Title),
                    Escape(t.Description),
                    t.DueDate.ToString("yyyy-MM-dd"),
                    t.IsCompleted.ToString()));
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        private static string Escape(string field)
        {
            field ??= string.Empty;
            if (field.Contains(',') || field.Contains('"') || field.Contains('\n'))
            {
                field = field.Replace("\"", "\"\"");
                return $"\"{field}\"";
            }
            return field;
        }
    }
}
