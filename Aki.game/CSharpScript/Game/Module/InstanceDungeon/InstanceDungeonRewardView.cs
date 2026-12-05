using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceDungeonRewardView : UiViewBase
{
	private static class EChildCom
	{
		public const int TitleText = 0;

		public const int SubTitleText = 1;

		public const int RewardLayout = 2;
	}

	private GenericScrollViewNew<InstanceDungeonRewardItem, (int, int)>? RewardViewItemScroll;

	public InstanceDungeonRewardView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		RewardViewItemScroll = new GenericScrollViewNew<InstanceDungeonRewardItem, (int, int)>(GetScrollViewWithScrollbar(2), InitItem);
	}

	protected override void OnBeforeShow()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "InstanceRewardTitle");
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "InstanceRewardSubTitle");
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(InstanceDungeonEntranceModel.Instance.SelectInstanceId).Value;
		int rewardId = value.RewardId;
		ExchangeReward value2 = ExchangeRewardConfig.Instance.GetExchangeRewardConfig(rewardId).Value;
		Dictionary<int, int> dictionary = value2.RewardId();
		List<(int, int)> list = new List<(int, int)>();
		int curWorldLevel = WorldLevelModel.Instance.CurWorldLevel;
		int recommendLevel = 0;
		int selectIndex = 0;
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			list.Add((item.Key, item.Value));
			if (recommendLevel < item.Key && curWorldLevel >= item.Key)
			{
				recommendLevel = item.Key;
				selectIndex = list.Count - 1;
			}
		}
		TTimerAction val2 = default;
		RewardViewItemScroll.RefreshByData(list, () =>
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected Obj, but got Unknown
			//IL_0066: Expected Obj, but got Unknown
			foreach (InstanceDungeonRewardItem scrollItem in RewardViewItemScroll.GetScrollItemList())
			{
				scrollItem.SetCurrentItem(recommendLevel);
			}
			TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
			TTimerAction val = val2;
			if (val == null)
			{
				val2 = (float _) =>
				{
					RewardViewItemScroll.ScrollToTop(selectIndex);
				};
				TTimerAction val3 = val2;
				val2 = val2;
				val = val3;
			}
			gameplayTimeInstance.Next(val, (Stat)null, (string)null);
		});
	}

	private InstanceDungeonRewardItem InitItem()
	{
		return new InstanceDungeonRewardItem();
	}
}
