namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IGamepadShakeOptionsT
{
	public string KuroForceFeedbackEffect { get; set; }

	public TGamepadShakeConfigUnion GamepadShakeConfig { get; set; }

	public IGamepadShakeOptionsT()
	{
		KuroForceFeedbackEffect = null;
		GamepadShakeConfig = null;
	}
}
