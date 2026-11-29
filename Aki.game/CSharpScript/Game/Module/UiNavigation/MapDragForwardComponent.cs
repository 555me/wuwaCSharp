using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.UiNavigation;

public class MapDragForwardComponent : HotKeyComponent
{
	public MapDragForwardComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		viewHandle.GetFocusListener();
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		if (value != 0f)
		{
			EventSystem.Instance.Emit(EEventName.MapDragMoveForward, value);
		}
	}
}
