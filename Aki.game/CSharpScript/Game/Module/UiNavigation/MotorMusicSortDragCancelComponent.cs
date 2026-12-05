using Aki.Config;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.UiNavigation;

public class MotorMusicSortDragCancelComponent : HotKeyComponent
{
	public MotorMusicSortDragCancelComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		if (UiNavigationNewController.Instance.IsNavigationMousePositionDragging())
		{
			EventSystem.Instance.Emit(EEventName.OnMotorMusicSortDragCancel);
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
