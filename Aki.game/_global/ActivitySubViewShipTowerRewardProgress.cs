using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivitySubViewShipTowerRewardProgress : UiPanelBase
{
	private enum EChildTypeRewardProgress
	{
		TxtRewardName,
		TxtRewardProgress
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void SetData(ShipTowerAreaItemData data)
	{
		int num = 0;
		foreach (ShipTowerRewardItemData reward in data.RewardList)
		{
			if (reward.IsCompleted)
			{
				num++;
			}
		}
		int count = data.RewardList.Count;
		GetText(1).SetText($"<color=#fff7a8ff>{num}</color>/<color=#ece5d8ff>{count}</color>", true);
	}
}
