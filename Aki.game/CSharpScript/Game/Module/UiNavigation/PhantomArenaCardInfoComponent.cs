using Aki.Config;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class PhantomArenaCardInfoComponent : HotKeyComponent
{
	public PhantomArenaCardInfoComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap _)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		TsUiNavigationBehaviorListener currentNavigationFocusListener = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener();
		if (currentNavigationFocusListener != null)
		{
			EventSystem.Instance.Emit<UUIItem>(EEventName.GamepadTriggerCardInfo, ((ULGUIBehaviour)currentNavigationFocusListener).RootUIComp.Get());
		}
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		TsUiNavigationBehaviorListener focusListener = viewHandle.GetFocusListener();
		if (focusListener == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else if (!IsLinkListener(((UActorComponent)focusListener).GetOwner()))
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
		}
	}
}
