using System;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class DeckBuilderCardInfoTabItemData
{
	public int TabIndex;

	public string TabNameTextId = string.Empty;

	public Action<int>? OnSelect;
}
