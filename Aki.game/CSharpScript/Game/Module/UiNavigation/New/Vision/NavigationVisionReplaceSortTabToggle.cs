using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation.New.Vision;

public class NavigationVisionReplaceSortTabToggle : NavigationToggle
{
	public NavigationVisionReplaceSortTabToggle(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override void OnToggleClick(EToggleState _)
	{
		VisionChooseMainPanelHandle visionChooseMainPanelHandle = PanelHandle as VisionChooseMainPanelHandle;
		TsUiNavigationBehaviorListener currentNavigationFocusListener = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener();
		if (currentNavigationFocusListener != null && visionChooseMainPanelHandle != null && currentNavigationFocusListener.GroupName == visionChooseMainPanelHandle.ChangeListenerList[0].GroupName)
		{
			visionChooseMainPanelHandle.IsFindChangeListenerList = true;
			UiNavigationNewController.Instance.MarkViewHandleRefreshNavigationDirty();
		}
	}
}
