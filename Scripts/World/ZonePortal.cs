namespace app.World;

using Godot;
using app.Entities;
using app.Systems;

public partial class ZonePortal : Area2D
{
    [Export(PropertyHint.File, "*.tscn")]
    public string TargetScenePath { get; set; } = string.Empty;

    [Export]
    public string TargetSpawnName { get; set; } = "SpawnFromSouth";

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
        if (body is Player && SceneManager.Instance != null && !SceneManager.Instance.IsTransitioning)
        {
            SceneManager.Instance.TransitionToZone(TargetScenePath, TargetSpawnName);
        }
    }
}