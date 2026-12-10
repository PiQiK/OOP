namespace app.World;

using Godot;
using app.Entities;
using app.Interfaces;
using app.Systems;

public partial class CollectibleItem : Area2D, IInteractable
{
    [Export] public string ItemId { get; set; } = "usc_id_lace";
    [Export] public string ItemName { get; set; } = "USC ID Lace";
    [Export] public int XpBonus { get; set; } = 30;

    public string PromptText => $"Pick up {ItemName}";

    public override void _Ready()
    {
        SyncVisibility();
        if (ProgressionManager.Instance != null)
        {
            ProgressionManager.Instance.OnProgressionUpdated += SyncVisibility;
        }
    }

    public override void _ExitTree()
    {
        if (ProgressionManager.Instance != null)
        {
            ProgressionManager.Instance.OnProgressionUpdated -= SyncVisibility;
        }
    }

    public void Interact(Player player)
    {
        if (ProgressionManager.Instance == null || ProgressionManager.Instance.HasItem(ItemId))
        {
            return;
        }

        ProgressionManager.Instance.CollectItem(ItemId, ItemName, XpBonus);
        TaskManager.Instance?.ReportProgress("collect", ItemId);
        SyncVisibility();
    }

    private void SyncVisibility()
    {
        bool collected = ProgressionManager.Instance != null && ProgressionManager.Instance.HasItem(ItemId);
        Visible = !collected;
        Monitorable = !collected;
        Monitoring = !collected;
    }
}