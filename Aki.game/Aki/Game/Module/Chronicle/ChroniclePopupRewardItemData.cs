using System;
using System.Collections.Generic;

namespace Aki.Game.Module.Chronicle;

public class ChroniclePopupRewardItemData
{
	public string TitleKey = "";

	public List<TItem> RewardList = new List<TItem>();

	public Func<TItem, bool>? ShowReceived;
}
