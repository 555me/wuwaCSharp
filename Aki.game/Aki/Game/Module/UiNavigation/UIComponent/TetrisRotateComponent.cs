using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiNavigation;

namespace Aki.Game.Module.UiNavigation.UIComponent;

public class TetrisRotateComponent : HotKeyComponent
{
	public TetrisRotateComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
	}

	protected override void OnPress(HotKeyMap config)
	{
		EventSystem.Instance.Emit(EEventName.TetrisRotate);
	}
}
