using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationRoleResonanceLockToggle : NavigationToggle
{
	public NavigationRoleResonanceLockToggle(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override void OnStart()
	{
		ULGUIBehaviour? selectable = Selectable;
		UUIExtendToggle val = (UUIExtendToggle)(object)((selectable is UUIExtendToggle) ? selectable : null);
		RoleResonancePanelHandle roleResonancePanelHandle = PanelHandle as RoleResonancePanelHandle;
		roleResonancePanelHandle?.AddLockNavigationListener(Listener);
		if (!StringUtils.IsBlank(roleResonancePanelHandle?.GroupName))
		{
			val.bToggleOnSelect = true;
			roleResonancePanelHandle?.SetDefaultNavigationListener(Listener);
			UiNavigationNewController.Instance.MarkViewHandleRefreshNavigationDirty();
		}
	}

	protected override void OnToggleClick(EToggleState state)
	{
		RoleResonancePanelHandle roleResonancePanelHandle = PanelHandle as RoleResonancePanelHandle;
		roleResonancePanelHandle?.SetDefaultNavigationListener(Listener);
		if (StringUtils.IsBlank(roleResonancePanelHandle?.GroupName))
		{
			roleResonancePanelHandle?.SetToggleSelectByGroupName(Listener?.GroupName);
		}
	}
}
