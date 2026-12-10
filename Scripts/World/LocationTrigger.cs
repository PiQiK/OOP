namespace app.World;

using Godot;
using app.Entities;
using app.Systems;

public partial class LocationTrigger : Area2D
{
    [Export] public string LocationId { get; set; } = "bunzel_building";
    [Export] public string LocationName { get; set; } = "Lawrence Bunzel Building";
    [Export] public int DiscoveryXp { get; set; } = 40;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    public override void _ExitTree()
    {
        BodyEntered -= OnBodyEntered;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Player)
        {
            ProgressionManager.Instance?.DiscoverLocation(LocationId, LocationName, DiscoveryXp);
            TaskManager.Instance?.ReportProgress("visit", LocationId);
        }
    }
}