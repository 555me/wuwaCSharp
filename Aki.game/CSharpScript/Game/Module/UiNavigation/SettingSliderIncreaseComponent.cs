namespace CSharpScript.Game.Module.UiNavigation;

public class SettingSliderIncreaseComponent : SliderIncreaseComponent
{
	private const float SETTING_DEAD_AREA = 0.073f;

	private const float SETTING_INTERVAL = 0.01f;

	public SettingSliderIncreaseComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		if (!(value <= 0.073f))
		{
			SetValue(value * 0.01f);
		}
	}
}
