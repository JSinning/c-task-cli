using System;
using System.Collections.Generic;
using System.Text;

namespace c_task_cli.domain;
    public class Task
    {
        public int id { get; set; } = 0;
        public string titulo { get; set; }
        public string? descripcion { get; set; } = string.Empty;
        public bool estado  { get; set;} = false;
        public string createAt {  get; set; }
        public string updateAt { get; set; } = string.Empty;
    }

public class Tasks
{
    public List<Task> tasks = new List<Task>();
}
