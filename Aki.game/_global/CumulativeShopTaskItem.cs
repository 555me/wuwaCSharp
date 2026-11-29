using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class CumulativeShopTaskItem : GridProxyAbstract<int>
{
	private int TaskId;

	private int SkipId;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIButtonComponent)),
			(0, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIScrollViewWithScrollbarComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(OnClickGetBtn)),
			(0, new Action(OnClickGotoBtn))
		};
	}

	protected override void OnStart()
	{
		GetItem(8).SetUIActive(false);
		RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(6), CreatePropItem);
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		TaskId = data;
		Nullable cumulativeShopTaskConfig = CumulativeShopConfig.Instance.GetCumulativeShopTaskConfig(TaskId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(4);
		ConsumptiveTask value = cumulativeShopTaskConfig.Value;
		instance.SetLocalTextNew(text, value.DesString);
		value = cumulativeShopTaskConfig.Value;
		SkipId = value.SkipId;
		CumulativeShopData cumulativeShopData = CumulativeShopController.Instance.GetCumulativeShopData();
		ConsumptiveTaskInfo val = cumulativeShopData.TaskDataMap[TaskId];
		int current = val.Process.Current;
		int target = val.Process.Target;
		GetText(5).SetText(current + "/" + target, true);
		int currencyId = cumulativeShopData.CurrencyId;
		List<TItem> list = new List<TItem>();
		InventoryDefine.GetItemData itemData = new InventoryDefine.GetItemData(currencyId, 0);
		value = cumulativeShopTaskConfig.Value;
		list.Add(new TItem(itemData, value.RewardScore));
		List<TItem> data2 = list;
		RewardScrollView?.RefreshByData(data2);
		int waitReward = val.Reward.WaitReward;
		int rewarded = val.Reward.Rewarded;
		int maxReward = val.Reward.MaxReward;
		if (waitReward > 0)
		{
			GetItem(2).SetUIActive(false);
			GetItem(3).SetUIActive(false);
			((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(false);
			((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(true);
			GetItem(7).SetUIActive(true);
		}
		else if (maxReward > 0 && rewarded >= maxReward)
		{
			GetItem(2).SetUIActive(false);
			GetItem(3).SetUIActive(true);
			((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(false);
			((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(false);
			GetItem(7).SetUIActive(false);
		}
		else
		{
			value = cumulativeShopTaskConfig.Value;
			bool flag = value.SkipId > 0;
			GetItem(2).SetUIActive(!flag);
			GetItem(3).SetUIActive(false);
			((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(flag);
			((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(false);
			GetItem(7).SetUIActive(false);
		}
		value = cumulativeShopTaskConfig.Value;
		if (value.MaxFinishCount > 1)
		{
			GetItem(10).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(11), "LeiXiao_TaskNum", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { rewarded, maxReward }));
		}
		else
		{
			GetItem(10).SetUIActive(false);
		}
	}

	private CommonItemSmallItemGrid CreatePropItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private void OnClickGetBtn()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Nullable cumulativeShopTaskConfig = CumulativeShopConfig.Instance.GetCumulativeShopTaskConfig(TaskId);
		if (cumulativeShopTaskConfig.HasValue)
		{
			CumulativeShopController instance = CumulativeShopController.Instance;
			ConsumptiveTask value = cumulativeShopTaskConfig.Value;
			instance.ConsumptiveRewardRequest(value.TaskTab);
		}
	}

	private void OnClickGotoBtn()
	{
		if (SkipId > 0)
		{
			SkipTaskManager.RunByConfigId(SkipId);
		}
	}
}
