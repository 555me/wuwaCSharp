using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class GachaAccumulateStageCyclicPanel : UiPanelBase
{
	private const string ReceivedCheckColor = "eae4ab";

	private CommonItemSmallItemGrid? ItemGrid;

	private int AccumulateId;

	private int RewardId;

	private bool ShowReceivable;

	private bool ShowReceived;

	protected override void OnRegisterComponent()
	{
		int num = 10;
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
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ItemGrid = new CommonItemSmallItemGrid();
		ItemGrid.CreateThenShowByActor(((UActorComponent)GetItem(1)).GetOwner());
		ItemGrid.SetAllowClickBack(isAllow: false);
		ItemGrid.ShowReceivableCallBack = (TItem _) => ShowReceivable;
		ItemGrid.ShowReceivedCallBack = (TItem _) => ShowReceived;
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

	public void Refresh(int accumulateId, GachaAccumulateRewardData reward, GachaAccumulateData accumulateData)
	{
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		AccumulateId = accumulateId;
		RewardId = reward.Id;
		int curGachaNum = accumulateData.CurGachaNum;
		int cyclicBaseGachaNum = accumulateData.GetCyclicBaseGachaNum();
		int cyclicPendingClaimCount = reward.GetCyclicPendingClaimCount(curGachaNum, cyclicBaseGachaNum);
		bool flag = accumulateData.IsCyclicExhausted(reward);
		bool flag2 = curGachaNum >= cyclicBaseGachaNum;
		bool flag3 = !flag2;
		bool flag4 = flag2 & flag;
		bool flag5 = flag2 && !flag && cyclicPendingClaimCount > 0;
		bool uIActive = flag2 && !flag && cyclicPendingClaimCount == 0;
		ShowReceivable = flag5;
		ShowReceived = flag4;
		RewardItemData rewardItemData = reward.GetRewardItemList()[0];
		ItemGrid.Refresh(new TItem
		{
			ItemData = new InventoryDefine.GetItemData(rewardItemData.ConfigId, 0),
			Count = rewardItemData.Count
		});
		if (flag4)
		{
			ItemGrid.SetReceivedColor("eae4ab");
		}
		int gachaNum = reward.GachaNum;
		int num;
		if (reward.CycleCount == -1)
		{
			num = curGachaNum - cyclicBaseGachaNum - reward.CycleRewardedTimes * gachaNum;
		}
		else if (flag)
		{
			num = gachaNum;
		}
		else
		{
			num = curGachaNum - cyclicBaseGachaNum;
			int num2 = reward.CycleCount * gachaNum;
			if (num > num2)
			{
				num = num2;
			}
		}
		if (num < 0)
		{
			num = 0;
		}
		GetText(3).SetText(num.ToString(), true);
		GetText(4).SetText($"/{gachaNum}", true);
		GetItem(8).SetUIActive(flag3);
		GetItem(7).SetUIActive(flag4);
		GetItem(6).SetUIActive(flag5);
		GetItem(5).SetUIActive(uIActive);
		GetItem(2).SetUIActive(!flag3);
		UUIText text = GetText(9);
		bool flag6 = flag5;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag6, ref val);
		ItemGrid.SetRedDotNumCount(flag5 ? new int?(cyclicPendingClaimCount) : ((int?)null));
		((UUISelectableComponent)GetExtendToggle(0)).SetSelfInteractive(!flag3);
		UUIExtendToggle itemGridExtendToggle = ItemGrid.GetItemGridExtendToggle();
		if (itemGridExtendToggle != null)
		{
			((UUISelectableComponent)itemGridExtendToggle).SetSelfInteractive(!flag3);
		}
	}

	private void OnToggleStateChange(EToggleState _)
	{
		OnClickPanel();
	}

	private void OnClickPanel()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		GachaAccumulateData accumulateData = GachaAccumulateModel.Instance.GetAccumulateData(AccumulateId);
		if (accumulateData == null)
		{
			return;
		}
		GachaAccumulateRewardData gachaAccumulateRewardData = accumulateData.GroupData.RewardInfos.Find((GachaAccumulateRewardData reward) => reward.Id == RewardId);
		if (gachaAccumulateRewardData != null)
		{
			if (gachaAccumulateRewardData.GetCyclicPendingClaimCount(accumulateData.CurGachaNum, accumulateData.GetCyclicBaseGachaNum()) <= 0)
			{
				ItemController.Instance.OpenItemTipsByItemId(gachaAccumulateRewardData.GetRewardItemList()[0].ConfigId);
				return;
			}
			List<int> list = accumulateData.CollectAllClaimableRewardIds();
			UniTaskExtensions.Forget<bool>(GachaAccumulateController.Instance.ClaimAccumulateRewardAsync(AccumulateId, list.ToArray(), Array.Empty<int>()));
		}
	}
}
