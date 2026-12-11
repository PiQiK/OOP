namespace app.UI;

using Godot;
using app.Entities;

public partial class ProximityLabel : Area2D
{
    [Export] public string LabelText { get; set; } = "Exit";
    [Export] public string SubText { get; set; } = string.Empty;
    [Export] public Vector2 LabelOffset { get; set; } = new Vector2(0, -18);
    [Export] public Color TextColor { get; set; } = Colors.White;

    private Node2D _anchor;
    private Tween _fadeTween;

    public override void _Ready()
    {
        // Passive sensor: only watches Layer 2 (Player), never interferes with InteractionZone
        CollisionLayer = 0;
        CollisionMask = 0;
        SetCollisionMaskValue(2, true);

        BuildFloatingLabel();

        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;
    }

    public override void _ExitTree()
    {
        BodyEntered -= OnBodyEntered;
        BodyExited -= OnBodyExited;
    }

    private void BuildFloatingLabel()
    {
        _anchor = new Node2D
        {
            Position = LabelOffset,
            Scale = new Vector2(0.45f, 0.45f), // Keeps font crisp at 16x16 pixel-art zoom
            ZIndex = 20,
            Modulate = new Color(1, 1, 1, 0)
        };

        string fullText = string.IsNullOrWhiteSpace(SubText)
            ? LabelText
            : $"{LabelText}\n{SubText}";

        var label = new Label
        {
            Text = fullText,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Bottom,
            Size = new Vector2(280, 64),
            Position = new Vector2(-140, -64),
            MouseFilter = Control.MouseFilterEnum.Ignore
        };

        label.AddThemeFontSizeOverride("font_size", 18);
        label.AddThemeColorOverride("font_color", TextColor);
        label.AddThemeColorOverride("font_outline_color", new Color(0, 0, 0, 0.92f));
        label.AddThemeConstantOverride("outline_size", 5);

        _anchor.AddChild(label);
        AddChild(_anchor);
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Player) FadeTo(1.0f);
    }

    private void OnBodyExited(Node2D body)
    {
        if (body is Player) FadeTo(0.0f);
    }

    private void FadeTo(float targetAlpha)
    {
        _fadeTween?.Kill();
        _fadeTween = CreateTween();
        _fadeTween.TweenProperty(_anchor, "modulate:a", targetAlpha, 0.15f);
    }
}