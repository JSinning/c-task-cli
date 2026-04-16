using c_task_cli.domain;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace c_task_cli.aplication
{
    public class AddUseCase
    {

        private readonly string _filePath = "config.json";


        public string addTask(List<c_task_cli.domain.Task> tasks)
        {
            List<c_task_cli.domain.Task> existingTasks = new();

            if (File.Exists(_filePath))
            {
                var json = File.ReadAllText(_filePath);
                existingTasks = JsonSerializer.Deserialize<List<c_task_cli.domain.Task>>(json)
                                ?? new List<c_task_cli.domain.Task>();
            }
            else
            {
               var json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(_filePath, json);
                return $"Se agregado el nombre";
            }

            int lastId = existingTasks.Count > 0 ? existingTasks.Max(t => t.id) : 0;
            foreach (var task in tasks)
            {
                lastId++;
                task.id = lastId;
            }

            existingTasks.AddRange(tasks);

            var updatedJson = JsonSerializer.Serialize(existingTasks, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_filePath, updatedJson);


            //var json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions
            //{
            //    WriteIndented = true
            //});
            //if (!File.Exists(_filePath))
            //{

            //    File.WriteAllText(_filePath, json);
            //    return $"Se agregado el nombre";
            //}           

            //File.WriteAllText(_filePath, json);
            return $"Se agregado el nombre";

        }

      
    }
}
