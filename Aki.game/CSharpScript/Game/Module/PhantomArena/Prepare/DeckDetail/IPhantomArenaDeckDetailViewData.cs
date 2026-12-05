using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;
using CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckDetail;

public interface IPhantomArenaDeckDetailViewData
{
	DeckInfo DeckInfo { get; set; }

	bool ShowLocked { get; set; }

	int ActivityId { get; set; }

	int? CurrencyId { get; set; }

	int? CurCardId { get; set; }

	DetailViewCardItemData CardItemData { get; set; }

	CardDetailItemData DetailItemData { get; set; }

	List<int> EntryList { get; set; }

	bool? IsUnlock { get; set; }

	bool? IsRecommend { get; set; }

	Action<DeckInfo> SaveRecommendDeckCallback { get; set; }
}
