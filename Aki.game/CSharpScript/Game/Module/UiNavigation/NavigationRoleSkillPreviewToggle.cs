using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationRoleSkillPreviewToggle : NavigationToggle
{
	public NavigationRoleSkillPreviewToggle(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override void OnToggleClick(EToggleState state)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		TsUiNavigationPanelConfig tsUiNavigationPanelConfig = UiNavigationViewManager.Instance.GetCurrentViewHandle()?.GetPanelConfigByType(ESpecialPanelHandleDefine.RoleSkill);
		if (tsUiNavigationPanelConfig != null && tsUiNavigationPanelConfig.GetPanelHandle() is RoleSkillPanelHandle roleSkillPanelHandle)
		{
			roleSkillPanelHandle.IsInPreview = (int)state == 1;
			roleSkillPanelHandle.SetSkillTreeToggleCursorActive((int)state != 1);
		}
	}
}
