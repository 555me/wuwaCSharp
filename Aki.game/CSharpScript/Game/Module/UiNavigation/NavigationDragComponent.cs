using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationDragComponent : NavigationSelectableBase
{
	public NavigationDragComponent(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override bool OnHandlePointerSelect(ULGUIPointerEventData eventData)
	{
		return false;
	}
}
