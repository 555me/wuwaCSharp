using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class TimePointRewardItem : GridProxyAbstract<TimePointRewardData>
{
	private class EComponents
	{
		public const int Button = 0;

		public const int ItemGrid = 1;

		public const int TxtDate = 2;

		public const int ItemCanReceive = 3;

		public const int TxtState = 4;

		public const int SpriteIndex = 5;
	}

	private TimePointRewardData? Data;

	private SmallItemGrid? RewardItemGrid;

	private TItem? RewardItem;

	public Action<int>? OnClickToGet;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RewardItemGrid = new SmallItemGrid();
		RewardItemGrid.Initialize(((UActorComponent)GetItem(1)).GetOwner());
		RewardItemGrid.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		RewardItemGrid.BindOnExtendToggleClicked(OnClickedGrid);
	}

	public override void Refresh(TimePointRewardData data, bool isSelected, int gridIndex)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable timePointRewardById = ActivityTimePointRewardConfig.Instance.GetTimePointRewardById(Data.Id);
		if (!timePointRewardById.HasValue)
		{
			return;
		}
		List<TItem> list = new List<TItem>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			TimePointRewardActivity value = timePointRewardById.Value;
			if (num2 >= value.RewardItemLength)
			{
				break;
			}
			value = timePointRewardById.Value;
			DicIntInt value2 = value.RewardItem(num).Value;
			TItem item = new TItem
			{
				ItemData = new InventoryDefine.GetItemData(value2.Key, 0),
				Count = value2.Value
			};
			list.Add(item);
			num++;
		}
		RewardItem = list[0];
		UUIItem item2 = GetItem(3);
		UUIText text = GetText(4);
		switch (data.RewardState)
		{
		case ETimePointRewardState.Lock:
			item2.SetUIActive(false);
			text.ShowTextNew("TimePointRewardActivity_RewardDesc01");
			SetTextStateChangeColor(useChangeColor: false);
			break;
		case ETimePointRewardState.UnlockAndUnClaimed:
			item2.SetUIActive(true);
			text.ShowTextNew("TimePointRewardActivity_RewardDesc02");
			SetTextStateChangeColor(useChangeColor: false);
			break;
		case ETimePointRewardState.UnlockAndClaimed:
			item2.SetUIActive(false);
			text.ShowTextNew("TimePointRewardActivity_RewardDesc03");
			SetTextStateChangeColor(useChangeColor: true);
			break;
		}
		SetIndex(gridIndex + 1);
		SetTime(Data.RewardTime);
		RefreshGrid();
	}

	private void RefreshGrid()
	{
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = Data,
			ItemConfigId = RewardItem.Value.ItemData.ItemId,
			BottomText = RewardItem.Value.Count.ToString()
		};
		RewardItemGrid.Apply(parameters);
		SmallItemGrid? rewardItemGrid = RewardItemGrid;
		TimePointRewardData? data = Data;
		rewardItemGrid.SetReceivableVisible(data != null && data.RewardState == ETimePointRewardState.UnlockAndUnClaimed);
		SmallItemGrid? rewardItemGrid2 = RewardItemGrid;
		TimePointRewardData? data2 = Data;
		rewardItemGrid2.SetLockVisible(data2 != null && data2.RewardState == ETimePointRewardState.Lock);
		SmallItemGrid? rewardItemGrid3 = RewardItemGrid;
		TimePointRewardData? data3 = Data;
		rewardItemGrid3.SetReceivedVisible(data3 != null && data3.RewardState == ETimePointRewardState.UnlockAndClaimed);
	}

	private void SetTime(double timeStamp)
	{
		DateTime dataFromTimeStamp = TimeUtil.Instance.GetDataFromTimeStamp(timeStamp * TimeUtil.Instance.Millisecond);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "TimePointRewardActivity_TimeDesc01", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { dataFromTimeStamp.Month, dataFromTimeStamp.Day }));
	}

	private void SetIndex(int index)
	{
		UUISprite spriteIndex = GetSprite(5);
		((UUIItem)spriteIndex).SetUIActive(false);
		string resourceId = $"SP_TimePointReward_Index0{index}";
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetSpriteByPath(resourcePath, spriteIndex, setSize: false, null, (bool _) =>
		{
			((UUIItem)spriteIndex).SetUIActive(true);
		});
	}

	private void SetTextStateChangeColor(bool useChangeColor)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(4);
		bool flag = useChangeColor;
		Nullable val = ((UUIItem)GetText(4)).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
	}

	private void OnClickedButton()
	{
		TimePointRewardData? data = Data;
		if (data != null && data.RewardState == ETimePointRewardState.UnlockAndUnClaimed)
		{
			OnClickToGet?.Invoke(Data.Id);
		}
	}

	private void OnClickedGrid(MediumItemGridExtendCallback callback)
	{
		TimePointRewardData? data = Data;
		if (data != null && data.RewardState == ETimePointRewardState.UnlockAndUnClaimed)
		{
			OnClickToGet?.Invoke(Data.Id);
		}
		else if (RewardItem.HasValue)
		{
			ItemController.Instance.OpenItemTipsByItemId(RewardItem.Value.ItemData.ItemId);
		}
	}
}
