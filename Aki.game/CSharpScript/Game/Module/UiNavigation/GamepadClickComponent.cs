using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class GamepadClickComponent : GamepadInteractComponentBase
{
	public GamepadClickComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		UiNavigationViewHandle currentViewHandle = UiNavigationViewManager.Instance.GetCurrentViewHandle();
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = currentViewHandle.GetGuideUiListener();
		if (tsUiNavigationBehaviorListener == null)
		{
			tsUiNavigationBehaviorListener = currentViewHandle.GetHitComponentListener();
		}
		if (tsUiNavigationBehaviorListener != null)
		{
			TArray<string> tagArray = tsUiNavigationBehaviorListener.TagArray;
			if (tagArray != null && tagArray.Contains(config.BindButtonTag))
			{
				UiNavigationNewController.Instance.InteractClickByListener(tsUiNavigationBehaviorListener);
			}
		}
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		string bindButtonTag = GetBindButtonTag();
		if (string.IsNullOrEmpty(bindButtonTag))
		{
			return;
		}
		if (!viewHandle.HasGamepadControlMouse())
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		if (viewHandle.IsNavigationMousePositionDragging())
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = viewHandle.GetGuideUiListener();
		if (tsUiNavigationBehaviorListener == null)
		{
			tsUiNavigationBehaviorListener = viewHandle.GetHitComponentListener();
		}
		if (tsUiNavigationBehaviorListener == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		bool isActive = tsUiNavigationBehaviorListener.TagArray?.Contains(bindButtonTag) ?? false;
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive);
	}
}
