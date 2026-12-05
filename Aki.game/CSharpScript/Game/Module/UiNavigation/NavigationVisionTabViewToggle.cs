using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationVisionTabViewToggle : NavigationDragComponent, INavigationInteractClick, INavigationInteractFailClick
{
	public NavigationVisionTabViewToggle(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	public void InteractClickFailHandle()
	{
		UiNavigationGlobalData.VisionReplaceViewFindDefault = false;
	}

	public void InteractClickHandle()
	{
		UiNavigationGlobalData.VisionReplaceViewFindDefault = false;
	}
}
