using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationInventoryItemGridToggle : NavigationToggle
{
	public NavigationInventoryItemGridToggle(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override void OnStart()
	{
		if (PanelHandle?.GetType() == ESpecialPanelHandleDefine.Inventory)
		{
			InventoryViewPanelHandle inventoryViewPanelHandle = PanelHandle as InventoryViewPanelHandle;
			ULGUIBehaviour? selectable = Selectable;
			((UUIExtendToggle)((selectable is UUIExtendToggle) ? selectable : null)).bToggleOnSelect = !inventoryViewPanelHandle.IsInDestroyMode;
		}
	}
}
