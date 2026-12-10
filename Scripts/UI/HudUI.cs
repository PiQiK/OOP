namespace app.UI;

using System.Text;
using Godot;
using app.Entities;
using app.Systems;

public partial class HudUI : CanvasLayer
{
    private Label _statsLabel;
    private Label _tasksLabel;
    private Label _promptLabel;
    private Label _notificationLabel;
    private Button _saveButton;
    private Button _loadButton;
    private SceneTreeTimer _notificationTimer;

    public override void _Ready()
    {
        _statsLabel = GetNode<Label>("TopLeftPanel/MarginContainer/VBoxContainer/StatsLabel");
        _tasksLabel = GetNode<Label>("TopLeftPanel/MarginContainer/VBoxContainer/TasksLabel");
        _promptLabel = GetNode<Label>("PromptLabel");
        _notificationLabel = GetNode<Label>("NotificationLabel");
        _saveButton = GetNode<Button>("TopRightButtons/SaveButton");
        _loadButton = GetNode<Button>("TopRightButtons/LoadButton");

        _promptLabel.Text = string.Empty;
        _notificationLabel.Text = string.Empty;

        _saveButton.Pressed += () => SaveManager.Instance?.SaveGame();
        _loadButton.Pressed += () => SaveManager.Instance?.LoadGame();

        if (ProgressionManager.Instance != null)
        {
            ProgressionManager.Instance.OnProgressionUpdated += RefreshStats;
            ProgressionManager.Instance.OnNotification += ShowNotification;
        }

        if (TaskManager.Instance != null)
        {
            TaskManager.Instance.OnTasksUpdated += RefreshTasks;
        }

        CallDeferred(nameof(BindPlayerPrompt));
        RefreshStats();
        RefreshTasks();
    }

    public override void _ExitTree()
    {
        if (ProgressionManager.Instance != null)
        {
            ProgressionManager.Instance.OnProgressionUpdated -= RefreshStats;
            ProgressionManager.Instance.OnNotification -= ShowNotification;
        }

        if (TaskManager.Instance != null)
        {
            TaskManager.Instance.OnTasksUpdated -= RefreshTasks;
        }
    }

    private void BindPlayerPrompt()
    {
        if (GetTree().GetFirstNodeInGroup("player") is Player player)
        {
            player.OnInteractPromptChanged += prompt => _promptLabel.Text = prompt;
        }
    }

    private void RefreshStats()
    {
        var p = ProgressionManager.Instance;
        if (p == null) return;

        int completedTasks = TaskManager.Instance?.CompletedTaskIds.Count ?? 0;
        int totalTasks = TaskManager.Instance?.TotalTaskCount ?? 0;

        _statsLabel.Text =
            $"Lvl {p.Level} {p.CampusRank} | XP: {p.Xp}\n" +
            $"Tasks: {completedTasks}/{totalTasks} | Landmarks: {p.DiscoveredLocations.Count} | Items: {p.CollectedItems.Count}";
    }

    private void RefreshTasks()
    {
        RefreshStats();

        var tm = TaskManager.Instance;
        if (tm == null) return;

        var sb = new StringBuilder("Active Tasks:\n");
        bool hasAny = false;

        foreach (var task in tm.GetActiveTasks())
        {
            hasAny = true;
            sb.AppendLine($"• {task.Title}: {task.Description}");
        }

        if (!hasAny)
        {
            sb.AppendLine("• All current tasks completed! Explore USC-TC.");
        }

        _tasksLabel.Text = sb.ToString().TrimEnd();
    }

    private async void ShowNotification(string message)
    {
        _notificationLabel.Text = message;
        var timer = GetTree().CreateTimer(3.0);
        _notificationTimer = timer;
        await ToSignal(timer, SceneTreeTimer.SignalName.Timeout);

        if (_notificationTimer == timer)
        {
            _notificationLabel.Text = string.Empty;
        }
    }
}