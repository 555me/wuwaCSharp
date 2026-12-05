using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BabelTowerRoleSelectPanel : UiPanelBase
{
	private class EComp
	{
		public const int RoleScrollView = 0;

		public const int SortFilter = 1;
	}

	private const int MAX_SELECT_ROLE_COUNT = 3;

	public Action<RoleDataBase, bool>? OnRoleSelect;

	public Action? OnMaxSelectReached;

	private MultiTemplateScrollView? RoleMultiTemplateScrollView;

	private FilterSortEntrance<RoleDataBase>? FilterSortEntrance;

	private List<RoleDataBase> RoleList = new List<RoleDataBase>();

	private List<IMultiTemplateGridData> DataList = new List<IMultiTemplateGridData>();

	public readonly HashSet<int> SelectedConfigIds = new HashSet<int>();

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIMultiTemplateScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		RoleMultiTemplateScrollView = new MultiTemplateScrollView(GetMultiTemplateScrollViewComponent(0));
		UUIItem item = GetItem(1);
		FilterSortEntrance = new FilterSortEntrance<RoleDataBase>(item, OnFilterSort);
	}

	protected override void OnBeforeDestroy()
	{
		FilterSortEntrance?.Destroy();
		FilterSortEntrance = null;
	}

	public void Refresh(List<RoleDataBase> roleList)
	{
		RoleList = roleList;
		FilterSortEntrance?.UpdateData(EFilterSortGroupId.ShipTower, RoleList);
		RefreshScroll();
	}

	public void RefreshWithSelectedState(List<RoleDataBase> roleList)
	{
		RoleList = roleList;
		FilterSortEntrance?.UpdateData(EFilterSortGroupId.ShipTower, RoleList);
		RefreshScroll();
	}

	private void OnFilterSort(List<RoleDataBase> dataList, bool isOutSideChange, EFilterSortType operationType)
	{
		List<RoleDataBase> list = (RoleList = dataList);
		if (operationType == EFilterSortType.Filter)
		{
			HashSet<int> hashSet = new HashSet<int>();
			for (int i = 0; i < list.Count; i++)
			{
				hashSet.Add(list[i].GetDataId());
			}
			int[] array = new int[SelectedConfigIds.Count];
			SelectedConfigIds.CopyTo(array);
			int[] array2 = array;
			foreach (int item in array2)
			{
				if (!hashSet.Contains(item))
				{
					SelectedConfigIds.Remove(item);
				}
			}
		}
		RefreshScroll();
	}

	private void RefreshScroll()
	{
		DataList = BuildDataList();
		MultiTemplateScrollViewRefreshContext multiTemplateScrollViewRefreshContext = new MultiTemplateScrollViewRefreshContext(DataList);
		multiTemplateScrollViewRefreshContext.ScrollToGridIndex = 0;
		multiTemplateScrollViewRefreshContext.PlayGridAnim = true;
		RoleMultiTemplateScrollView?.RefreshByData(multiTemplateScrollViewRefreshContext);
	}

	public List<RoleDataBase> GetTrialRoleList()
	{
		List<RoleDataBase> list = new List<RoleDataBase>();
		for (int i = 0; i < RoleList.Count; i++)
		{
			if (RoleList[i].IsTrialRole())
			{
				list.Add(RoleList[i]);
			}
		}
		return list;
	}

	public RoleDataBase? FindRoleDataById(int configId)
	{
		return RoleList.Find((RoleDataBase r) => r.GetDataId() == configId);
	}

	private List<IMultiTemplateGridData> BuildDataList()
	{
		List<IMultiTemplateGridData> list = new List<IMultiTemplateGridData>();
		List<RoleDataBase> list2 = new List<RoleDataBase>();
		for (int i = 0; i < RoleList.Count; i++)
		{
			if (RoleList[i].IsTrialRole())
			{
				list2.Add(RoleList[i]);
			}
		}
		List<RoleDataBase> list3 = new List<RoleDataBase>();
		for (int j = 0; j < RoleList.Count; j++)
		{
			if (!RoleList[j].IsTrialRole())
			{
				list3.Add(RoleList[j]);
			}
		}
		if (list2.Count > 0)
		{
			RoleGroupTitleData roleGroupTitleData = new RoleGroupTitleData();
			roleGroupTitleData.Data = new RoleGroupTitleData_Data
			{
				TitleTextId = "Morale_32_Role_TempRole_Title",
				TitleParam = list2.Count.ToString(),
				IsEmpty = false
			};
			list.Add(roleGroupTitleData);
			foreach (RoleDataBase item in list2)
			{
				RoleListData roleListData = new RoleListData();
				roleListData.Data = new BabelTowerRoleListItemData
				{
					RoleData = item,
					OwnerPanel = this
				};
				list.Add(roleListData);
			}
		}
		if (list3.Count > 0)
		{
			RoleGroupTitleData roleGroupTitleData2 = new RoleGroupTitleData();
			roleGroupTitleData2.Data = new RoleGroupTitleData_Data
			{
				TitleTextId = "Morale_32_Role_MyRole_Title",
				TitleParam = list3.Count.ToString(),
				IsEmpty = false
			};
			list.Add(roleGroupTitleData2);
			foreach (RoleDataBase item2 in list3)
			{
				RoleListData roleListData2 = new RoleListData();
				roleListData2.Data = new BabelTowerRoleListItemData
				{
					RoleData = item2,
					OwnerPanel = this
				};
				list.Add(roleListData2);
			}
		}
		return list;
	}

	public void RefreshRole(int roleId)
	{
		if (RoleList.FindIndex((RoleDataBase r) => r.GetDataId() == roleId) >= 0)
		{
			RefreshRoleGridProxy(roleId);
		}
	}

	public int GetGridIndexByRoleId(int roleId)
	{
		for (int i = 0; i < DataList.Count; i++)
		{
			IMultiTemplateGridData multiTemplateGridData = DataList[i];
			if (multiTemplateGridData.GetTemplateIndex() == 1)
			{
				BabelTowerRoleListItemData data = ((RoleListData)multiTemplateGridData).Data;
				if (data != null && data.RoleData?.GetDataId() == roleId)
				{
					return i;
				}
			}
		}
		return -1;
	}

	public void RefreshRoleGridProxy(int roleId)
	{
		int gridIndexByRoleId = GetGridIndexByRoleId(roleId);
		if (gridIndexByRoleId >= 0)
		{
			RoleMultiTemplateScrollView?.RefreshProxyByData(gridIndexByRoleId, DataList[gridIndexByRoleId]);
		}
	}

	public void RefreshSelectedRoleGridProxies()
	{
		HashSet<int> selectedRoleSet = RoleSelectModel.Instance.SelectedRoleSet;
		for (int i = 0; i < DataList.Count; i++)
		{
			IMultiTemplateGridData multiTemplateGridData = DataList[i];
			if (multiTemplateGridData.GetTemplateIndex() == 1)
			{
				RoleListData roleListData = (RoleListData)multiTemplateGridData;
				if (roleListData.Data?.RoleData != null && selectedRoleSet.Contains(roleListData.Data.RoleData.GetDataId()))
				{
					RoleMultiTemplateScrollView?.RefreshProxyByData(i, multiTemplateGridData);
				}
			}
		}
	}
}
