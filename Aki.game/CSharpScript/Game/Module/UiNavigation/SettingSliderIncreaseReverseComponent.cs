namespace CSharpScript.Game.Module.UiNavigation;

public class SettingSliderIncreaseReverseComponent : SliderIncreaseComponent
{
	private const float SETTING_DEAD_AREA = 0.073f;

	private const float SETTING_INTERVAL = 0.01f;

	public SettingSliderIncreaseReverseComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		if (!(value >= -0.073f))
		{
			SetValue((0f - value) * 0.01f);
		}
	}
}
