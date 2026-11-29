using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class GamepadCheckDragComponent : GamepadInteractComponentBase
{
	private bool IsUseDrag;

	public GamepadCheckDragComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		if (IsUseDrag)
		{
			IsUseDrag = false;
			return;
		}
		IsUseDrag = UiNavigationNewController.Instance.IsGamepadHitListenerUseDrag();
		UiNavigationViewHandle currentViewHandle = UiNavigationViewManager.Instance.GetCurrentViewHandle();
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = currentViewHandle.GetGuideUiListener();
		if (tsUiNavigationBehaviorListener == null)
		{
			tsUiNavigationBehaviorListener = currentViewHandle.GetHitComponentListener();
		}
		UiNavigationNewController.Instance.GamepadInteractSimulationPointer(tsUiNavigationBehaviorListener?.GetBehaviorComponent(), isPress: true);
		if (!UiNavigationNewController.Instance.IsNavigationMousePositionDragging() && IsUseDrag)
		{
			IsUseDrag = false;
		}
	}

	protected override void OnRelease(HotKeyMap config)
	{
		if (!IsUseDrag)
		{
			UiNavigationViewHandle currentViewHandle = UiNavigationViewManager.Instance.GetCurrentViewHandle();
			if (currentViewHandle.GetGuideUiListener() == null)
			{
				currentViewHandle.GetHitComponentListener();
			}
			UiNavigationNewController.Instance.SimulationPointerTrigger(isPress: false);
		}
	}

	protected override void OnRefreshByControllerChange()
	{
		if (IsUseDrag)
		{
			IsUseDrag = false;
			UiNavigationNewController.Instance.SimulationPointerTrigger(isPress: false);
			UiNavigationNewController.Instance.NotifyNavigationMousePositionDragState(state: false);
		}
	}
}
