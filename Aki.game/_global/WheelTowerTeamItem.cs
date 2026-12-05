using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerTeamItem : UiPanelBase
{
	private GenericLayout<WheelTowerRoleItem, RoleDataWithBranch>? RoleIconLayout;

	public Action? ClickCallback { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RoleIconLayout = new GenericLayout<WheelTowerRoleItem, RoleDataWithBranch>((UUILayoutBase)(object)GetHorizontalLayout(1), () => new WheelTowerRoleItem());
	}

	public void Refresh(List<RoleDataWithBranch> roleDataList)
	{
		RoleIconLayout?.RefreshByData(roleDataList);
		List<IConflictInfo> list = WheelTowerModel.Instance.CheckCurrentSelectConflict();
		bool uIActive = false;
		foreach (IConflictInfo item2 in list)
		{
			if (WheelTowerModel.Instance.SelectedEnergyInfo.GetRoleEnergy(item2.RoleId) > 0)
			{
				uIActive = true;
				break;
			}
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void OnClick()
	{
		ClickCallback?.Invoke();
	}
}
