namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class CardTabItemData : ICardTabItemData
{
	public ECardTabType TabType { get; set; }

	public ECardElement? ElementConfigId { get; set; }

	public string TabTexturePath { get; set; }

	public string TabElementColor { get; set; }

	public bool ShowRedDot { get; set; }

	public bool IsDisable { get; set; }

	public bool IsArrivedMax { get; set; }
}
