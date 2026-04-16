using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace c_task_cli.aplication
{
    public class ListUseCase
    {
        private readonly string _filePath = "config.json";

        public IEnumerable<c_task_cli.domain.Task> ListTask() {

            if (!File.Exists(_filePath))
            {
                return [];
            }

            var json = File.ReadAllText(_filePath);
            var tasks = JsonSerializer.Deserialize<List<c_task_cli.domain.Task>> (json)
                             ?? new c_task_cli.domain.Tasks().tasks;



            return tasks.Select(t => t);
        }

    }

}
