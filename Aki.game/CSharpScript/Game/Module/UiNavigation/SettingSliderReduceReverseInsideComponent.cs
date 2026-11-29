namespace CSharpScript.Game.Module.UiNavigation;

public class SettingSliderReduceReverseInsideComponent : SliderReduceInsideComponent
{
	public SettingSliderReduceReverseInsideComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		if (!(value <= 0.073f))
		{
			SetValue((0f - value) * 0.01f);
		}
	}
}
