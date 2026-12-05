using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationCantFocusInScrollOrLayoutByJumpGroupButton : NavigationButton
{
	public NavigationCantFocusInScrollOrLayoutByJumpGroupButton(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override bool OnCanFocusInScrollOrLayout()
	{
		return false;
	}
}
