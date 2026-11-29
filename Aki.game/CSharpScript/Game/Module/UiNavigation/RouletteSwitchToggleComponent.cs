using Aki.Config;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.UiNavigation;

public class RouletteSwitchToggleComponent : HotKeyComponent
{
	public RouletteSwitchToggleComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
	}

	protected override void OnPress(HotKeyMap config)
	{
		EventSystem.Instance.Emit(EEventName.RouletteSwitchToggleComponentEmit);
	}
}
