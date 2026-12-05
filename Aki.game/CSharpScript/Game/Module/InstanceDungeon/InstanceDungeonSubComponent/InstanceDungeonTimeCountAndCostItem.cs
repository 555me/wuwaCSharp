using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonSubComponent;

public class InstanceDungeonTimeCountAndCostItem : UiPanelBase
{
	private enum EChildType
	{
		ItemIconTex,
		TimeCountTxt,
		ItemCountNumTxt
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void RefreshItem(TItem item, int instanceId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(instanceId).Value;
		int rewardId = value.RewardId;
		Nullable exchangeRewardConfig = ExchangeRewardConfig.Instance.GetExchangeRewardConfig(rewardId);
		int? num;
		if (!exchangeRewardConfig.HasValue)
		{
			num = null;
		}
		else
		{
			ExchangeReward valueOrDefault = exchangeRewardConfig.GetValueOrDefault();
			num = valueOrDefault.SharedId;
		}
		int? id = num;
		if (id.HasValue && id.Value != 0)
		{
			Nullable exchangeShareConfig = ExchangeRewardConfig.Instance.GetExchangeShareConfig(id);
			int exchangeRewardShareCount = ExchangeRewardModel.Instance.GetExchangeRewardShareCount(id.Value);
			ExchangeShared value2 = exchangeShareConfig.Value;
			int maxCount = value2.MaxCount;
			int num2 = maxCount - exchangeRewardShareCount;
			int num3 = ((num2 >= 0) ? num2 : 0);
			if (num3 == 0)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(1), "InstanceCanRewardTimesDepleted", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num3, maxCount }));
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(1), "InstanceCanRewardTimes", new _003C_003Ez__ReadOnlySingleElementList<object>(num3 + "/" + maxCount));
			}
		}
		bool flag = item.ItemData.ItemId == 5 && !PowerModel.Instance.IsPowerEnough(item.Count);
		UUIText text = GetText(2);
		if (text != null)
		{
			text.SetText("x" + item.Count, true);
		}
		if (text != null)
		{
			bool flag2 = flag;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag2, ref val);
		}
		SetItemIcon(GetTexture(0), item.ItemData.ItemId);
	}
}
