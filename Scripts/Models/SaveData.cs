namespace app.Models;

using System.Collections.Generic;

public class SaveData
{
    public string PlayerName { get; set; } = "Carolinian";
    public float PlayerX { get; set; }
    public float PlayerY { get; set; }
    public int Xp { get; set; }
    public List<string> CollectedItems { get; set; } = new();
    public List<string> DiscoveredLocations { get; set; } = new();
    public List<string> AnsweredTriviaIds { get; set; } = new();
    public List<string> ActiveTaskIds { get; set; } = new();
    public List<string> CompletedTaskIds { get; set; } = new();
    public string CurrentScenePath { get; set; } = "res://Scenes/World/CampusMap.tscn";
}