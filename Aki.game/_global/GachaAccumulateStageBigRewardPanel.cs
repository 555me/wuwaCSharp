using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class GachaAccumulateStageBigRewardPanel : UiPanelBase
{
	private const string ReceivedCheckColor = "eae4ab";

	private CommonItemSmallItemGrid? ItemGrid;

	private int AccumulateId;

	private GachaAccumulateRewardData? CurrentReward;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ItemGrid = new CommonItemSmallItemGrid();
		ItemGrid.CreateThenShowByActor(((UActorComponent)GetItem(1)).GetOwner());
		ItemGrid.SetAllowClickBack(isAllow: false);
		ItemGrid.BindOnExtendToggleClicked((MediumItemGridExtendCallback _) =>
		{
			OnClickPanel();
		});
		ItemGrid.ShowReceivedCallBack = (TItem _) =>
		{
			GachaAccumulateRewardData? currentReward = CurrentReward;
			return currentReward != null && currentReward.Status == EGachaAccumulateRewardStatus.Claimed;
		};
		ItemGrid.ShowReceivableCallBack = (TItem _) =>
		{
			GachaAccumulateRewardData? currentReward = CurrentReward;
			return currentReward != null && currentReward.Status == EGachaAccumulateRewardStatus.CanClaim;
		};
		GetExtendToggle(0).OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
		GetExtendToggle(0).OnUndeterminedClicked.Add((Action)OnClickPanel);
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Remove((Action<EToggleState>)OnToggleStateChange);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(0);
		if (extendToggle2 != null)
		{
			extendToggle2.OnUndeterminedClicked.Remove((Action)OnClickPanel);
		}
	}

	public void Refresh(int accumulateId, GachaAccumulateRewardData? reward)
	{
		AccumulateId = accumulateId;
		CurrentReward = reward;
		if (reward == null)
		{
			SetUiActive(visibility: false);
			return;
		}
		SetUiActive(visibility: true);
		RewardItemData rewardItemData = reward.GetRewardItemList()[0];
		TItem data = new TItem
		{
			ItemData = new InventoryDefine.GetItemData(rewardItemData.ConfigId, 0),
			Count = rewardItemData.Count
		};
		ItemGrid.Refresh(data);
		ItemGrid.SetRedDotVisible(reward.Status == EGachaAccumulateRewardStatus.CanClaim);
		if (reward.Status == EGachaAccumulateRewardStatus.Claimed)
		{
			ItemGrid.SetReceivedColor("eae4ab");
		}
		GetText(2).SetText(reward.GachaNum.ToString(), true);
	}

	private void OnToggleStateChange(EToggleState _)
	{
		OnClickPanel();
	}

	private void OnClickPanel()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentReward == null)
		{
			return;
		}
		if (CurrentReward.Status != EGachaAccumulateRewardStatus.CanClaim)
		{
			ItemController.Instance.OpenItemTipsByItemId(CurrentReward.GetRewardItemList()[0].ConfigId);
			return;
		}
		GachaAccumulateData accumulateData = GachaAccumulateModel.Instance.GetAccumulateData(AccumulateId);
		if (accumulateData != null)
		{
			List<int> list = accumulateData.CollectAllClaimableRewardIds();
			UniTaskExtensions.Forget<bool>(GachaAccumulateController.Instance.ClaimAccumulateRewardAsync(AccumulateId, list.ToArray(), Array.Empty<int>()));
		}
	}
}
