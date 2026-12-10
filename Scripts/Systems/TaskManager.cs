namespace app.Systems;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Godot;
using app.Models;

public partial class TaskManager : Node
{
    public static TaskManager Instance { get; private set; }

    public event Action OnTasksUpdated;

    private readonly Dictionary<string, TaskData> _allTasks = new();
    public HashSet<string> ActiveTaskIds { get; } = new();
    public HashSet<string> CompletedTaskIds { get; } = new();

    public override void _Ready()
    {
        Instance = this;
        LoadTasks("res://Data/tasks.json");
    }

    private void LoadTasks(string filePath)
    {
        if (!Godot.FileAccess.FileExists(filePath))
        {
            GD.PushError($"Tasks data file not found at: {filePath}");
            return;
        }

        string json = Godot.FileAccess.GetFileAsString(filePath);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var taskList = JsonSerializer.Deserialize<List<TaskData>>(json, options);

        if (taskList == null) return;

        _allTasks.Clear();
        ActiveTaskIds.Clear();

        foreach (var task in taskList)
        {
            _allTasks[task.Id] = task;
            if (task.AutoStart)
            {
                ActiveTaskIds.Add(task.Id);
            }
        }

        OnTasksUpdated?.Invoke();
    }

    public IEnumerable<TaskData> GetActiveTasks()
    {
        return ActiveTaskIds
            .Where(id => _allTasks.ContainsKey(id))
            .Select(id => _allTasks[id]);
    }

    public int TotalTaskCount => _allTasks.Count;

    public void StartTask(string taskId)
    {
        if (!_allTasks.ContainsKey(taskId) || CompletedTaskIds.Contains(taskId))
        {
            return;
        }

        if (ActiveTaskIds.Add(taskId))
        {
            ProgressionManager.Instance?.Notify($"New Task: {_allTasks[taskId].Title}");
            OnTasksUpdated?.Invoke();
        }
    }

    public void ReportProgress(string objectiveType, string targetId)
    {
        var completedNow = new List<TaskData>();

        foreach (string id in ActiveTaskIds)
        {
            if (_allTasks.TryGetValue(id, out var task) &&
                task.ObjectiveType.Equals(objectiveType, StringComparison.OrdinalIgnoreCase) &&
                task.TargetId.Equals(targetId, StringComparison.OrdinalIgnoreCase))
            {
                completedNow.Add(task);
            }
        }

        foreach (var task in completedNow)
        {
            ActiveTaskIds.Remove(task.Id);
            CompletedTaskIds.Add(task.Id);
            ProgressionManager.Instance?.AddXp(task.XpReward, $"Task Completed - {task.Title}");
        }

        if (completedNow.Count > 0)
        {
            OnTasksUpdated?.Invoke();
        }
    }

    public void LoadState(IEnumerable<string> activeIds, IEnumerable<string> completedIds)
    {
        ActiveTaskIds.Clear();
        CompletedTaskIds.Clear();

        foreach (var id in activeIds)
        {
            if (_allTasks.ContainsKey(id)) ActiveTaskIds.Add(id);
        }

        foreach (var id in completedIds)
        {
            if (_allTasks.ContainsKey(id)) CompletedTaskIds.Add(id);
        }

        OnTasksUpdated?.Invoke();
    }
}