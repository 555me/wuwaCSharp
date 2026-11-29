using System;
using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public abstract class NavigationGroupNextComponentBase : HotKeyComponent
{
	protected NavigationGroupNextComponentBase(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	private void JumpNextNavigation(ENavigationDirectionType direction)
	{
		if (direction == GetDirection())
		{
			JumpToNextGroupListener();
		}
	}

	protected virtual void JumpToNextGroupListener()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable hotKeyConfig = GetHotKeyConfig();
		object obj;
		if (!hotKeyConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			HotKeyMap valueOrDefault = hotKeyConfig.GetValueOrDefault();
			obj = valueOrDefault.BindButtonTag;
		}
		string text = (string)obj;
		if (text != null)
		{
			UiNavigationNewController.Instance.JumpNavigationGroupByTag(text);
		}
	}

	protected abstract ENavigationDirectionType GetDirection();

	protected override void OnRelease(HotKeyMap config)
	{
		UiNavigationNewController.Instance.JumpNavigationGroupByTag(config.BindButtonTag);
	}

	protected override void OnStartInputAxis(string axisName)
	{
		UiNavigationJoystickInput.RegisterLeftJoystickFunction(JumpNextNavigation);
	}

	protected override void OnFinishInputAxis(string axisName)
	{
		UiNavigationJoystickInput.UnRegisterLeftJoystickFunction(JumpNextNavigation);
	}

	protected override void OnClear()
	{
		UiNavigationJoystickInput.UnRegisterLeftJoystickFunction(JumpNextNavigation);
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
		string bindButtonTag = GetBindButtonTag();
		string text = null;
		text = (string.IsNullOrEmpty(bindButtonTag) ? navigationGroup.NextGroupName : navigationGroup.GroupNameMap.GetValueOrDefault(bindButtonTag));
		if (string.IsNullOrEmpty(text))
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		NavigationGroup activeNavigationGroupByNameCheckAll = viewHandle.GetActiveNavigationGroupByNameCheckAll(text);
		if (activeNavigationGroupByNameCheckAll == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		bool isActive = UiNavigationLogic.HasActiveListenerInGroup(activeNavigationGroupByNameCheckAll);
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive);
	}
}
