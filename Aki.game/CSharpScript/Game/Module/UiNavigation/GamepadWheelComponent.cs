using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.UiNavigation;

public class GamepadWheelComponent : GamepadInteractComponentBase
{
	private const float WHEEL_SPEED_SCALE = 0.4f;

	private float CacheValue;

	public GamepadWheelComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		float num = (0f - value) * 0.4f;
		if (CacheValue != num || num != 0f)
		{
			CacheValue = num;
			LguiEventSystemManager.Instance.InputWheelAxisByGamepad(num);
		}
	}
}
