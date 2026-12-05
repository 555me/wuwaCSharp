using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class GamepadCheckComponent : GamepadInteractComponentBase
{
	private bool IsUseDrag;

	public GamepadCheckComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		if (!UiNavigationNewController.Instance.IsNavigationMousePositionDragging() && IsUseDrag)
		{
			IsUseDrag = false;
		}
		if (IsUseDrag)
		{
			IsUseDrag = false;
			return;
		}
		IsUseDrag = UiNavigationNewController.Instance.IsGamepadHitListenerUseDrag();
		if (IsUseDrag)
		{
			UiNavigationNewController.Instance.NotifyNavigationMousePositionDragState(state: true);
		}
		UiNavigationNewController.Instance.SimulationPointerTrigger(isPress: true);
	}

	protected override void OnRelease(HotKeyMap config)
	{
		if (!IsUseDrag)
		{
			UiNavigationNewController.Instance.SimulationPointerTrigger(isPress: false);
			UiNavigationNewController.Instance.NotifyNavigationMousePositionDragState(state: false);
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
