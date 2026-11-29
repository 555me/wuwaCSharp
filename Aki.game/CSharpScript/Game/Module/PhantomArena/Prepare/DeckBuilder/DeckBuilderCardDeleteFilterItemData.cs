namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class DeckBuilderCardDeleteFilterItemData : IDeckBuilderCardDeleteFilterItemData
{
	public ECardElement Element { get; set; }

	public bool Enabled { get; set; }

	public bool Selected { get; set; }
}
