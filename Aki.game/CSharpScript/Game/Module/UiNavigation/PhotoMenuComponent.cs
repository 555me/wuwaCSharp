using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class PhotoMenuComponent : HotKeyComponent
{
	public PhotoMenuComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		PhotographController.Instance.RequestOpenLastDetailPanel();
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
	}
}
