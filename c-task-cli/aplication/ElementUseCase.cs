using c_task_cli.domain;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace c_task_cli.aplication
{
    public class ElementUseCase
    {
        private readonly string _filePath = "config.json";

        public IEnumerable<c_task_cli.domain.Task> elementTask(int id)
        {
            if (!File.Exists(_filePath)){
                return new List<c_task_cli.domain.Task>();
            }

            var json = File.ReadAllText(_filePath);

            var tasks =  JsonSerializer.Deserialize<List<c_task_cli.domain.Task>>(json)
                            ?? new c_task_cli.domain.Tasks().tasks;

            var result = tasks.Where(t => t.id == id).ToList();

            if (result.Count == 0)
            {
                return new List<c_task_cli.domain.Task>();
            }

            return result.Select(t => t);

        }
    }
}
