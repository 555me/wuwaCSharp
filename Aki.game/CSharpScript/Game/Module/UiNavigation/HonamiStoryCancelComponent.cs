using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class HonamiStoryCancelComponent : HonamiStoryComponentBase
{
	public HonamiStoryCancelComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		if (Logic != null && UiNavigationNewController.Instance.IsNavigationMousePositionDragging())
		{
			Logic.CancelOperationByGamepad();
			UiNavigationNewController.Instance.NotifyNavigationMousePositionDragState(state: false);
			UiNavigationNewController.Instance.SimulationPointerTrigger(isPress: false);
		}
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		if (!viewHandle.HasGamepadControlMouse())
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else if (!viewHandle.IsNavigationMousePositionDragging())
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
		}
	}
}
