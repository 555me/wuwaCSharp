using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerRoleSelectPanel : UiPanelBase
{
	public Action<int>? OnRoleSelect;

	private GenericScrollViewNew<WheelTowerRoleGridItem, RoleDataWithBranch>? RoleScroll;

	private FilterSortEntrance<RoleDataBase>? FilterSortEntrance;

	private int FirstRoleId;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		RoleScroll = new GenericScrollViewNew<WheelTowerRoleGridItem, RoleDataWithBranch>(GetScrollViewWithScrollbar(0), CreateWheelTowerRoleGridItem);
		FilterSortEntrance = new FilterSortEntrance<RoleDataBase>(GetItem(1), UpdateRoleList);
	}

	protected override void OnBeforeDestroy()
	{
		FilterSortEntrance?.Destroy();
		FilterSortEntrance = null;
	}

	public void Refresh()
	{
		List<RoleDataBase> list = new List<RoleDataBase>();
		foreach (int roleId in RoleModel.Instance.GetRoleIdList())
		{
			list.Add(RoleModel.Instance.GetRoleDataById(roleId));
		}
		FilterSortEntrance?.UpdateData(EFilterSortGroupId.EditFormation, list);
	}

	public int GetFirstRoleId()
	{
		return FirstRoleId;
	}

	public void OnlyRefreshScroll()
	{
		RoleScroll?.GetGenericLayout()?.RefreshWithoutDataSync();
	}

	public void RefreshRoleSkillBranch(int roleId)
	{
		IReadOnlyList<RoleDataWithBranch> readOnlyList = RoleScroll?.GetGenericLayout()?.GetDatas();
		if (readOnlyList == null)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			if (readOnlyList[i].RoleId == roleId)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			RoleDataWithBranch roleDataWithBranch = readOnlyList[num];
			int num2 = (roleDataWithBranch.SkillBranchId = RoleModel.Instance.GetRoleSkillBranchIdInCurrentGamePlay(roleDataWithBranch.RoleId));
			roleDataWithBranch.SkillBranchIndex = ((roleDataWithBranch.RoleId > 0 && num2 > 0) ? RoleModel.Instance.GetRoleBranchIndexById(roleDataWithBranch.RoleId, num2) : (-1));
			RoleScroll?.GetScrollItemByIndex(num)?.Refresh(roleDataWithBranch, isSelected: false, num);
		}
	}

	private WheelTowerRoleGridItem CreateWheelTowerRoleGridItem()
	{
		WheelTowerRoleGridItem wheelTowerRoleGridItem = new WheelTowerRoleGridItem();
		wheelTowerRoleGridItem.SetToggleClickCallback(OnToggleClick);
		return wheelTowerRoleGridItem;
	}

	private void OnToggleClick(int roleId)
	{
		OnRoleSelect?.Invoke(roleId);
		OnlyRefreshScroll();
	}

	private void UpdateRoleList(List<RoleDataBase> list, bool isShowText, EFilterSortType sortType)
	{
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		List<int> list2 = new List<int>();
		Dictionary<int, int> tmpSelectedRoleMap = WheelTowerModel.Instance.TmpSelectedRoleMap;
		for (int i = 0; i < WheelTowerModel.Instance.GetTeamMaxRoleCount(); i++)
		{
			if (tmpSelectedRoleMap.TryGetValue(i, out var value) && value != 0)
			{
				list2.Add(value);
			}
		}
		List<int> list3 = new List<int>();
		List<int> list4 = new List<int>();
		foreach (RoleDataBase item in list)
		{
			if (list2.Contains(item.GetRoleId()))
			{
				continue;
			}
			if (WheelTowerModel.Instance.IsRoleBurned(item.GetRoleId()))
			{
				list4.Add(item.GetRoleId());
				continue;
			}
			if (WheelTowerModel.Instance.IsRoleInAssistanceBurnDraft(item.GetRoleId()))
			{
				list3.Add(item.GetRoleId());
				continue;
			}
			int roleEnergy = WheelTowerModel.Instance.SelectedEnergyInfo.GetRoleEnergy(item.GetRoleId());
			if (roleEnergy >= 0)
			{
				if (roleEnergy == 0)
				{
					list3.Add(item.GetRoleId());
				}
				else
				{
					list2.Add(item.GetRoleId());
				}
			}
		}
		list2.AddRange(list3);
		list2.AddRange(list4);
		bool flag = list2.Count > 0;
		GenericScrollViewNew<WheelTowerRoleGridItem, RoleDataWithBranch>? roleScroll = RoleScroll;
		if (roleScroll != null)
		{
			Nullable contentItem = roleScroll.ContentItem;
			if (contentItem.HasValue)
			{
				UUIItem val = contentItem.GetValueOrDefault().Get();
				if (val != null)
				{
					val.SetUIActive(flag);
				}
			}
		}
		if (!flag)
		{
			return;
		}
		List<RoleDataWithBranch> list5 = new List<RoleDataWithBranch>();
		foreach (int item2 in list2)
		{
			list5.Add(new RoleDataWithBranch(item2, RoleModel.Instance.GetRoleSkillBranchIdInCurrentGamePlay(item2)));
		}
		FirstRoleId = list5[0].RoleId;
		RoleScroll?.RefreshByData(list5);
	}
}
