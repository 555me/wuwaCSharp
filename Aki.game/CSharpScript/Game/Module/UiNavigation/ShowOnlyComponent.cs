namespace CSharpScript.Game.Module.UiNavigation;

public class ShowOnlyComponent : HotKeyComponent
{
	public ShowOnlyComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
	}

	protected override bool OnIsOccupancyFightInput()
	{
		return false;
	}
}
