using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationRoleSkillTreeExitButton : NavigationButton
{
	public NavigationRoleSkillTreeExitButton(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override void OnButtonClick()
	{
		TsUiNavigationPanelConfig tsUiNavigationPanelConfig = UiNavigationViewManager.Instance.GetCurrentViewHandle()?.GetPanelConfigByType(ESpecialPanelHandleDefine.RoleSkill);
		if (tsUiNavigationPanelConfig != null)
		{
			(tsUiNavigationPanelConfig.GetPanelHandle() as RoleSkillPanelHandle)?.ResetToggleSelect();
		}
	}
}
