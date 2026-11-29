using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WuWuLogisticsRewardPreviewPanel : UiPanelBase
{
	private int PackConfigId;

	private WuWuLogisticsActivityData? ActivityData;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	protected ButtonItem? ConfirmQuick;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIHorizontalLayout)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		RewardScrollView = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(0), InitGridItem);
		ConfirmQuick = new ButtonItem(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(4)).RootUIComp));
		ConfirmQuick.SetFunction(OnClickConfirm);
	}

	public void SetPackConfigId(int packConfigId, WuWuLogisticsActivityData? activityData)
	{
		PackConfigId = packConfigId;
		ActivityData = activityData;
		RefreshContent();
		RefreshConfirmButtonRedPoint();
	}

	private void RefreshContent()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (PackConfigId == 0)
		{
			return;
		}
		Nullable taskPackageById = WuWuLogisticsConfig.Instance.GetTaskPackageById(PackConfigId);
		if (taskPackageById.HasValue)
		{
			int activityId = WuWuLogisticsActivityController.Instance.ActivityId;
			if (ActivityModel.Instance.GetActivityById(activityId) is WuWuLogisticsActivityData)
			{
				RewardConfig instance = RewardConfig.Instance;
				WuWuTaskPackage value = taskPackageById.Value;
				List<TItem> dropPackagePreviewItemList = instance.GetDropPackagePreviewItemList(value.DropId);
				RewardScrollView?.RefreshByData(dropPackagePreviewItemList);
				RefreshState();
			}
		}
	}

	private void RefreshState()
	{
		if (ActivityData == null)
		{
			return;
		}
		bool flag = ActivityData.TargetPackIsAllCompleted(PackConfigId);
		WuWuTaskPackData taskPackById = ActivityData.GetTaskPackById(PackConfigId);
		if (taskPackById != null)
		{
			bool hadReward = taskPackById.HadReward;
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(hadReward);
			}
			UUISprite? sprite = GetSprite(6);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(flag | hadReward);
			}
			UUIItem? item2 = GetItem(3);
			if (item2 != null)
			{
				item2.SetUIActive(flag && !hadReward);
			}
			UUIItem? item3 = GetItem(2);
			if (item3 != null)
			{
				item3.SetUIActive(!flag);
			}
		}
	}

	private CommonItemSmallItemGrid InitGridItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem _) => ActivityData.GetTaskPackById(PackConfigId)?.HadReward ?? false
		};
	}

	private void OnClickConfirm(int data)
	{
		if (ActivityData != null && ActivityData.TargetPackHasReceiveReward(PackConfigId))
		{
			WuWuLogisticsActivityController.Instance.RequestTaskPackageReward(PackConfigId);
		}
	}

	public void RefreshConfirmButtonRedPoint()
	{
		bool redDotVisible = ActivityData?.TargetPackHasReceiveReward(PackConfigId) ?? false;
		ConfirmQuick?.SetRedDotVisible(redDotVisible);
	}
}
