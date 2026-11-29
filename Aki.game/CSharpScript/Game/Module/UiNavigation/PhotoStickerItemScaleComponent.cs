namespace CSharpScript.Game.Module.UiNavigation;

public class PhotoStickerItemScaleComponent : HotKeyComponent
{
	protected const float DEAD_AREA = 0.4f;

	public PhotoStickerItemScaleComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected void ChangeScale(float ratio)
	{
		PhotographController.Instance.RequestChangeStickerScale(ratio);
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
	}
}
