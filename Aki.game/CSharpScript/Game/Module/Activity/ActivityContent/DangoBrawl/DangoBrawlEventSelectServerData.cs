using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlEventSelectServerData
{
	public readonly List<CardInfo> CardInfos = new List<CardInfo>();

	public DangoBrawlEventInfo CurrentEventSelectInfo
	{
		set
		{
			CardInfos.Clear();
			foreach (DangoBrawlEventSlotInfo slot in value.Slots)
			{
				CardInfos.Add(new CardInfo
				{
					CardId = slot.EventConfigId,
					TotalRefreshCount = value.PerSlotRefreshLimit,
					RefreshCount = slot.RefreshedCount
				});
			}
		}
	}

	public bool UpdateSlot(int index, DangoBrawlEventSlotInfo slot)
	{
		if (index < 0 || index >= CardInfos.Count)
		{
			return false;
		}
		CardInfo value = CardInfos[index];
		value.CardId = slot.EventConfigId;
		value.RefreshCount = slot.RefreshedCount;
		CardInfos[index] = value;
		return true;
	}
}
