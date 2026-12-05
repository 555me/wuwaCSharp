namespace CSharpScript.Game.Module.UiNavigation;

public class RoleInteractComponentBase : HotKeyComponent
{
	public RoleInteractComponentBase(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
	}
}
