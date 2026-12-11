namespace app.Models;

using System.Collections.Generic;

public class NpcData
{
    private string Id { get; set; } = string.Empty;
    private string Name { get; set; } = string.Empty;
    private List<string> Dialogues { get; set; } = new();
    private string GrantsTaskId { get; set; } = string.Empty;
}