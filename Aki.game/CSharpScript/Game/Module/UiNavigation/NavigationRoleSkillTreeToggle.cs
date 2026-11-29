using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationRoleSkillTreeToggle : NavigationToggle
{
	private bool NeedSkipSetToggle;

	public NavigationRoleSkillTreeToggle(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override void OnInit()
	{
		base.OnInit();
		EventSystem.Instance.Add<EUiTabViewName, int>(EEventName.SelectRoleTabOutside, HandleSkillTreeToggleState);
	}

	protected override void OnClear()
	{
		base.OnClear();
		EventSystem.Instance.Remove(EEventName.SelectRoleTabOutside, (Delegate)new Action<EUiTabViewName, int>(HandleSkillTreeToggleState));
	}

	private void HandleSkillTreeToggleState(EUiTabViewName eUiTabViewName, int i)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		ULGUIBehaviour? selectable = Selectable;
		ULGUIBehaviour? obj = ((selectable is UUIExtendToggle) ? selectable : null);
		if ((int)((UUIExtendToggle)obj).GetToggleState() == 1)
		{
			NeedSkipSetToggle = true;
		}
		((UUIExtendToggle)obj).bToggleOnSelect = false;
	}

	protected override void OnToggleClick(EToggleState state)
	{
		RoleSkillPanelHandle roleSkillPanelHandle = PanelHandle as RoleSkillPanelHandle;
		if (StringUtils.IsBlank(roleSkillPanelHandle?.GroupName))
		{
			roleSkillPanelHandle?.SetToggleSelectByGroupName(Listener?.GroupName);
		}
	}

	protected override bool OnHandlePointerSelectInheritance(ULGUIPointerEventData eventData)
	{
		if (NeedSkipSetToggle)
		{
			NeedSkipSetToggle = false;
			return false;
		}
		return true;
	}

	protected override bool OnCheckFindNavigationBefore()
	{
		return !(PanelHandle as RoleSkillPanelHandle).IsInPreview;
	}
}
