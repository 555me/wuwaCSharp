using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class PhotoStickerItemScaleIncreaseComponent : PhotoStickerItemScaleComponent
{
	public PhotoStickerItemScaleIncreaseComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRelease(HotKeyMap config)
	{
		ChangeScale(1f);
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		if (!(value >= -0.4f))
		{
			ChangeScale(0f - value);
		}
	}
}
