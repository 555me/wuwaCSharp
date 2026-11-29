using System;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public interface IDeckBuilderCardDetailPanelData
{
	DeckInfo? DeckInfo { get; }

	Action? AddCardToDeck { get; }

	Action? RemoveCardFromDeck { get; }

	DetailViewCardItemData CardItemData { get; }

	int[] EntryIdList { get; }

	CardDetailItemData DetailItemData { get; }

	bool IsCardUnlocked { get; }

	int? CurrencyId { get; }

	int? UnlockCost { get; }

	int? CardLimit { get; }
}
