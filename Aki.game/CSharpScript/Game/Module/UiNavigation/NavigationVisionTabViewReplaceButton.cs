using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationVisionTabViewReplaceButton : NavigationButton, INavigationInteractClick
{
	public NavigationVisionTabViewReplaceButton(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	public void InteractClickHandle()
	{
		UiNavigationGlobalData.VisionReplaceViewFindDefault = true;
	}
}
