namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class DeckBuilderCardSlotItemData : IDeckBuilderCardSlotItemData
{
	public DeckCardSlotInfo SlotInfo { get; set; }

	public bool Locked { get; set; }

	public bool RedDotState { get; set; }

	public bool OutlookUnlocked { get; set; }

	public bool NeedPlayAddAnim { get; set; }
}
