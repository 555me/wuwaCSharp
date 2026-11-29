namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public interface ICardTabItemData
{
	ECardTabType TabType { get; set; }

	ECardElement? ElementConfigId { get; set; }

	string TabTexturePath { get; set; }

	string TabElementColor { get; set; }

	bool ShowRedDot { get; set; }

	bool IsDisable { get; set; }

	bool IsArrivedMax { get; set; }
}
