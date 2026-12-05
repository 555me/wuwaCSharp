using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class BabelTowerNormalQuestItem : GridProxyAbstract<int>
{
	private class EComponentDefine
	{
		public const int TitleText = 0;

		public const int RewardScrollerView = 1;

		public const int RewardItem = 2;

		public const int GetRewardBtn = 3;

		public const int MaskItem = 4;

		public const int DoingText = 5;

		public const int FishingItem = 6;
	}

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollerView;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickGetRewardBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RewardScrollerView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(1), InitRewardItem);
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Invalid comparison between Unknown and I4
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Invalid comparison between Unknown and I4
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Invalid comparison between Unknown and I4
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Invalid comparison between Unknown and I4
		BabelTowerTask babelTowerNormalQuest = BabelTowerConfig.Instance.GetBabelTowerNormalQuest(data);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), babelTowerNormalQuest.Title);
		List<TItem> data2 = ((babelTowerNormalQuest.DropId > 0) ? RewardConfig.Instance.GetDropPackagePreviewItemList(babelTowerNormalQuest.DropId) : new List<TItem>());
		RewardScrollerView?.RefreshByData(data2);
		BabelTowerData babelTowerData = BabelTowerController.Instance.GetBabelTowerData();
		babelTowerData.NormalQuest.TryGetValue(data, out ActivityTask value);
		ActivityTaskState val = (ActivityTaskState)((value != null) ? ((int)value.Status) : 0);
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive((int)val == 1);
		GetItem(6).SetUIActive((int)val == 2);
		bool flag = (int)val == 0;
		((UUIItem)GetText(5)).SetUIActive(flag);
		GetItem(4).SetUIActive((int)val == 2);
		if (!flag)
		{
			return;
		}
		babelTowerData.NormalLevelDataMap.TryGetValue(babelTowerNormalQuest.LevelId, out BabelActivityLevelInfo value2);
		if (value2 == null)
		{
			babelTowerData.HardLevelDataMap.TryGetValue(babelTowerNormalQuest.LevelId, out value2);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "BabelTowerTaskDoing");
		if (value2 != null)
		{
			long num = MathUtils.Instance.LongToNumber(value2.UnlockTime);
			if (TimeUtil.Instance.GetServerTimeStamp() < (double)num)
			{
				ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat((long)(((double)num - TimeUtil.Instance.GetServerTimeStamp()) * TimeUtil.Instance.Millisecond));
				GetText(5).SetText(remainTimeDataFormat.CountDownText ?? "", true);
			}
		}
	}

	private void OnClickGetRewardBtn()
	{
		List<int> finishedTaskIds = BabelTowerController.Instance.GetBabelTowerData().GetFinishedTaskIds();
		if (finishedTaskIds.Count > 0)
		{
			BabelTowerController.Instance.BabelTowerMultiTaskRewardRequest(finishedTaskIds);
		}
	}

	private CommonItemSmallItemGrid InitRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}
}
