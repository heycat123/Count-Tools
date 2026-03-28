namespace Count_Tools.Entities;

public class ToolGroup
{
    public Dictionary<string, ToolCollection> Groups {get; set;} = new Dictionary<string, ToolCollection>();

    public void addToolGroup(string name, ToolCollection tools) => Groups.Add(name, tools);
}