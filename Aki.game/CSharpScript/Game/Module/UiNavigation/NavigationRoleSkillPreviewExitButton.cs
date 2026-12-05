using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationRoleSkillPreviewExitButton : NavigationButton
{
	public NavigationRoleSkillPreviewExitButton(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override void OnButtonClick()
	{
		TsUiNavigationPanelConfig tsUiNavigationPanelConfig = UiNavigationViewManager.Instance.GetCurrentViewHandle()?.GetPanelConfigByType(ESpecialPanelHandleDefine.RoleSkill);
		if (tsUiNavigationPanelConfig != null && tsUiNavigationPanelConfig.GetPanelHandle() is RoleSkillPanelHandle roleSkillPanelHandle)
		{
			roleSkillPanelHandle.IsInPreview = false;
			roleSkillPanelHandle.SetSkillTreeToggleCursorActive(isActive: true);
		}
	}
}
