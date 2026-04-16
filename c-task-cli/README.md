# c-task-cli

Una CLI de gestión de tareas desarrollada en C# utilizando **System.CommandLine**.

## Requisitos

- [.NET 10.0](https://dotnet.microsoft.com/download) o superior
- Windows, Linux o macOS

## Instalación

1. Clona el repositorio:
   ```bash
   git clone <url-del-repositorio>
   cd c-task-cli
   ```

2. Restaura las dependencias:
   ```bash
   dotnet restore
   ```

3. Compila el proyecto:
   ```bash
   dotnet build
   ```

## Uso

### Añadir una tarea

```bash
dotnet run -- add -d "{\"titulo\":\"Mi primera tarea\",\"descripcion\":\"Descripción de la tarea\"}"
```

**Salida:**
```
Se agregado el nombre
```

### Listar todas las tareas

```bash
dotnet run -- list
```

**Salida:**
```
id, Titulo, Descripcion, Estado, Fecha_creacion, Fecha_Actulizacion
1, Mi primera tarea, Descripción de la tarea, False, 16/04/2026 10:30:00, 
```

### Ver una tarea específica

```bash
dotnet run -- element -i 1
```

**Salida:**
```
id, Titulo, Descripcion, Estado, Fecha_creacion, Fecha_Actulizacion
1, Mi primera tarea, Descripción de la tarea, False, 16/04/2026 10:30:00, 
```

### Actualizar una tarea

```bash
dotnet run -- changed -i 1 -d "{\"titulo\":\"Tarea actualizada\",\"descripcion\":\"Nueva descripción\"}"
```

**Salida:**
```
se actulizaron los datos {"titulo":"Tarea actualizada","descripcion":"Nueva descripción"}
```

### Marcar tarea como completada

```bash
dotnet run -- done -i 1
```

**Salida:**
```
se actulizaron los datos 1
```

### Ver versión del CLI

```bash
dotnet run -- version
```

**Salida:**
```
Version 1.0.0
```

## Comandos disponibles

| Comando | Descripción | Opciones |
|---------|-------------|----------|
| `add` | Añadir una nueva tarea | `-d`, `--data` (JSON con titulo y descripcion) |
| `list` | Listar todas las tareas | - |
| `element` | Ver una tarea específica | `-i`, `--id` (ID de la tarea) |
| `changed` | Actualizar una tarea | `-i`, `--id` y `-d`, `--data` |
| `done` | Marcar tarea como completada | `-i`, `--id` |
| `version` | Mostrar la versión del CLI | - |

## Estructura del Proyecto

```
c-task-cli/
├── CLI/
│   └── Program.cs          # Punto de entrada y comandos CLI
├── domain/
│   └── Task.cs            # Modelos de dominio
├── aplication/
│   ├── AddUseCase.cs      # Caso de uso: añadir tarea
│   ├── ListUseCase.cs     # Caso de uso: listar tareas
│   ├── ElementUseCase.cs # Caso de uso: ver tarea por ID
│   ├── ChangedUseCase.cs  # Caso de uso: actualizar tarea
│   ├── DoneUseCase.cs     # Caso de uso: marcar completada
│   └── VersionUseCase.cs # Caso de uso: versión
├── c-task-cli.csproj     # Archivo de proyecto
└── README.md             # Este archivo
```

## Persistencia

Las tareas se almacenan en un archivo `config.json` en el directorio de ejecución.

## Licencia

MIT