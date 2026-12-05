using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class LongPressInsideComponent : HotKeyComponent
{
	protected TsUiNavigationBehaviorListener? PressListener;

	public LongPressInsideComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRelease(HotKeyMap config)
	{
		UiNavigationNewController.Instance.SimulationPointUpInside(config.BindButtonTag, config.Id, PressListener);
	}

	protected override void OnPress(HotKeyMap config)
	{
		PressListener = UiNavigationNewController.Instance.SimulationPointDownInside(config.BindButtonTag, config.Id);
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		string bindButtonTag = GetBindButtonTag();
		if (!string.IsNullOrEmpty(bindButtonTag))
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
				SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, focusListener.GetChildListenerByTag(bindButtonTag)?.IsListenerActive() ?? false);
			}
		}
	}
}
