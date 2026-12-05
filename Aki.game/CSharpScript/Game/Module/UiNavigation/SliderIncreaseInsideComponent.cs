using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class SliderIncreaseInsideComponent : SliderInsideComponent
{
	public SliderIncreaseInsideComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRelease(HotKeyMap config)
	{
		SetValue(0.05f);
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		if (!(value <= 0.4f))
		{
			SetValue(value * 0.05f);
		}
	}
}
