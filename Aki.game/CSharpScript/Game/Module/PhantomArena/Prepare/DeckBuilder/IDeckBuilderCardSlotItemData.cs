namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public interface IDeckBuilderCardSlotItemData
{
	DeckCardSlotInfo SlotInfo { get; set; }

	bool Locked { get; set; }

	bool RedDotState { get; set; }

	bool OutlookUnlocked { get; set; }

	bool NeedPlayAddAnim { get; set; }
}
