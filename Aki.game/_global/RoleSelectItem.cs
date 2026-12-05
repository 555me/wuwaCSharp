using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleSelectItem : GridProxyAbstract<int>
{
	private int RoleId;

	private SimpleGenericLayout? StarLayout;

	public Action<int, int>? ToggleCallBack;

	public Func<int, bool>? CanToggleChange;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIHorizontalLayout)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(8, new Action(OnPreviewBtnClick)),
			(0, new Action<EToggleState>(OnToggleClick))
		};
	}

	private void OnToggleClick(EToggleState _)
	{
		ToggleCallBack?.Invoke(GridIndex, RoleId);
	}

	private void OnPreviewBtnClick()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Nullable newbieCarnivalRole = BeginnerCarnivalConfig.Instance.GetNewbieCarnivalRole(RoleId);
		List<int> list = new List<int>();
		int item;
		if (!newbieCarnivalRole.HasValue)
		{
			item = 0;
		}
		else
		{
			NewbieCarnivalRole valueOrDefault = newbieCarnivalRole.GetValueOrDefault();
			item = valueOrDefault.TrialRoleId;
		}
		list.Add(item);
		List<int> roleIdList = list;
		RoleController.Instance.OpenRoleMainView(ERoleAgentType.Preview, 0, roleIdList);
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
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		RoleId = data;
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(RoleId == BeginnerCarnivalController.Instance.GetBeginnerCarnivalData().ChoseRoleId);
		}
		NewbieCarnivalRole value = BeginnerCarnivalConfig.Instance.GetNewbieCarnivalRole(RoleId).Value;
		SetTextureByPath(value.HeadCard, GetTexture(1));
		RoleInfo value2 = RoleConfig.Instance.GetRoleConfig(RoleId).Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(7), value2.Name);
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		ElementInfo value3 = CommonConfig.Instance.GetElementConfig(value2.ElementId).Value;
		string icon = value3.Icon5;
		SetElementIcon(icon, GetTexture(3), value2.ElementId);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), value.DesText);
		int qualityId = value2.QualityId;
		StarLayout?.RebuildLayout(qualityId);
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
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, false, false, false);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}
}
