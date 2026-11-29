namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public interface IDeckBuilderCardDeleteFilterItemData
{
	ECardElement Element { get; }

	bool Enabled { get; }

	bool Selected { get; }
}
