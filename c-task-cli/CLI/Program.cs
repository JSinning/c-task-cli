using c_task_cli.aplication;
using System.CommandLine;
using System.Text.Json;

class Program
{
    static int Main(string[] args)
    {
        var rootCommand = new RootCommand("Mi CLI en C#");
        
        // Lista de comnados a usarse para 
        var addCommand = new Command("add", "Añadir una Task");
        var elemetCommand = new Command("element", "Se usa para leer un solo task");
        var listCommand = new Command("list", "Este lista las Task");
        var changedCommand = new Command("changed", "Es un metod para hacer cambios en task");
        var doneCommand = new Command("done", "Es un metod para hacer Done en task");
        var versionCommand = new Command("version", "Imprime la version del CLI");


        //Opciones que se pasan a los elemantos
        Option<string> flagAdd = new("--data", "-d")
        {
            Description = "Se añada un data para la flag en JSON"
        };

        Option<string> flag2Add= new("--id", "-i")
        {
            Description = "Se añade in id para listar la informacion"
        };

        Option<string> flag3Add = new("--id", "-i")
        {
            Description = "Se añade in id para listar la informacion"
        };
        Option<string> flag4Add = new("--data", "-d")
        {
            Description = "Se añade in id para listar la informacion"
        };
        Option<string> flag5Add = new("--id", "-i")
        {
            Description = "Se añade in id para listar la informacion"
        };
        doneCommand.Options.Add(flag5Add);
        changedCommand.Options.Add(flag4Add);
        changedCommand.Options.Add(flag3Add);
        elemetCommand.Options.Add(flag2Add);
        addCommand.Options.Add(flagAdd);

        // Acciones relizada con los comandos
        versionCommand.SetAction(_ =>
        {
            var version = new VersionUseCase();
            Console.WriteLine(version.ExecuteVersion());
        });

        addCommand.SetAction(parseResult =>
        {
            var add = new AddUseCase();

            string name = parseResult.GetValue(flagAdd) ?? "";
            if (name == "") return;

            var jsonTask = JsonSerializer.Deserialize<c_task_cli.domain.Task>(name) ?? null;
            if (jsonTask == null) return;


            jsonTask.createAt = DateTime.Now.ToString();


            var tasks = new c_task_cli.domain.Tasks().tasks;
            tasks.Add(jsonTask);

            Console.WriteLine(add.addTask(tasks));

        });

        listCommand.SetAction(_ =>
        {
            var list = new ListUseCase().ListTask();

            Console.WriteLine("id, Titulo, Descripcion, Estado, Fecha_creacion, Fecha_Actulizacion");

            foreach (var item in list)
            {
                Console.WriteLine($"{item.id}, {item.titulo}, {item.descripcion}, {item.estado}, {item.createAt}, {item.updateAt}");
            }
        });

        elemetCommand.SetAction(parseResult =>
        {
            var element = new ElementUseCase();

            Console.WriteLine("id, Titulo, Descripcion, Estado, Fecha_creacion, Fecha_Actulizacion");

            var id = parseResult.GetValue(flag2Add) ?? "0";

            var dato = element.elementTask(int.Parse(id));

            foreach (var item in dato )
            {
                Console.WriteLine($"{item.id}, {item.titulo}, {item.descripcion}, {item.estado}, {item.createAt}, {item.updateAt}");

            }


        });

        changedCommand.SetAction(parseResult => { 

            string id = parseResult.GetValue(flag3Add)?? "-1";
            string data = parseResult.GetValue(flag4Add) ?? "";
            if (int.Parse(id) == -1) return;
            if (data == "") return;


       

            var changed = new ChangedUseCase();

           string result =  changed.changedTask(int.Parse(id), data);

            Console.WriteLine(result);
        });

        doneCommand.SetAction(parseResult =>
        {
            var done = new DoneUseCase();

            string id = parseResult.GetValue(flag5Add) ?? "-1";
            if (int.Parse(id) == -1) return;

            string result = done.doneTask(int.Parse(id));

            Console.WriteLine(result);

        }); 


        // Comando ha ejecutarse
        rootCommand.Add(addCommand);
        rootCommand.Add(elemetCommand);
        rootCommand.Add(listCommand);
        rootCommand.Add(changedCommand);
        rootCommand.Add(doneCommand);
        rootCommand.Add(versionCommand);

        // Esto esta listo par publicar tag 0.0.1gi8tr
        bool es = true;
        if (es)
        {
            Console.WriteLine("Es linea es verdad");
            Console.WriteLine("Es linea no sabia que hay una rama 2");
            
        }

        Console.WriteLine("Este es un comantrio prueba");

        return rootCommand.Parse(args).Invoke();
    }
}