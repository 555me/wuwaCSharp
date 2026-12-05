using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WeekCardRewardGrid : GridProxyAbstract<IWeekRewardData>
{
	private class EComponent
	{
		public const int BtnReward = 0;

		public const int TextureReward = 1;

		public const int TextCount = 2;
	}

	private int ItemId;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickReward));
		BtnBindInfo = list2;
	}

	public void Refresh(IWeekRewardData rewardData)
	{
		ItemId = rewardData.ItemId;
		SetItemIcon(GetTexture(1), rewardData.ItemId);
		GetText(2).SetText(rewardData.Count.ToString(), true);
	}

	public override void Refresh(IWeekRewardData? data, bool isSelected, int gridIndex)
	{
		if (data != null)
		{
			Refresh(data);
		}
	}

	private void OnClickReward()
	{
		ItemController.Instance.OpenItemTipsByItemId(ItemId);
	}
}
