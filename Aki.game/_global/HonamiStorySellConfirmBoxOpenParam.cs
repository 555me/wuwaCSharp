using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.HonamiStory;

public class HonamiStorySellConfirmBoxOpenParam : IHonamiStorySellConfirmBoxOpenParam
{
	public List<IHonamiStoryItemSellInfo> SellItemList { get; set; } = new List<IHonamiStoryItemSellInfo>();

	public Action SellCallback { get; set; } = () =>
	{
	};
}
