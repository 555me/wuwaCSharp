using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class NewcomerJourneyRoleSelectItem : GridProxyAbstract<int>
{
	private int RoleId;

	private SimpleGenericLayout? StarLayout;

	public Action? OpenCallBack;

	public Action<int, int>? ToggleCallBack;

	public Func<int, bool>? CanToggleChange;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnPreviewBtnClick));
		num++;
		span2[num] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	private void OnToggleClick(EToggleState state)
	{
		ToggleCallBack?.Invoke(GridIndex, RoleId);
	}

	private void OnPreviewBtnClick()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		List<int> previewCharacterList = ActivityNewcomerJourneyController.Instance.GetNewcomerJourneyData().GetPreviewCharacterList();
		Nullable roleById = ActivityNewcomerJourneyConfig.Instance.GetRoleById(RoleId);
		int num;
		if (!roleById.HasValue)
		{
			num = 0;
		}
		else
		{
			AdventureRole valueOrDefault = roleById.GetValueOrDefault();
			num = valueOrDefault.TrialRoleId;
		}
		int selectRoleId = num;
		RoleController.Instance.OpenRoleMainView(ERoleAgentType.Preview, selectRoleId, previewCharacterList);
		OpenCallBack?.Invoke();
	}

	protected override void OnStart()
	{
		StarLayout = new SimpleGenericLayout((UUILayoutBase)(object)GetHorizontalLayout(4));
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)(() => CanToggleChange == null || CanToggleChange(GridIndex)));
		}
		((UUIItem)GetText(6)).SetUIActive(false);
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		RoleId = data;
		AdventureRole value = ActivityNewcomerJourneyConfig.Instance.GetRoleById(RoleId).Value;
		SetTextureByPath(value.HeadCard, GetTexture(1));
		RoleInfo value2 = RoleConfig.Instance.GetRoleConfig(RoleId).Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(7), value2.Name);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		ElementInfo value3 = CommonConfig.Instance.GetElementConfig(value2.ElementId).Value;
		string icon = value3.Icon5;
		SetElementIcon(icon, GetTexture(3), value2.ElementId);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), value.DesText);
		int qualityId = value2.QualityId;
		StarLayout?.RebuildLayout(qualityId);
		UUIItem? item2 = GetItem(9);
		if (item2 != null)
		{
			item2.SetUIActive(isSelected);
		}
		if (isSelected)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)1, false, false, false);
			}
		}
		else
		{
			UUIExtendToggle? extendToggle2 = GetExtendToggle(0);
			if (extendToggle2 != null)
			{
				extendToggle2.SetToggleState((EToggleState)0, false, false, false);
			}
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, false, false, false);
		}
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(true);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}
}
