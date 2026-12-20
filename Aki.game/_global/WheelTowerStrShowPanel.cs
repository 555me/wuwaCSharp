using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerStrShowPanel : UiPanelBase
{
	public Action? OnClickConfirm;

	private GenericScrollViewNew<StrItem, WheelTowerStrItemData>? Scroll;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(ButtonClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		Scroll = new GenericScrollViewNew<StrItem, WheelTowerStrItemData>(GetScrollViewWithScrollbar(0), () => new StrItem());
		UUIText? text = GetText(3);
		if (text != null)
		{
			NewTowerParam towerConfig = WheelTowerModel.Instance.GetTowerConfig();
			text.SetText(towerConfig.DefaultCostEnergy.ToString(), true);
		}
	}

	public void Refresh()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		List<WheelTowerStrItemData> list = new List<WheelTowerStrItemData>();
		foreach (int value2 in WheelTowerModel.Instance.TmpSelectedRoleMap.Values)
		{
			int num = WheelTowerModel.Instance.TryGetRealRoleId(value2);
			if (WheelTowerModel.Instance.IsEnhanceRole(num))
			{
				Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(num);
				if (roleConfig.HasValue)
				{
					WheelTowerStrItemData wheelTowerStrItemData = new WheelTowerStrItemData();
					RoleInfo value = roleConfig.Value;
					wheelTowerStrItemData.RoleName = value.Name;
					wheelTowerStrItemData.DescList = WheelTowerModel.Instance.GetRoleEnhanceDesc(num);
					list.Add(wheelTowerStrItemData);
				}
			}
		}
		SetNullState(list.Count == 0);
		Scroll?.RefreshByData(list);
	}

	public void SetNullState(bool nullState)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(nullState);
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(0);
		if (scrollViewWithScrollbar != null)
		{
			UUIItem val = ((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(!nullState);
			}
		}
	}

	public void SetConfirmInteractive(bool interactive)
	{
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(interactive);
		}
	}

	private void ButtonClick()
	{
		OnClickConfirm?.Invoke();
	}
}
