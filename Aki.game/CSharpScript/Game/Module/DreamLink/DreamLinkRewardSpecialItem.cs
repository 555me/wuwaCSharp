using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkRewardSpecialItem : UiPanelBase
{
	private class EComponents
	{
		public const int Panel = 0;

		public const int TxtTitle = 1;

		public const int TxtProgress = 2;

		public const int SpriteProgress = 3;

		public const int RewardLayout = 4;

		public const int RewardItem = 5;
	}

	protected GenericScrollViewNew<DreamLinkRewardSmallGrid, IDreamLinkRewardGridData>? RewardScrollView;

	protected DreamLinkRewardData RewardData;

	public DreamLinkRewardSpecialItem(DreamLinkRewardData rewardData)
	{
		RewardData = rewardData;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		RewardScrollView = new GenericScrollViewNew<DreamLinkRewardSmallGrid, IDreamLinkRewardGridData>(GetScrollViewWithScrollbar(4), InitGridItem);
	}

	protected override void OnBeforeShow()
	{
		Refresh();
	}

	private DreamLinkRewardSmallGrid InitGridItem()
	{
		return new DreamLinkRewardSmallGrid();
	}

	public void Refresh()
	{
		RefreshProgress();
		RefreshReward();
	}

	private void RefreshProgress()
	{
		int current = RewardData.Current;
		int target = RewardData.Target;
		GetText(2).SetText($"{current}/{target}", true);
		GetSprite(3).SetFillAmount((float)current / (float)target);
	}

	private void RefreshReward()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Nullable limitTimeRewardConfig = DreamLinkConfig.Instance.GetLimitTimeRewardConfig(RewardData.Id);
		if (limitTimeRewardConfig.HasValue)
		{
			RewardConfig instance = RewardConfig.Instance;
			RogueLimitTimeReward value = limitTimeRewardConfig.Value;
			List<TItem> dropPackagePreviewItemList = instance.GetDropPackagePreviewItemList(value.TargetReward);
			IDreamLinkRewardGridData[] array = new IDreamLinkRewardGridData[dropPackagePreviewItemList.Count];
			for (int i = 0; i < dropPackagePreviewItemList.Count; i++)
			{
				TItem item = dropPackagePreviewItemList[i];
				array[i] = new DreamLinkRewardGridData
				{
					RewardId = RewardData.Id,
					Item = item,
					Status = RewardData.Status,
					ReceiveDelegate = OnReceiveDelegate
				};
			}
			RewardScrollView.RefreshByData(array);
		}
	}

	private void OnReceiveDelegate()
	{
		DreamLinkController.Instance.LimitTimeRewardRequest(RewardData.Id);
	}
}
