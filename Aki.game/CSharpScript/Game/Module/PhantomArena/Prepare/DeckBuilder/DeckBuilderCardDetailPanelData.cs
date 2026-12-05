using System;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class DeckBuilderCardDetailPanelData : IDeckBuilderCardDetailPanelData
{
	public DeckInfo? DeckInfo { get; set; }

	public Action? AddCardToDeck { get; set; }

	public Action? RemoveCardFromDeck { get; set; }

	public DetailViewCardItemData CardItemData { get; set; }

	public int[] EntryIdList { get; set; }

	public CardDetailItemData DetailItemData { get; set; }

	public bool IsCardUnlocked { get; set; }

	public int? CurrencyId { get; set; }

	public int? UnlockCost { get; set; }

	public int? CardLimit { get; set; }
}
