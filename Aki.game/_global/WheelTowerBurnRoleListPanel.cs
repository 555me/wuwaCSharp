using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerBurnRoleListPanel : UiPanelBase
{
	private GenericScrollViewNew<WheelTowerBurnRoleGrid, WheelTowerBurnRoleGridData>? RoleScroll;

	private FilterSortEntrance<RoleDataBase>? FilterSortEntrance;

	private WheelTowerBurnRoleSelectData? Data;

	private bool NeedGridAnimation;

	public Func<int, int>? GetSelectOrder { get; set; }

	public Action<WheelTowerBurnRoleGridData>? OnClickRole { get; set; }

	public int FirstRoleId { get; private set; }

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
		RoleScroll = new GenericScrollViewNew<WheelTowerBurnRoleGrid, WheelTowerBurnRoleGridData>(GetScrollViewWithScrollbar(0), CreateRoleGrid);
		FilterSortEntrance = new FilterSortEntrance<RoleDataBase>(GetItem(1), UpdateRoleList);
	}

	protected override void OnBeforeDestroy()
	{
		FilterSortEntrance?.Destroy();
		FilterSortEntrance = null;
	}

	public void Refresh(WheelTowerBurnRoleSelectData data)
	{
		Data = data;
		NeedGridAnimation = true;
		FilterSortEntrance?.UpdateData(data.UseWay.Value, data.GetSourceRoleList());
	}

	public void OnlyRefreshScroll()
	{
		RoleScroll?.GetGenericLayout()?.RefreshWithoutDataSync();
	}

	private WheelTowerBurnRoleGrid CreateRoleGrid()
	{
		return new WheelTowerBurnRoleGrid
		{
			GetSelectOrder = (int roleId) => GetSelectOrder?.Invoke(roleId) ?? 0,
			OnClicked = (WheelTowerBurnRoleGridData data) =>
			{
				OnClickRole?.Invoke(data);
			}
		};
	}

	private void UpdateRoleList(List<RoleDataBase> list, bool isShowText, EFilterSortType sortType)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		List<WheelTowerBurnRoleGridData> list2 = new List<WheelTowerBurnRoleGridData>();
		if (Data != null)
		{
			foreach (WheelTowerBurnRoleGroupData wheelTowerBurnRoleGroupData in Data.GetWheelTowerBurnRoleGroupDataList())
			{
				wheelTowerBurnRoleGroupData.SetSortedRoleList(list, GetSelectOrder);
				list2.AddRange(wheelTowerBurnRoleGroupData.GetShowWheelTowerBurnRoleGridDataList());
			}
		}
		bool flag = list2.Count > 0;
		FirstRoleId = (flag ? list2[0].GetRole().GetDataId() : 0);
		GenericScrollViewNew<WheelTowerBurnRoleGrid, WheelTowerBurnRoleGridData>? roleScroll = RoleScroll;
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
		if (flag)
		{
			RoleScroll?.RefreshByData(list2, null, NeedGridAnimation);
			NeedGridAnimation = false;
		}
	}
}
