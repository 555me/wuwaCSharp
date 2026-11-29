namespace CSharpScript.Game.Module.UiNavigation;

public class SettingSliderReduceInsideComponent : SliderReduceInsideComponent
{
	public SettingSliderReduceInsideComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		if (!(value >= -0.073f))
		{
			SetValue(value * 0.01f);
		}
	}
}
