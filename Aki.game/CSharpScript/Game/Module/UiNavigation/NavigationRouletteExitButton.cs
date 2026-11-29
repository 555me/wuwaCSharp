using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationRouletteExitButton : NavigationButton, INavigationInteractPrevGroup
{
	public NavigationRouletteExitButton(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	public void InteractClickPrevGroup()
	{
		if (UiNavigationNewController.Instance.GetCurrentNavigationFocusListener()?.GroupName == "Group1")
		{
			EventSystem.Instance.Emit(EEventName.OnRouletteItemUnlock);
		}
	}
}
