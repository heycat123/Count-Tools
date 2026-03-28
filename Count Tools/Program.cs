// See https://aka.ms/new-console-template for more information

using Count_Tools;
using Count_Tools.Entities;

/// <summary>
/// This is the entry point of the application where machines, directories, and tool collections are configured.
/// To adapt this for your environment, update the file paths and tool lists below.
/// </summary>

// --- MAZAK I400 MACHINE SETUP ---
Machine MazakI400 = new Machine("MAZAK 3892 <6343> & 3975 <7651>");
MazakI400.AddDirectory([
    new MachineDirectory(@"C:\Users\u4ac_fle\OneDrive - HOERBIGER\Documents\Rider Proejects\Count Tools\Count Tools\Test Data\Master TestData\456-BARFEEDSLUG_PROVEN"),
    new MachineDirectory(@"C:\Users\u4ac_fle\OneDrive - HOERBIGER\Documents\Rider Proejects\Count Tools\Count Tools\Test Data\Master TestData\458-BARFEEDSLUG"),
    new MachineDirectory(@"C:\Users\u4ac_fle\OneDrive - HOERBIGER\Documents\Rider Proejects\Count Tools\Count Tools\Test Data\Master TestData\458-PROVEN_SLUG2020"),
    new MachineDirectory(@"C:\Users\u4ac_fle\OneDrive - HOERBIGER\Documents\Rider Proejects\Count Tools\Count Tools\Test Data\Master TestData\SlugTest")
]);

// --- WC 445 MACHINE SETUP ---
Machine WC445 = new Machine("WC 445");
WC445.AddDirectory([
    new MachineDirectory(@"C:\Users\u4ac_fle\OneDrive - HOERBIGER\Documents\Rider Proejects\Count Tools\Count Tools\Test Data\Palletech")
]);

// Define tools to track for WC 445
ToolCollection silmaxTools = new ToolCollection([ 
    new Tool("2.90mm X 29.00mm 3FL 10 Deg Carbide Taper Endmill", "T36", "Silmax"),
    new Tool("2.90mm X 29.00mm 3FL 10 Deg Carbide Taper Endmill", "T37", "Silmax"),
    new Tool("3.90mm X 23.00mm 3FL 10 Deg Carbide Taper Endmill", "T38", "Silmax"),
    new Tool("4.40mm X 21.00mm 3FL 10 Deg Carbide Taper Endmill", "T40", "Silmax"),
    new Tool("4.90mm X 29.00mm 3FL 10 Deg Carbide Taper Endmill", "T42", "Silmax"),
    new Tool("2.90mm X 29.00mm 3FL 10 Deg Carbide Taper Endmill", "T125", "Silmax"),
    new Tool("3.40mm X 26.00mm 3FL 10 Deg Carbide Taper Endmill", "T126", "Silmax"),
    new Tool("3.90mm X 23.00mm 3FL 10 Deg Carbide Taper Endmill", "T127", "Silmax"),
    new Tool("4.40mm X 21.00mm 3FL 10 Deg Carbide Taper Endmill", "T128", "Silmax"),
    new Tool("4.90mm X 29.00mm 3FL 10 Deg Carbide Taper Endmill", "T135", "Silmax"),
]);
WC445.Append(silmaxTools);

ToolCollection niagaraTools = new ToolCollection([ 
    new Tool("5.90mm X 39.00mm 2FL 10 Deg Carbide Taper Endmill", "T44", "Niagara"),
    new Tool("7.00mm X 51.00mm 2FL 10 Deg Carbide Taper Endmill", "T46", "Niagara"),
    new Tool("8.00mm X 42.00mm 2FL 10 Deg Carbide Taper Endmill", "T48", "Niagara"),
    new Tool("3.40mm X 26.00mm 2FL 10 Deg Carbide Taper Endmill", "T82", "Niagara"),
    new Tool("3.90mm X 16.00mm 2FL 10 Deg Carbide Taper Endmill", "T84", "Niagara"),
    new Tool("4.90mm X 30.00mm 2FL 10 Deg Carbide Taper Endmill", "T85", "Niagara"),
    new Tool("4.40mm X 30.00mm 2FL 10 Deg Carbide Taper Endmill", "T86", "Niagara"),
    new Tool("3.90mm X 16.00mm 2FL 10 Deg Carbide Taper Endmill", "T121", "Niagara"),
    new Tool("4.90mm X 30.00mm 2FL 10 Deg Carbide Taper Endmill", "T122", "Niagara"),
    new Tool("4.40mm X 30.00mm 2FL 10 Deg Carbide Taper Endmill", "T123", "Niagara"),
    new Tool("2.40mm X 24.00mm 2FL 10 Deg Carbide Taper Endmill", "T124", "Niagara"),
    new Tool("5.90mm X 39.00mm 2FL 10 Deg Carbide Taper Endmill", "T132", "Niagara"),
    new Tool("6.90mm X 51.00mm 2FL 10 Deg Carbide Taper Endmill", "T133", "Niagara"),
    new Tool("7.90mm X 42.00mm 2FL 10 Deg Carbide Taper Endmill", "T134", "Niagara"),
]);
WC445.Append(niagaraTools);

// --- EXECUTION ---
var app = new AppController();

// Run analysis for the selected machine
//app.Run(MazakI400);
app.Run(WC445);
