using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class RoleTowerRewardItem : GridProxyAbstract<RoleTowerRewardItemData>
{
	private static class EChildType
	{
		public const int TxtDesc = 0;

		public const int TxtProgress = 1;

		public const int RewardLayout = 2;

		public const int RewardItem = 3;

		public const int BtnReceive = 4;

		public const int PnlDoing = 5;

		public const int PnlReceived = 6;
	}

	private int RewardId;

	private GenericLayout<ActivitySmallItemGrid, IItemGridData>? RewardLayout;

	private ButtonItem? ReceiveButton;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(2);
		Func<ActivitySmallItemGrid> gridProxyCreateFunction = () => new ActivitySmallItemGrid();
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		RewardLayout = new GenericLayout<ActivitySmallItemGrid, IItemGridData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		ReceiveButton = new ButtonItem(((ULGUIBehaviour)GetButton(4)).RootUIComp.Get());
		ReceiveButton.SetFunction((int _) =>
		{
			OnClickReceive();
		});
	}

	public override void Refresh(RoleTowerRewardItemData data, bool isSelected, int gridIndex)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		RewardId = data.RewardId;
		Nullable rewardCfg = RoleTowerModel.Instance.GetRewardCfg(data.RewardId);
		if (!rewardCfg.HasValue)
		{
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		RoleTowerReward value = rewardCfg.Value;
		string desc = value.Desc;
		value = rewardCfg.Value;
		instance.SetLocalTextNew(text, desc, value.DescParam());
		RoleTowerRewardData? rewardState = RoleTowerModel.Instance.GetRewardState(data.RewardId);
		ERoleTowerRewardState eRoleTowerRewardState = rewardState?.State ?? ERoleTowerRewardState.UnFinish;
		int value2 = rewardState?.Progress ?? 0;
		int value3 = rewardState?.Target ?? 0;
		value = rewardCfg.Value;
		string text2;
		if (value.ProgressType != 1)
		{
			text2 = $"{value2}/{value3}";
		}
		else
		{
			text2 = ((eRoleTowerRewardState == ERoleTowerRewardState.UnFinish) ? "0/1" : "1/1");
		}
		UUIText? text3 = GetText(1);
		if (text3 != null)
		{
			text3.SetText(text2, true);
		}
		bool flag = eRoleTowerRewardState == ERoleTowerRewardState.CanReceive;
		SetButtonUiActive(4, flag);
		ReceiveButton?.SetRedDotVisible(flag);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(eRoleTowerRewardState == ERoleTowerRewardState.UnFinish);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(eRoleTowerRewardState == ERoleTowerRewardState.Received);
		}
		List<IItemGridData> list = new List<IItemGridData>();
		RewardConfig instance2 = RewardConfig.Instance;
		value = rewardCfg.Value;
		foreach (TItem dropPackagePreviewItem in instance2.GetDropPackagePreviewItemList(value.DropId))
		{
			list.Add(new ItemGridData
			{
				Item = dropPackagePreviewItem,
				HasClaimed = (eRoleTowerRewardState == ERoleTowerRewardState.Received)
			});
		}
		RewardLayout?.RefreshByData(list);
	}

	private void OnClickReceive()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		Nullable rewardCfg = RoleTowerModel.Instance.GetRewardCfg(RewardId);
		int num;
		if (!rewardCfg.HasValue)
		{
			num = 0;
		}
		else
		{
			RoleTowerReward valueOrDefault = rewardCfg.GetValueOrDefault();
			num = valueOrDefault.TabId;
		}
		int tabId = num;
		int[] array = RoleTowerModel.Instance.GetCanReceiveRewardTaskIds(tabId);
		if (array.Length == 0)
		{
			array = new int[1] { RewardId };
		}
		UniTaskExtensions.Forget(RoleTowerController.Instance.RewardTaskReceiveRequest(array));
	}

	public override object GetKey(RoleTowerRewardItemData data, int displayIndex)
	{
		return data.RewardId;
	}
}
