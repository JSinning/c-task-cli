using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace c_task_cli.aplication
{
    public class ChangedUseCase
    {
        private readonly string _filePath = "config.json";

        public string changedTask(int id,  string data) 
        {
            if (!File.Exists(_filePath)) return $"No hay Exite la tarea con el id {id}";

            var jsonText = File.ReadAllText(_filePath);

            var tasks = JsonSerializer.Deserialize<List<c_task_cli.domain.Task>>(jsonText)
                        ?? new c_task_cli.domain.Tasks().tasks;
            
            var task = tasks.FirstOrDefault(t => t.id == id);
            if (task == null) return $"No exite el json {id}";

            var updates = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(data);
            if (updates == null) return "JSON inválido";
            foreach (var item in updates)
            {
                switch (item.Key.ToLower())
                {
                    case "titulo":
                        task.titulo = item.Value.GetString() ?? task.titulo;
                        break;

                    case "descripcion":
                        task.descripcion = item.Value.GetString() ?? task.descripcion;
                        break;
                }

                task.updateAt = DateTime.Now.ToString();
                
            }

            var updatedJson = JsonSerializer.Serialize(tasks, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_filePath, updatedJson);


            return $"se actulizaron los datos {data}";
        }
    }
}
