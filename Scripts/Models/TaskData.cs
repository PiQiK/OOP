namespace app.Models;

public class TaskData
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ObjectiveType { get; set; } = string.Empty; // "talk", "visit", "collect", "trivia"
    public string TargetId { get; set; } = string.Empty;
    public int XpReward { get; set; } = 50;
    public bool AutoStart { get; set; } = false;
}