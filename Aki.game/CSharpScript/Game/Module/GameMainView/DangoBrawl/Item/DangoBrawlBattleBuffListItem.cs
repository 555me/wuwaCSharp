using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.GameMainView.DangoBrawl.Item;

public class DangoBrawlBattleBuffListItem : UiPanelBase
{
	private enum EComp
	{
		BtnBuffDetail,
		BuffLayout,
		BuffItem
	}

	private readonly EDangoBrawlBuffType TargetBuffType;

	public Action<EDangoBrawlBuffType, int>? OnOpenDetailView;

	private const int FIXED_SHOW_BUFF_NUM = 5;

	private GenericLayout<DangoBrawlBattleBuffItem, DangoBrawlBattleBuffItemData>? BuffLayout;

	private List<DangoBrawlBattleBuffItemData> LayoutBuffDataList = new List<DangoBrawlBattleBuffItemData>();

	private List<DangoBrawlBattleBuffItemData> CurExistBuffDataList = new List<DangoBrawlBattleBuffItemData>();

	private readonly List<int> FixedShowIds = new List<int>();

	public DangoBrawlBattleBuffListItem(EDangoBrawlBuffType buffType)
	{
		TargetBuffType = buffType;
	}

	private List<DangoBrawlBattleBuffItemData> GetDefaultBuffItemDataList()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<DangoBrawlBuff> buffConfigList = DangoBrawlConfig.Instance.GetBuffConfigList();
		List<DangoBrawlBattleBuffItemData> list = new List<DangoBrawlBattleBuffItemData>();
		foreach (DangoBrawlBuff item in buffConfigList)
		{
			DangoBrawlBuff current = item;
			if (current.BuffType == (int)TargetBuffType)
			{
				list.Add(new DangoBrawlBattleBuffItemData
				{
					ConfigId = current.Id,
					SortIndex = current.SortIndex,
					FloorValue = 0,
					IsActivate = false
				});
			}
		}
		list.Sort((DangoBrawlBattleBuffItemData a, DangoBrawlBattleBuffItemData b) => a.SortIndex - b.SortIndex);
		List<DangoBrawlBattleBuffItemData> list2 = new List<DangoBrawlBattleBuffItemData>();
		int num = Math.Min(list.Count, 5);
		for (int num2 = 0; num2 < num; num2++)
		{
			DangoBrawlBattleBuffItemData dangoBrawlBattleBuffItemData = list[num2];
			FixedShowIds.Add(dangoBrawlBattleBuffItemData.ConfigId);
			list2.Add(dangoBrawlBattleBuffItemData);
		}
		return list2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtnBuffDetail));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		LayoutBuffDataList = GetDefaultBuffItemDataList();
		BuffLayout = new GenericLayout<DangoBrawlBattleBuffItem, DangoBrawlBattleBuffItemData>((UUILayoutBase)(object)GetHorizontalLayout(1), CreateBuffItem);
		BuffLayout.RefreshByData(LayoutBuffDataList);
	}

	private DangoBrawlBattleBuffItem CreateBuffItem()
	{
		return new DangoBrawlBattleBuffItem
		{
			OnClickBuff = OnClickOneBuff
		};
	}

	private bool IsFixedShowBuffId(int configId)
	{
		return FixedShowIds.Contains(configId);
	}

	public void RestoreFromSnapshot(List<BuffInfo> buffs)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		CurExistBuffDataList.Clear();
		foreach (DangoBrawlBattleBuffItemData layoutBuffData in LayoutBuffDataList)
		{
			layoutBuffData.IsActivate = false;
			layoutBuffData.FloorValue = 0;
			layoutBuffData.Operation = null;
		}
		foreach (BuffInfo buff in buffs)
		{
			Nullable buffConfigById = DangoBrawlConfig.Instance.GetBuffConfigById(buff.BuffConfigId);
			if (!buffConfigById.HasValue)
			{
				continue;
			}
			DangoBrawlBuff value = buffConfigById.Value;
			if (value.BuffType == (int)TargetBuffType)
			{
				DangoBrawlBattleBuffItemData dangoBrawlBattleBuffItemData = CurExistBuffDataList.Find((DangoBrawlBattleBuffItemData data) => data.ConfigId == buff.BuffConfigId);
				if (dangoBrawlBattleBuffItemData != null)
				{
					dangoBrawlBattleBuffItemData.FloorValue = buff.Stack;
				}
				else
				{
					List<DangoBrawlBattleBuffItemData> curExistBuffDataList = CurExistBuffDataList;
					DangoBrawlBattleBuffItemData dangoBrawlBattleBuffItemData2 = new DangoBrawlBattleBuffItemData
					{
						ConfigId = buff.BuffConfigId
					};
					value = buffConfigById.Value;
					dangoBrawlBattleBuffItemData2.SortIndex = value.SortIndex;
					dangoBrawlBattleBuffItemData2.FloorValue = buff.Stack;
					dangoBrawlBattleBuffItemData2.IsActivate = true;
					curExistBuffDataList.Add(dangoBrawlBattleBuffItemData2);
				}
				DangoBrawlBattleBuffItemData dangoBrawlBattleBuffItemData3 = LayoutBuffDataList.Find((DangoBrawlBattleBuffItemData data) => data.ConfigId == buff.BuffConfigId);
				if (dangoBrawlBattleBuffItemData3 != null)
				{
					dangoBrawlBattleBuffItemData3.IsActivate = true;
					dangoBrawlBattleBuffItemData3.FloorValue = buff.Stack;
				}
			}
		}
		BuffLayout?.RefreshByData(LayoutBuffDataList);
	}

	private void UpdateCurExistBuffDataList(BuffVisualDelta visualDelta)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		int buffConfigId = visualDelta.BuffConfigId;
		Nullable buffConfigById = DangoBrawlConfig.Instance.GetBuffConfigById(buffConfigId);
		DangoBrawlBattleBuffItemData dangoBrawlBattleBuffItemData = CurExistBuffDataList.Find((DangoBrawlBattleBuffItemData data) => data.ConfigId == buffConfigId);
		switch (visualDelta.Op)
		{
		case EDangoBrawlBuffVisualOp.Add:
		case EDangoBrawlBuffVisualOp.StackChange:
		{
			if (dangoBrawlBattleBuffItemData != null)
			{
				dangoBrawlBattleBuffItemData.FloorValue = visualDelta.NewStack;
				dangoBrawlBattleBuffItemData.IsActivate = true;
				break;
			}
			List<DangoBrawlBattleBuffItemData> curExistBuffDataList = CurExistBuffDataList;
			DangoBrawlBattleBuffItemData dangoBrawlBattleBuffItemData2 = new DangoBrawlBattleBuffItemData
			{
				ConfigId = buffConfigId
			};
			int sortIndex;
			if (!buffConfigById.HasValue)
			{
				sortIndex = 0;
			}
			else
			{
				DangoBrawlBuff valueOrDefault = buffConfigById.GetValueOrDefault();
				sortIndex = valueOrDefault.SortIndex;
			}
			dangoBrawlBattleBuffItemData2.SortIndex = sortIndex;
			dangoBrawlBattleBuffItemData2.FloorValue = visualDelta.NewStack;
			dangoBrawlBattleBuffItemData2.IsActivate = true;
			curExistBuffDataList.Add(dangoBrawlBattleBuffItemData2);
			break;
		}
		case EDangoBrawlBuffVisualOp.Remove:
			if (dangoBrawlBattleBuffItemData != null)
			{
				CurExistBuffDataList.Remove(dangoBrawlBattleBuffItemData);
			}
			break;
		}
	}

	private void RefreshFixedLayoutBuffItem(DangoBrawlBattleBuffItemData layoutData, BuffVisualDelta visualDelta)
	{
		layoutData.Operation = visualDelta.Op;
		switch (visualDelta.Op)
		{
		case EDangoBrawlBuffVisualOp.Add:
		case EDangoBrawlBuffVisualOp.StackChange:
			layoutData.IsActivate = true;
			layoutData.FloorValue = visualDelta.NewStack;
			break;
		case EDangoBrawlBuffVisualOp.Remove:
			layoutData.IsActivate = false;
			layoutData.FloorValue = 0;
			break;
		}
		BuffLayout?.RefreshGridProxyByKey(layoutData.ConfigId);
	}

	public void Refresh(BuffVisualDelta visualDelta)
	{
		UpdateCurExistBuffDataList(visualDelta);
		int buffConfigId = visualDelta.BuffConfigId;
		if (IsFixedShowBuffId(buffConfigId))
		{
			DangoBrawlBattleBuffItemData dangoBrawlBattleBuffItemData = LayoutBuffDataList.Find((DangoBrawlBattleBuffItemData itemData) => buffConfigId == itemData.ConfigId);
			if (dangoBrawlBattleBuffItemData != null)
			{
				RefreshFixedLayoutBuffItem(dangoBrawlBattleBuffItemData, visualDelta);
			}
		}
	}

	public List<DangoBrawlBattleBuffDetailItemData> BuildBuffDetailDataList(int selectId = 0)
	{
		List<DangoBrawlBattleBuffDetailItemData> list = new List<DangoBrawlBattleBuffDetailItemData>();
		foreach (DangoBrawlBattleBuffItemData curExistBuffData in CurExistBuffDataList)
		{
			list.Add(new DangoBrawlBattleBuffDetailItemData
			{
				BaseData = curExistBuffData,
				IsSelected = (selectId == curExistBuffData.ConfigId)
			});
		}
		return list;
	}

	private void OnClickBtnBuffDetail()
	{
		OnOpenDetailView?.Invoke(TargetBuffType, 0);
	}

	private void OnClickOneBuff(int configId)
	{
		OnOpenDetailView?.Invoke(TargetBuffType, configId);
	}
}
