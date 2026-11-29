using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class SelectPhotoStickerItemComponent : HotKeyComponent
{
	public SelectPhotoStickerItemComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		PhotographController.Instance.RequestSelectSticker();
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		PhotoJoystickOwnerController currentJoystickOwner = PhotographController.Instance.CurrentJoystickOwner;
		bool flag = currentJoystickOwner != null && currentJoystickOwner.Current == EPhotoJoystickOwner.Sticker;
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, !flag);
	}
}
