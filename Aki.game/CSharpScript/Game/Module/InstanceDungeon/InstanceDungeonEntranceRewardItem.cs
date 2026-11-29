using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceDungeonEntranceRewardItem : UiPanelBase
{
	private enum EChildType
	{
		LoopScrollReward,
		BtnReward,
		RewardText,
		DoubleTip,
		DoubleTipTxt,
		DoubleIcon,
		RewardDesText,
		DoubleTitleText
	}

	private IInstanceDungeonEntranceRewardItem? ItemDataHandle;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardLoopScroll;

	private bool CanExchangeReward = true;

	private int FirstRewardLength;

	private int ExchangeRewardLength;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickBtnReward));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RewardLoopScroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(0), CreateRewardGrid);
		if (ItemDataHandle != null)
		{
			RefreshItem(ItemDataHandle.InstanceId);
		}
	}

	protected override void OnBeforeDestroy()
	{
		RewardLoopScroll = null;
	}

	public void RefreshItem(int instanceId)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		if (InAsyncLoading())
		{
			ItemDataHandle = new IInstanceDungeonEntranceRewardItem
			{
				InstanceId = instanceId
			};
			return;
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		(List<TItem>, bool) instanceDungeonReward = InstanceDungeonEntranceModel.Instance.GetInstanceDungeonReward(instanceId);
		ExchangeRewardConfig instance = ExchangeRewardConfig.Instance;
		int? id;
		InstanceDungeon valueOrDefault;
		if (!config.HasValue)
		{
			id = null;
		}
		else
		{
			valueOrDefault = config.GetValueOrDefault();
			id = valueOrDefault.RewardId;
		}
		Nullable exchangeRewardConfig = instance.GetExchangeRewardConfig(id);
		object obj;
		if (!exchangeRewardConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			ExchangeReward valueOrDefault2 = exchangeRewardConfig.GetValueOrDefault();
			obj = valueOrDefault2.RewardId();
		}
		SetRewardBtnActive((((Dictionary<int, int>)obj)?.Count ?? 0) > 1);
		bool? flag = ExchangeRewardModel.Instance?.IsFinishInstance(instanceId);
		int num;
		if (flag != true)
		{
			ExchangeRewardConfig instance2 = ExchangeRewardConfig.Instance;
			int exchangeId;
			if (!config.HasValue)
			{
				exchangeId = 0;
			}
			else
			{
				valueOrDefault = config.GetValueOrDefault();
				exchangeId = valueOrDefault.FirstRewardId;
			}
			num = instance2.GetExchangeRewardPreviewRewardList(exchangeId)?.Count ?? 0;
		}
		else
		{
			num = 0;
		}
		int firstRewardLength = num;
		ExchangeRewardConfig instance3 = ExchangeRewardConfig.Instance;
		int exchangeId2;
		if (!config.HasValue)
		{
			exchangeId2 = 0;
		}
		else
		{
			valueOrDefault = config.GetValueOrDefault();
			exchangeId2 = valueOrDefault.ExchangeRewardId;
		}
		int exchangeRewardLength = instance3.GetExchangeRewardPreviewRewardList(exchangeId2)?.Count ?? 0;
		SetFirstRewardLength(firstRewardLength);
		SetExchangeRewardLength(exchangeRewardLength);
		int? instanceFirstRewardId = InstanceDungeonConfig.Instance.GetInstanceFirstRewardId(instanceId);
		RefreshRewardText(flag != true && instanceFirstRewardId != 0);
		RefreshReward(instanceDungeonReward.Item1, instanceDungeonReward.Item2 || ExchangeRewardModel.Instance.IsFinishInstanceCompatible(instanceId));
		SetDoubleReward(instanceId);
	}

	public void RefreshReward(List<TItem> dataList, bool isFinishInstance)
	{
		CanExchangeReward = !isFinishInstance;
		RewardLoopScroll.RefreshByData(dataList, () =>
		{
			List<CommonItemSmallItemGrid> list = RewardLoopScroll?.GetScrollItemList();
			int num = list?.Count ?? 0;
			for (int i = 0; i < num; i++)
			{
				CommonItemSmallItemGrid commonItemSmallItemGrid = list[i];
				commonItemSmallItemGrid.SetReceivedVisible(!CanExchangeReward);
				commonItemSmallItemGrid.SetFirstRewardVisible(i < FirstRewardLength);
				commonItemSmallItemGrid.SetExchangeRewardVisible(i >= FirstRewardLength && i < FirstRewardLength + ExchangeRewardLength);
			}
		});
	}

	public void RefreshRewardText(bool? isFirstGet)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "Text_RewardPreview_Text");
	}

	private CommonItemSmallItemGrid CreateRewardGrid()
	{
		return new CommonItemSmallItemGrid();
	}

	private void OnClickBtnReward()
	{
		UiManager.Instance.OpenView(EUiViewName.InstanceDungeonReward);
	}

	public void SetRewardBtnActive(bool isActive)
	{
		AActor owner = ((UActorComponent)GetButton(1)).GetOwner();
		((AUIBaseActor)((owner is AUIBaseActor) ? owner : null)).GetUIItem().SetUIActive(isActive);
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(isActive);
		}
	}

	public void SetDoubleReward(int instanceId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		ActivityDoubleRewardController instance = ActivityDoubleRewardController.Instance;
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.GetCustomTypesArray();
		}
		if (obj == null)
		{
			obj = Array.Empty<int>();
		}
		ActivityDoubleRewardData dungeonUpActivity = instance.GetDungeonUpActivity((IList<int>)obj);
		bool flag = dungeonUpActivity != null && dungeonUpActivity.LeftUpCount > 0;
		(bool, int, int, string, string) dungeonDoubleDropTuple = ActivityRegressModel.Instance.GetDungeonDoubleDropTuple(instanceId);
		bool item = dungeonDoubleDropTuple.Item1;
		int item2 = dungeonDoubleDropTuple.Item2;
		int item3 = dungeonDoubleDropTuple.Item3;
		string item4 = dungeonDoubleDropTuple.Item4;
		string item5 = dungeonDoubleDropTuple.Item5;
		bool uIActive = item | flag;
		GetItem(3).SetUIActive(uIActive);
		GetItem(5).SetUIActive(uIActive);
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(7), "Double_reward_tips_02");
			(string, int, int) numTxtAndParam = dungeonUpActivity.GetNumTxtAndParam();
			LguiUtil.Instance.SetLocalTextNew(GetText(4), numTxtAndParam.Item1, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { numTxtAndParam.Item2, numTxtAndParam.Item3 }));
		}
		if (item)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(7), item5);
			LguiUtil.Instance.SetLocalTextNew(GetText(4), item4, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { item2, item3 }));
		}
	}

	public void SetFirstRewardLength(int length)
	{
		FirstRewardLength = length;
	}

	public void SetExchangeRewardLength(int length)
	{
		ExchangeRewardLength = length;
	}
}
