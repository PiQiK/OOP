namespace app.UI;

using Godot;
using app.Systems;

public partial class QuestMarker : Node2D
{
    public enum MarkerState
    {
        Hidden,
        Available,      // Gold "!"
        InProgress,     // Gray "?"
        ReadyToTurnIn   // Green "?"
    }

    [ExportGroup("Task Sync")]
    // Matches the task "id" in Data/tasks.json. Leave blank to control manually via CurrentState.
    [Export] public string QuestId { get; set; } = string.Empty;

    // False = NPC gives this quest (shows "!" before starting, "?" while active, hidden when done).
    // True  = NPC is the target of an already-active task like PortalGuard (shows "!" only while active).
    [Export] public bool IsObjectiveTarget { get; set; } = false;

    [ExportGroup("Appearance")]
    [Export] public MarkerState CurrentState { get; set; } = MarkerState.Available;
    [Export] public Vector2 MarkerOffset { get; set; } = new Vector2(0, -16);
    [Export] public float BobDistance { get; set; } = 2.0f;

    private Label _label;
    private Tween _bobTween;

    public override void _Ready()
    {
        Position = MarkerOffset;
        Scale = new Vector2(0.5f, 0.5f);
        ZIndex = 19;

        _label = new Label
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Bottom,
            Size = new Vector2(40, 40),
            Position = new Vector2(-20, -40),
            MouseFilter = Control.MouseFilterEnum.Ignore
        };

        _label.AddThemeFontSizeOverride("font_size", 24);
        _label.AddThemeColorOverride("font_outline_color", new Color(0, 0, 0, 0.95f));
        _label.AddThemeConstantOverride("outline_size", 6);

        AddChild(_label);

        if (TaskManager.Instance != null)
        {
            TaskManager.Instance.OnTasksUpdated += RefreshFromTaskManager;
        }

        RefreshFromTaskManager();
        StartBobbing();
    }

    public override void _ExitTree()
    {
        if (TaskManager.Instance != null)
        {
            TaskManager.Instance.OnTasksUpdated -= RefreshFromTaskManager;
        }
    }

    private void RefreshFromTaskManager()
    {
        if (string.IsNullOrWhiteSpace(QuestId) || TaskManager.Instance == null)
        {
            SetState(CurrentState);
            return;
        }

        bool isActive = TaskManager.Instance.ActiveTaskIds.Contains(QuestId);
        bool isCompleted = TaskManager.Instance.CompletedTaskIds.Contains(QuestId);

        if (IsObjectiveTarget)
        {
            SetState(isActive ? MarkerState.Available : MarkerState.Hidden);
        }
        else
        {
            if (isCompleted)
                SetState(MarkerState.Hidden);
            else if (isActive)
                SetState(MarkerState.InProgress);
            else
                SetState(MarkerState.Available);
        }
    }

    public void SetState(MarkerState state)
    {
        CurrentState = state;
        if (_label == null) return;

        switch (state)
        {
            case MarkerState.Hidden:
                Visible = false;
                break;

            case MarkerState.Available:
                Visible = true;
                _label.Text = "!";
                _label.AddThemeColorOverride("font_color", new Color("#FFD966"));
                break;

            case MarkerState.InProgress:
                Visible = true;
                _label.Text = "?";
                _label.AddThemeColorOverride("font_color", new Color("#CBD5E1"));
                break;

            case MarkerState.ReadyToTurnIn:
                Visible = true;
                _label.Text = "?";
                _label.AddThemeColorOverride("font_color", new Color("#4ADE80"));
                break;
        }
    }

    private void StartBobbing()
    {
        _bobTween?.Kill();
        _bobTween = CreateTween().SetLoops();
        _bobTween.TweenProperty(this, "position:y", MarkerOffset.Y - BobDistance, 0.45f)
            .SetTrans(Tween.TransitionType.Sine)
            .SetEase(Tween.EaseType.InOut);
        _bobTween.TweenProperty(this, "position:y", MarkerOffset.Y, 0.45f)
            .SetTrans(Tween.TransitionType.Sine)
            .SetEase(Tween.EaseType.InOut);
    }
}