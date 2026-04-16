using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace c_task_cli.aplication
{
    public class DoneUseCase
    {
        private readonly string _filePath = "config.json";

        public string doneTask(int id)
        {
            if (!File.Exists(_filePath)) return $"No hay Exite la tarea con el id {id}";

            var jsonText = File.ReadAllText(_filePath);

            var tasks = JsonSerializer.Deserialize<List<c_task_cli.domain.Task>>(jsonText)
                        ?? new c_task_cli.domain.Tasks().tasks;

            var task = tasks.FirstOrDefault(t => t.id == id);

            if (task == null) return $"No exite el json {id}";

           
            task.estado = true;
            task.updateAt = DateTime.Now.ToString();


            var updatedJson = JsonSerializer.Serialize(tasks, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_filePath, updatedJson);


            return $"se actulizaron los datos {id}";
        }
    }
}
