namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITriggerGamepadShakeT
{
	public string KuroForceFeedbackEffect { get; set; }

	public TGamepadShakeConfigUnion GamepadShakeConfig { get; set; }

	public ITriggerGamepadShakeT()
	{
		KuroForceFeedbackEffect = null;
		GamepadShakeConfig = null;
	}
}
