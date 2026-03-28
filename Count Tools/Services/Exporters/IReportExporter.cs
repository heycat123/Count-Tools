using Count_Tools.Entities;

namespace Count_Tools.Services.Exporters;

public interface IReportExporter
{
    void TopTools(Machine machine);
    void UniqueTools(Machine machine);
    
    void AllTools(Machine machine);
}