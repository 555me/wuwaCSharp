using Aki.Config;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.UiNavigation.UIComponent;

public class DangobrawlOpenItemTipsComponent : HotKeyComponent
{
	public DangobrawlOpenItemTipsComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRelease(HotKeyMap config)
	{
		EventSystem.Instance.Emit(EEventName.OnDangobrawlOpenItemTipsHotkeyNotify);
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
	}
}
