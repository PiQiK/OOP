namespace app.Systems;

using System.Threading.Tasks;
using Godot;
using app.Entities;

public partial class SceneManager : Node
{
    public static SceneManager Instance { get; private set; }

    public bool IsTransitioning { get; private set; }

    private CanvasLayer _fadeLayer;
    private ColorRect _fadeRect;

    public override void _Ready()
    {
        Instance = this;
        BuildFadeOverlay();
    }

    private void BuildFadeOverlay()
    {
        _fadeLayer = new CanvasLayer { Layer = 100 };
        _fadeRect = new ColorRect
        {
            Color = new Color(0, 0, 0, 0),
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        _fadeRect.SetAnchorsPreset(Control.LayoutPreset.FullRect);

        _fadeLayer.AddChild(_fadeRect);
        AddChild(_fadeLayer);
    }

    public void TransitionToZone(string targetScenePath, string targetSpawnName)
    {
        if (IsTransitioning || string.IsNullOrWhiteSpace(targetScenePath)) return;
        _ = RunTransitionAsync(targetScenePath, targetSpawnName, null, null);
    }

    public void LoadSavedZone(string targetScenePath, Vector2 savedPosition, string playerName)
    {
        if (IsTransitioning || string.IsNullOrWhiteSpace(targetScenePath)) return;
        _ = RunTransitionAsync(targetScenePath, null, savedPosition, playerName);
    }

    private async Task RunTransitionAsync(
        string targetScenePath,
        string targetSpawnName,
        Vector2? exactPosition,
        string playerName)
    {
        IsTransitioning = true;
        _fadeRect.MouseFilter = Control.MouseFilterEnum.Stop;

        // 1. Fade to black
        var fadeOut = CreateTween();
        fadeOut.TweenProperty(_fadeRect, "color:a", 1.0f, 0.25f);
        await ToSignal(fadeOut, Tween.SignalName.Finished);

        // 2. Switch scene
        Error err = GetTree().ChangeSceneToFile(targetScenePath);
        if (err != Error.Ok)
        {
            GD.PushError($"SceneManager failed to load '{targetScenePath}': {err}");
            await FadeInAsync();
            return;
        }

        // Wait two frames so the new scene finishes _Ready()
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

        // 3. Position the player in the new zone
        if (GetTree().GetFirstNodeInGroup("player") is Player player)
        {
            if (!string.IsNullOrWhiteSpace(playerName))
            {
                player.SetDisplayName(playerName);
            }

            if (exactPosition.HasValue)
            {
                player.GlobalPosition = exactPosition.Value;
            }
            else if (!string.IsNullOrWhiteSpace(targetSpawnName))
            {
                var spawn = GetTree().CurrentScene.FindChild(targetSpawnName, true, false) as Marker2D;
                if (spawn != null)
                {
                    player.GlobalPosition = spawn.GlobalPosition;
                }
                else
                {
                    GD.PushWarning($"Spawn Marker2D '{targetSpawnName}' not found in {targetScenePath}");
                }
            }
        }

        // 4. Fade back in
        await FadeInAsync();
    }

    private async Task FadeInAsync()
    {
        var fadeIn = CreateTween();
        fadeIn.TweenProperty(_fadeRect, "color:a", 0.0f, 0.25f);
        await ToSignal(fadeIn, Tween.SignalName.Finished);

        _fadeRect.MouseFilter = Control.MouseFilterEnum.Ignore;
        IsTransitioning = false;
    }
}