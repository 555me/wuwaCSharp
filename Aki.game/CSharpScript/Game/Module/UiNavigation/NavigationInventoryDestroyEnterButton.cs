using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationInventoryDestroyEnterButton : NavigationButton
{
	public NavigationInventoryDestroyEnterButton(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override void OnButtonClick()
	{
		(PanelHandle as InventoryViewPanelHandle)?.SetItemGridDestroyMode(isInDestroyMode: true);
	}
}
