namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IContinualGamepadShakeT
{
	public EGamepadShakeType Type { get; set; }

	public bool IsIgnoreTimeDilation { get; set; }

	public float Duration { get; set; }

	public bool IsLoop { get; set; }

	public string GamepadShakeTag { get; set; }

	public byte NullMask { get; set; }

	public IContinualGamepadShakeT()
	{
		Type = EGamepadShakeType.Onetime;
		IsIgnoreTimeDilation = false;
		Duration = 0f;
		IsLoop = false;
		GamepadShakeTag = null;
		NullMask = 0;
	}
}
