using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonSubComponent;

public class InstanceDungeonTimeAndCountItem : UiPanelBase
{
	private enum EChildType
	{
		UIItemFrequency,
		UIItemTime,
		TextFrequency,
		TextTime
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void RefreshItem(int instanceId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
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
			GetItem(0).SetUIActive(true);
			((UUIItem)GetText(2)).SetUIActive(true);
			int exchangeRewardShareCount = ExchangeRewardModel.Instance.GetExchangeRewardShareCount(id.Value);
			ExchangeShared value2 = exchangeShareConfig.Value;
			int maxCount = value2.MaxCount;
			int num2 = maxCount - exchangeRewardShareCount;
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "InstanceCanRewardTimes", new _003C_003Ez__ReadOnlySingleElementList<object>(((num2 >= 0) ? num2 : 0) + "/" + maxCount));
			if (num2 == maxCount)
			{
				GetItem(1).SetUIActive(false);
				return;
			}
		}
		else
		{
			value = InstanceDungeonConfig.Instance.GetConfig(instanceId).Value;
			int enterControlId = value.EnterControlId;
			InstanceDungeonData instanceData = InstanceDungeonEntranceModel.Instance.GetInstanceData(enterControlId);
			if (instanceData != null)
			{
				_ = instanceData.LimitChallengedTimes;
				GetItem(0).SetUIActive(true);
				((UUIItem)GetText(2)).SetUIActive(true);
				int num3 = ((instanceData.LeftChallengedTimes >= 0) ? instanceData.LeftChallengedTimes : 0);
				LguiUtil.Instance.SetLocalTextNew(GetText(2), "InstanceCanRewardTimes", new _003C_003Ez__ReadOnlySingleElementList<object>(num3 + "/" + instanceData.LimitChallengedTimes));
				if (num3 == instanceData.LimitChallengedTimes)
				{
					GetItem(1).SetUIActive(false);
					return;
				}
			}
			else
			{
				GetItem(0).SetUIActive(false);
				((UUIItem)GetText(2)).SetUIActive(false);
			}
		}
		long num4 = InstanceDungeonEntranceModel.Instance.GetInstanceResetTime(instanceId).GetValueOrDefault();
		if (num4 <= 0)
		{
			num4 = InstanceDungeonEntranceModel.Instance.EntranceEndTime;
		}
		double num5 = (double)num4 - TimeUtil.Instance.GetServerTime();
		if (num4 > 0 && num5 > 0.0)
		{
			GetItem(1).SetUIActive(true);
			IRemainTime val = TimeUtil.Instance.CalculateRemainingTime(num5, (ETimeType)1);
			LguiUtil.Instance.SetLocalText(GetText(3), val.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>((val.TimeValue <= 0) ? 1 : val.TimeValue));
		}
		else
		{
			GetItem(1).SetUIActive(false);
		}
	}
}
