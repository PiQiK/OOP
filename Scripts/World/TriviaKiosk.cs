namespace app.World;

using Godot;
using app.Entities;
using app.Interfaces;
using app.Systems;

public partial class TriviaKiosk : Area2D, IInteractable
{
    [Export] public string TriviaId { get; set; } = "trivia_usc_motto";
    [Export] public string KioskLabel { get; set; } = "Campus Trivia Kiosk";

    public string PromptText => $"Inspect {KioskLabel}";

    public void Interact(Player player)
    {
        TriviaManager.Instance?.StartTrivia(TriviaId);
    }
}