namespace app.Entities;

using System;
using Godot;
using app.Interfaces;
using app.Systems;

public partial class Player : Character
{
    public event Action<string> OnInteractPromptChanged;

    private Area2D _interactionZone;
    private AnimatedSprite2D _animatedSprite;
    private IInteractable _currentTarget;
    private string _facingAnim = "down";
    private string _lastPrompt = string.Empty;

    public override void _Ready()
    {
        AddToGroup("player");
        _interactionZone = GetNode<Area2D>("InteractionZone");
        _animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

        _animatedSprite.Animation = "walk_down";
        _animatedSprite.Frame = 1;
    }

    public override void _PhysicsProcess(double delta)
    {
        bool isUiLocked =
            (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive) ||
            (TriviaManager.Instance != null && TriviaManager.Instance.IsTriviaActive) ||
            (SceneManager.Instance != null && SceneManager.Instance.IsTransitioning);

        if (isUiLocked)
        {
            ApplyMovement(Vector2.Zero);
            UpdateAnimation(Vector2.Zero);
            UpdatePrompt(string.Empty);
            return;
        }

        Vector2 inputDirection = Input.GetVector("Move_Left", "Move_Right", "Move_Up", "Move_Down");
        ApplyMovement(inputDirection);
        UpdateAnimation(inputDirection);
        UpdateInteractionZoneDirection();
        DetectNearestInteractable();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (TriviaManager.Instance != null && TriviaManager.Instance.IsTriviaActive)
        {
            return;
        }

        if (@event.IsActionPressed("Interact"))
        {
            if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive)
            {
                DialogueManager.Instance.AdvanceDialogue();
            }
            else if (_currentTarget != null)
            {
                _currentTarget.Interact(this);
            }
        }
    }

    private void UpdateAnimation(Vector2 inputDirection)
    {
        if (inputDirection == Vector2.Zero)
        {
            _animatedSprite.Stop();
            _animatedSprite.Animation = $"walk_{_facingAnim}";
            _animatedSprite.Frame = 1;
            return;
        }

        if (Mathf.Abs(inputDirection.X) > Mathf.Abs(inputDirection.Y))
        {
            _facingAnim = inputDirection.X > 0 ? "right" : "left";
        }
        else
        {
            _facingAnim = inputDirection.Y > 0 ? "down" : "up";
        }

        string animName = $"walk_{_facingAnim}";
        if (_animatedSprite.Animation != animName || !_animatedSprite.IsPlaying())
        {
            _animatedSprite.Play(animName);
        }
    }

    private void UpdateInteractionZoneDirection()
    {
        if (FacingDirection != Vector2.Zero)
        {
            _interactionZone.Rotation = FacingDirection.Angle();
        }
    }

    private void DetectNearestInteractable()
    {
        _currentTarget = null;
        float closestDist = float.MaxValue;

        foreach (Node2D body in _interactionZone.GetOverlappingBodies())
        {
            if (body != this && body is IInteractable interactable)
            {
                float dist = GlobalPosition.DistanceSquaredTo(body.GlobalPosition);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    _currentTarget = interactable;
                }
            }
        }

        foreach (Area2D area in _interactionZone.GetOverlappingAreas())
        {
            if (area is IInteractable interactable)
            {
                float dist = GlobalPosition.DistanceSquaredTo(area.GlobalPosition);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    _currentTarget = interactable;
                }
            }
        }

        UpdatePrompt(_currentTarget != null ? $"[E] {_currentTarget.PromptText}" : string.Empty);
    }

    private void UpdatePrompt(string prompt)
    {
        if (prompt == _lastPrompt) return;
        _lastPrompt = prompt;
        OnInteractPromptChanged?.Invoke(prompt);
    }
}