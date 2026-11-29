using System;
using CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;

public class DeckBuilderCardItemData : CardInfoBase
{
	public required DeckInfo DeckInfo;

	public required bool Disabled;

	public required bool IsAllInDeck;

	public required int LeftCount;

	public required int MaxCount;

	public required Action<int, int> AddCardToDeck;

	public required Action<int> OpenCardInfoView;
}
