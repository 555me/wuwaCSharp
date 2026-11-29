using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class InventoryViewPanelHandle : SpecialPanelHandleBase
{
	private bool IsInDestroyModeInternal;

	public bool IsInDestroyMode => IsInDestroyModeInternal;

	public InventoryViewPanelHandle(string type)
		: base(type)
	{
	}

	private NavigationGroup? FindItemGridGroupConfig()
	{
		string groupName = "";
		foreach (TsUiNavigationBehaviorListener item in DefaultNavigationListener)
		{
			if (item.GetNavigationComponent().GetType() == ENavigationSelectableDefine.InventoryItemGridToggle)
			{
				groupName = item.GroupName;
				break;
			}
		}
		return GetNavigationGroup(groupName);
	}

	public void SetItemGridDestroyMode(bool isInDestroyMode)
	{
		IsInDestroyModeInternal = isInDestroyMode;
		NavigationGroup navigationGroup = FindItemGridGroupConfig();
		if (navigationGroup == null)
		{
			return;
		}
		foreach (TsUiNavigationBehaviorListener listener in navigationGroup.ListenerList)
		{
			ULGUIBehaviour behaviorComponent = listener.GetBehaviorComponent();
			UUIExtendToggle val = (UUIExtendToggle)(object)((behaviorComponent is UUIExtendToggle) ? behaviorComponent : null);
			if (val != null)
			{
				val.bToggleOnSelect = !isInDestroyMode;
			}
		}
	}
}
