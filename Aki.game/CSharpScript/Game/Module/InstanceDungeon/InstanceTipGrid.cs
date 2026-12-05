using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceTipGrid : GridProxyAbstract<IInstanceTipGridData>
{
	public static class EChildCom
	{
		public const int UiTextInstanceTitle = 0;

		public const int UiItemContainer = 1;

		public const int UiItemItem = 2;

		public const int BtnPreView = 3;

		public const int DoubleLabel = 4;
	}

	private int InstanceId;

	private bool IsDouble;

	private List<TItem>? RewardItemList;

	private readonly bool IsShowDetail = true;

	private bool IsShowReward;

	private readonly List<CommonItemSmallItemGrid> ItemGridList = new List<CommonItemSmallItemGrid>();

	public void Initialize(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeDestroy()
	{
		foreach (CommonItemSmallItemGrid itemGrid in ItemGridList)
		{
			itemGrid.Destroy();
		}
		ItemGridList.Clear();
	}

	public override void Refresh(IInstanceTipGridData gridData, bool isSelected, int gridIndex)
	{
		InstanceId = gridData.InstanceId;
		IsDouble = gridData.IsDouble;
		UpdateRewardPreview();
		UpdateButtonState();
		UpdateRewardText();
	}

	public void ClearGrid()
	{
		foreach (CommonItemSmallItemGrid itemGrid in ItemGridList)
		{
			itemGrid.Destroy();
		}
		ItemGridList.Clear();
	}

	private void UpdateRewardPreview()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = InstanceDungeonConfig.Instance?.GetConfig(InstanceId);
		if (!val.HasValue)
		{
			return;
		}
		List<int> list = new List<int>();
		InstanceDungeon value = val.Value;
		list.AddRange(value.GetCustomTypesBytes());
		ActivityDoubleRewardData activityDoubleRewardData = ActivityDoubleRewardController.Instance?.GetDungeonUpActivity(list);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(activityDoubleRewardData != null || IsDouble);
		}
		int? instanceRewardId = InstanceDungeonConfig.Instance.GetInstanceRewardId(InstanceId);
		RewardItemList = ExchangeRewardConfig.Instance.GetExchangeRewardPreviewRewardList(instanceRewardId.GetValueOrDefault());
		IsShowReward = RewardItemList != null && RewardItemList.Count > 0;
		UUIItem? item2 = GetItem(2);
		AActor actor = ((item2 != null) ? ((UActorComponent)item2).GetOwner() : null);
		UUIItem item3 = GetItem(1);
		int num = 0;
		ExchangeRewardModel instance = ExchangeRewardModel.Instance;
		bool receivedVisible = (instance != null && instance.IsFinishInstance(InstanceId)) || (ExchangeRewardModel.Instance?.IsFinishInstanceCompatible(InstanceId) ?? false);
		if (RewardItemList != null)
		{
			foreach (TItem rewardItem in RewardItemList)
			{
				CommonItemSmallItemGrid commonItemSmallItemGrid;
				if (num < ItemGridList.Count)
				{
					commonItemSmallItemGrid = ItemGridList[num];
				}
				else
				{
					commonItemSmallItemGrid = new CommonItemSmallItemGrid();
					AActor val2 = LguiUtil.Instance.DuplicateActor(actor, (USceneComponent?)(object)item3);
					if (val2 != null)
					{
						commonItemSmallItemGrid.Initialize(val2);
						ItemGridList.Add(commonItemSmallItemGrid);
					}
				}
				num++;
				commonItemSmallItemGrid.Refresh(rewardItem);
				commonItemSmallItemGrid.SetReceivedVisible(receivedVisible);
				commonItemSmallItemGrid.SetActive(visibility: true);
			}
		}
		for (int i = num; i < ItemGridList.Count; i++)
		{
			ItemGridList[i].SetActive(visibility: false);
		}
		UUIItem? item4 = GetItem(2);
		if (item4 != null)
		{
			item4.SetUIActive(false);
		}
	}

	private void UpdateButtonState()
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(IsShowReward && IsShowDetail);
		}
	}

	private void UpdateRewardText()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(InstanceId);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			if (value.InstSubType == 11)
			{
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(0);
				value = config.Value;
				instance.SetLocalTextNew(text, value.MapName);
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(0), "Text_ProbReward_Text");
			}
		}
	}
}
