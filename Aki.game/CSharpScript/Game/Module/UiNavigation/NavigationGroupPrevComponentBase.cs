using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public abstract class NavigationGroupPrevComponentBase : HotKeyComponent
{
	protected NavigationGroupPrevComponentBase(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	private void JumpPrevNavigation(ENavigationDirectionType direction)
	{
		if (direction == GetDirection())
		{
			UiNavigationNewController.Instance.JumpNavigationGroup((ELGUINavigationDirection)6);
		}
	}

	protected abstract ENavigationDirectionType GetDirection();

	protected override void OnRelease(HotKeyMap config)
	{
		UiNavigationNewController.Instance.JumpNavigationGroup((ELGUINavigationDirection)6);
	}

	protected override void OnStartInputAxis(string axisName)
	{
		UiNavigationJoystickInput.RegisterLeftJoystickFunction(JumpPrevNavigation);
	}

	protected override void OnFinishInputAxis(string axisName)
	{
		UiNavigationJoystickInput.UnRegisterLeftJoystickFunction(JumpPrevNavigation);
	}

	protected override void OnClear()
	{
		UiNavigationJoystickInput.UnRegisterLeftJoystickFunction(JumpPrevNavigation);
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		TsUiNavigationBehaviorListener focusListener = viewHandle.GetFocusListener();
		if (focusListener == null)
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
