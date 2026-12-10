namespace app.Systems;

using System;
using System.Collections.Generic;
using Godot;

public partial class ProgressionManager : Node
{
    public static ProgressionManager Instance { get; private set; }

    public event Action OnProgressionUpdated;
    public event Action<string> OnNotification;

    public int Xp { get; private set; }
    public HashSet<string> CollectedItems { get; } = new();
    public HashSet<string> DiscoveredLocations { get; } = new();
    public HashSet<string> AnsweredTriviaIds { get; } = new();

    public int Level => (Xp / 150) + 1;

    public string CampusRank => Level switch
    {
        1 => "Freshman Explorer",
        2 => "Talamban Navigator",
        3 => "Bunzel Climber",
        4 => "Carolinian Scholar",
        _ => "USC-TC Legend"
    };

    public override void _Ready()
    {
        Instance = this;
    }

    public void AddXp(int amount, string reason = "")
    {
        if (amount <= 0) return;

        int previousLevel = Level;
        Xp += amount;

        if (!string.IsNullOrWhiteSpace(reason))
        {
            Notify($"+{amount} XP: {reason}");
        }

        if (Level > previousLevel)
        {
            Notify($"Level Up! You are now Level {Level} ({CampusRank})!");
        }

        OnProgressionUpdated?.Invoke();
    }

    public bool HasItem(string itemId) => CollectedItems.Contains(itemId);

    public void CollectItem(string itemId, string itemName, int xpBonus)
    {
        if (CollectedItems.Add(itemId))
        {
            Notify($"Collected: {itemName}");
            AddXp(xpBonus);
            OnProgressionUpdated?.Invoke();
        }
    }

    public void DiscoverLocation(string locationId, string locationName, int xpBonus)
    {
        if (DiscoveredLocations.Add(locationId))
        {
            Notify($"Discovered: {locationName}!");
            AddXp(xpBonus);
            OnProgressionUpdated?.Invoke();
        }
    }

    public bool MarkTriviaAnswered(string triviaId)
    {
        bool isFirstTime = AnsweredTriviaIds.Add(triviaId);
        if (isFirstTime)
        {
            OnProgressionUpdated?.Invoke();
        }
        return isFirstTime;
    }

    public void LoadState(int xp, IEnumerable<string> items, IEnumerable<string> locations, IEnumerable<string> triviaIds)
    {
        Xp = xp;
        CollectedItems.Clear();
        DiscoveredLocations.Clear();
        AnsweredTriviaIds.Clear();

        foreach (var i in items) CollectedItems.Add(i);
        foreach (var l in locations) DiscoveredLocations.Add(l);
        foreach (var t in triviaIds) AnsweredTriviaIds.Add(t);

        OnProgressionUpdated?.Invoke();
    }

    public void Notify(string message)
    {
        GD.Print($"[CampusLog] {message}");
        OnNotification?.Invoke(message);
    }
}