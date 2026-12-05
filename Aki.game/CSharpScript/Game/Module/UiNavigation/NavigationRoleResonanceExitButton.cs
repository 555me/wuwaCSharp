using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationRoleResonanceExitButton : NavigationButton
{
	public NavigationRoleResonanceExitButton(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override void OnButtonClick()
	{
		TsUiNavigationPanelConfig tsUiNavigationPanelConfig = UiNavigationViewManager.Instance.GetCurrentViewHandle()?.GetPanelConfigByType(ESpecialPanelHandleDefine.RoleResonance);
		if (tsUiNavigationPanelConfig != null)
		{
			RoleResonancePanelHandle obj = tsUiNavigationPanelConfig.GetPanelHandle() as RoleResonancePanelHandle;
			obj?.ResetToggleSelect();
			obj?.SetDefaultNavigationListener(null);
		}
	}
}
