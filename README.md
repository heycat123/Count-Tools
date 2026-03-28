# Count Tools

Count Tools is a specialized .NET 9 console application designed to analyze CNC (Mazak) programs. It automates the extraction of tool usage data from Mazak `.EIA` files, enabling manufacturing engineers and shop floor managers to gain insights into tool utilization across different programs and machines.

## Features

- **Program Parsing**: Automatically scans directories for `.EIA` files and parses tool headers.
- **Support for Multiple Formats**: Handles both general `TOOL LIST` headers and detailed `UPPER TURRET` / `LOWER TURRET` tool lists.
- **Tool Inventory Management**: Define tool collections with manufacturers (e.g., Silmax, Niagara) to track specific tool usage.
- **Advanced Reporting**:
    - **Console Reporting**: Quick summaries of average tool usage, top used tools, and unique tools.
    - **Excel Export**: Detailed reports exported to `.xlsx` format (using ClosedXML), including:
        - Full tool reports.
        - T-number specific tool reports.
        - Program lists filtered by specific tool groups/manufacturers.
- **Data Deduplication**: Intelligent handling of duplicate program names and redundant tool entries.

## Project Structure

- **Entities**: Core data models like `Machine`, `CncProgram`, `Tool`, and `ToolCollection`.
- **Services**: Business logic for file searching (`FileSearchService`), program parsing (`ParseProgramService`), and report generation (`ReportingService`).
- **Exporters**: Implementation of different report output formats (Console and Excel).
- **Utils**: Helper utilities for file name cleaning and other common tasks.

## Getting Started

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- IDE (JetBrains Rider, Visual Studio, or VS Code)

### Configuration

The application is configured in `Program.cs`. You can define your machines, directories to scan, and tool collections:

```csharp
Machine myMachine = new Machine("My Mazak Machine");
myMachine.AddDirectory(new MachineDirectory(@"C:\Path\To\Your\CNC\Programs"));

ToolCollection customTools = new ToolCollection([
    new Tool("Endmill 10mm", "T10", "ManufacturerName"),
]);
myMachine.Append(customTools);

var app = new AppController();
app.Run(myMachine);
```

### Running the Application

1. Clone the repository.
2. Open the solution in your preferred IDE.
3. Restore NuGet packages (ClosedXML).
4. Build and run the project.

## Usage

When executed, the program will:
1. Scan the configured directories for `.EIA` files.
2. Parse each file to identify used tools.
3. Calculate statistics such as average tools per program.
4. Generate an Excel report in the specified output directory.

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## License

This project is licensed under the MIT License.
