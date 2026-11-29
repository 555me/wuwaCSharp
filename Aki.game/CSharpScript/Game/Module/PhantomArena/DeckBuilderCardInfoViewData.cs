using System;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;
using CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

namespace CSharpScript.Game.Module.PhantomArena;

public class DeckBuilderCardInfoViewData
{
	public required int CurCardId;

	public required bool NeedOutlookTab;

	public int? CurCardIndex;

	public int? CurrencyId;

	public int? SelectedTabIndex;

	public DeckBuilderCardItemData[]? CardList;

	public DeckInfo? DeckInfo;

	public Action<int, int>? AddCardToDeck;

	public Action<int, int>? RemoveCardFromDeck;
}
