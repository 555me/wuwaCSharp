using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiNavigation;

public class ProjectionPhotoItemDragCancelComponent : HotKeyComponent
{
	public ProjectionPhotoItemDragCancelComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		if (UiNavigationNewController.Instance.IsNavigationMousePositionDragging())
		{
			EventSystem.Instance.Emit(EEventName.OnProjectionPhotoItemDragCancel);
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
