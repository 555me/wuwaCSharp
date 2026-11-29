using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationCommonRefreshNavigationButton : NavigationButton
{
	public NavigationCommonRefreshNavigationButton(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override void OnButtonClick()
	{
		UiNavigationNewController.Instance.MarkViewHandleRefreshNavigationDirtyByListener(Listener);
	}
}
