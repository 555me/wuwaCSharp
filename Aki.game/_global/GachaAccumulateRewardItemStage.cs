using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class GachaAccumulateRewardItemStage : GridProxyAbstract<GachaAccumulateRewardItemStageData>
{
	private const string ReceivedCheckColor = "eae4ab";

	private GachaAccumulateRewardItemStageData? Data;

	private CommonItemSmallItemGrid? CommonItemGrid;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		CommonItemGrid = new CommonItemSmallItemGrid();
		CommonItemGrid.CreateThenShowByActor(((UActorComponent)GetItem(3)).GetOwner());
		CommonItemGrid.SetAllowClickBack(isAllow: false);
		CommonItemGrid.BindOnExtendToggleClicked((MediumItemGridExtendCallback _) =>
		{
			OnClickButton();
		});
		CommonItemGrid.ShowReceivedCallBack = (TItem _) =>
		{
			GachaAccumulateRewardItemStageData? data = Data;
			return data != null && data.Data?.Status == EGachaAccumulateRewardStatus.Claimed;
		};
		CommonItemGrid.ShowReceivableCallBack = (TItem _) =>
		{
			GachaAccumulateRewardItemStageData? data = Data;
			return data != null && data.Data?.Status == EGachaAccumulateRewardStatus.CanClaim;
		};
		GetExtendToggle(0).OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
		GetExtendToggle(0).OnUndeterminedClicked.Add((Action)OnClickButton);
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
			extendToggle2.OnUndeterminedClicked.Remove((Action)OnClickButton);
		}
	}

	public override void Refresh(GachaAccumulateRewardItemStageData data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshStateSubPanel(data);
		RefreshItem(data);
		GetText(5).SetText(data.Data.GachaNum.ToString(), true);
	}

	private void RefreshStateSubPanel(GachaAccumulateRewardItemStageData data)
	{
		EGachaAccumulateRewardStatus status = data.Data.Status;
		GetItem(1).SetUIActive(status == EGachaAccumulateRewardStatus.NotReached);
		GetItem(2).SetUIActive(status == EGachaAccumulateRewardStatus.CanClaim);
		GetItem(4).SetUIActive(status == EGachaAccumulateRewardStatus.Claimed);
	}

	private void RefreshItem(GachaAccumulateRewardItemStageData data)
	{
		RewardItemData rewardItemData = data.Data.GetRewardItemList()[0];
		TItem data2 = new TItem
		{
			ItemData = new InventoryDefine.GetItemData(rewardItemData.ConfigId, 0),
			Count = rewardItemData.Count
		};
		CommonItemGrid.Refresh(data2);
		CommonItemGrid.SetRedDotVisible(data.Data.Status == EGachaAccumulateRewardStatus.CanClaim);
		if (data.Data.Status == EGachaAccumulateRewardStatus.Claimed)
		{
			CommonItemGrid.SetReceivedColor("eae4ab");
		}
	}

	private void OnToggleStateChange(EToggleState _)
	{
		OnClickButton();
	}

	private void OnClickButton()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		GachaAccumulateData accumulateData = GachaAccumulateModel.Instance.GetAccumulateData(Data.AccumulateId);
		EGachaAccumulateRewardStatus status = Data.Data.Status;
		if (status == EGachaAccumulateRewardStatus.NotReached || status == EGachaAccumulateRewardStatus.Claimed)
		{
			ItemController.Instance.OpenItemTipsByItemId(Data.Data.GetRewardItemList()[0].ConfigId);
			return;
		}
		List<int> list = accumulateData.CollectAllClaimableRewardIds();
		UniTaskExtensions.Forget<bool>(GachaAccumulateController.Instance.ClaimAccumulateRewardAsync(Data.AccumulateId, list.ToArray(), Array.Empty<int>()));
	}
}
