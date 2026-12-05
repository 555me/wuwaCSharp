using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationGroupRightPrevLinkComponent : NavigationGroupRightPrevComponent
{
	public NavigationGroupRightPrevLinkComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		TsUiNavigationBehaviorListener focusListener = viewHandle.GetFocusListener();
		if (focusListener == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		if (!IsLinkListener(((UActorComponent)focusListener).GetOwner()))
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		NavigationGroup navigationGroup = focusListener.GetNavigationGroup();
		if (string.IsNullOrEmpty(navigationGroup.PrevGroupName))
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		NavigationGroup activeNavigationGroupByNameCheckAll = viewHandle.GetActiveNavigationGroupByNameCheckAll(navigationGroup.PrevGroupName);
		if (activeNavigationGroupByNameCheckAll == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		bool isActive = UiNavigationLogic.HasActiveListenerInGroup(activeNavigationGroupByNameCheckAll);
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive);
	}
}
