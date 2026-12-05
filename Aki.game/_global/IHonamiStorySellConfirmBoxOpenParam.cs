using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.HonamiStory;

public interface IHonamiStorySellConfirmBoxOpenParam
{
	List<IHonamiStoryItemSellInfo> SellItemList { get; set; }

	Action SellCallback { get; set; }
}
