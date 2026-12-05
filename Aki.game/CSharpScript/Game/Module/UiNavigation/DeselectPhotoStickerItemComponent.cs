using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class DeselectPhotoStickerItemComponent : HotKeyComponent
{
	public DeselectPhotoStickerItemComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		PhotographController.Instance.RequestDeselectSticker();
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
	}
}
