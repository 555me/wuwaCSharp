using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;
using CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckDetail;

public class PhantomArenaDeckDetailViewData : IPhantomArenaDeckDetailViewData
{
	public DeckInfo DeckInfo { get; set; }

	public bool ShowLocked { get; set; }

	public int ActivityId { get; set; }

	public int? CurrencyId { get; set; }

	public int? CurCardId { get; set; }

	public DetailViewCardItemData CardItemData { get; set; }

	public CardDetailItemData DetailItemData { get; set; }

	public List<int> EntryList { get; set; }

	public bool? IsUnlock { get; set; }

	public bool? IsRecommend { get; set; }

	public Action<DeckInfo> SaveRecommendDeckCallback { get; set; }
}
