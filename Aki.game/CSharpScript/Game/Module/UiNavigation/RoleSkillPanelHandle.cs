using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class RoleSkillPanelHandle(string type) : SpecialPanelHandleBase(type)
{
	public string GroupName = "";

	public bool IsInPreview;

	public void SetToggleSelectByGroupName(string groupName)
	{
		NavigationGroup navigationGroup = GetNavigationGroup(groupName);
		if (navigationGroup == null)
		{
			return;
		}
		GroupName = groupName;
		foreach (TsUiNavigationBehaviorListener listener in navigationGroup.ListenerList)
		{
			ULGUIBehaviour behaviorComponent = listener.GetBehaviorComponent();
			UUIExtendToggle val = (UUIExtendToggle)(object)((behaviorComponent is UUIExtendToggle) ? behaviorComponent : null);
			if (val != null)
			{
				val.bToggleOnSelect = true;
			}
		}
	}

	public void ResetToggleSelect()
	{
		NavigationGroup navigationGroup = GetNavigationGroup(GroupName);
		if (navigationGroup == null)
		{
			return;
		}
		GroupName = "";
		foreach (TsUiNavigationBehaviorListener listener in navigationGroup.ListenerList)
		{
			ULGUIBehaviour behaviorComponent = listener.GetBehaviorComponent();
			UUIExtendToggle val = (UUIExtendToggle)(object)((behaviorComponent is UUIExtendToggle) ? behaviorComponent : null);
			if (val != null)
			{
				val.bToggleOnSelect = false;
			}
		}
	}

	public void SetSkillTreeToggleCursorActive(bool isActive)
	{
		NavigationGroup navigationGroup = GetNavigationGroup(GroupName);
		if (navigationGroup == null)
		{
			return;
		}
		foreach (TsUiNavigationBehaviorListener listener in navigationGroup.ListenerList)
		{
			if ((UnrealScriptStructProxy)(object)listener.Cursor != (UnrealScriptStructProxy)null)
			{
				listener.Cursor.Switch = isActive;
			}
		}
		UiNavigationModel.Instance.RefreshCursorActive();
	}
}
