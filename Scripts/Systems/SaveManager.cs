namespace app.Systems;

using System.Linq;
using System.Text.Json;
using Godot;
using app.Entities;
using app.Models;

public partial class SaveManager : Node
{
    public static SaveManager Instance { get; private set; }

    private const string SavePath = "user://savegame.json";

    public override void _Ready()
    {
        Instance = this;
    }

    public bool SaveGame()
    {
        var player = GetTree().GetFirstNodeInGroup("player") as Player;
        if (player == null)
        {
            GD.PushError("SaveGame failed: No node in group 'player' found.");
            return false;
        }

        var data = new SaveData
        {
            PlayerName = string.IsNullOrWhiteSpace(player.DisplayName) ? "Carolinian" : player.DisplayName,
            PlayerX = player.GlobalPosition.X,
            PlayerY = player.GlobalPosition.Y,
            Xp = ProgressionManager.Instance?.Xp ?? 0,
            CollectedItems = ProgressionManager.Instance?.CollectedItems.ToList() ?? new(),
            DiscoveredLocations = ProgressionManager.Instance?.DiscoveredLocations.ToList() ?? new(),
            AnsweredTriviaIds = ProgressionManager.Instance?.AnsweredTriviaIds.ToList() ?? new(),
            ActiveTaskIds = TaskManager.Instance?.ActiveTaskIds.ToList() ?? new(),
            CompletedTaskIds = TaskManager.Instance?.CompletedTaskIds.ToList() ?? new(),
            CurrentScenePath = GetTree().CurrentScene?.SceneFilePath ?? "res://Scenes/World/CampusMap.tscn"
        };

        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(data, options);

        using var file = Godot.FileAccess.Open(SavePath, Godot.FileAccess.ModeFlags.Write);
        if (file == null)
        {
            GD.PushError($"Failed to open save file for writing: {Godot.FileAccess.GetOpenError()}");
            return false;
        }

        file.StoreString(json);
        ProgressionManager.Instance?.Notify("Game saved successfully!");
        return true;
    }

    public bool LoadGame()
    {
        if (!Godot.FileAccess.FileExists(SavePath))
        {
            ProgressionManager.Instance?.Notify("No save file found yet.");
            return false;
        }

        string json = Godot.FileAccess.GetFileAsString(SavePath);
        var data = JsonSerializer.Deserialize<SaveData>(json);
        if (data == null) return false;

        // Inside LoadGame(), replace the player positioning block with:
string currentPath = GetTree().CurrentScene?.SceneFilePath ?? string.Empty;
Vector2 savedPos = new Vector2(data.PlayerX, data.PlayerY);

if (!string.IsNullOrWhiteSpace(data.CurrentScenePath) && data.CurrentScenePath != currentPath)
{
    SceneManager.Instance?.LoadSavedZone(data.CurrentScenePath, savedPos, data.PlayerName);
}
else if (GetTree().GetFirstNodeInGroup("player") is Player player)
{
    player.SetDisplayName(data.PlayerName);
    player.GlobalPosition = savedPos;
}

        ProgressionManager.Instance?.LoadState(
            data.Xp,
            data.CollectedItems,
            data.DiscoveredLocations,
            data.AnsweredTriviaIds
        );

        TaskManager.Instance?.LoadState(
            data.ActiveTaskIds,
            data.CompletedTaskIds
        );

        ProgressionManager.Instance?.Notify("Save loaded!");
        return true;
    }
}