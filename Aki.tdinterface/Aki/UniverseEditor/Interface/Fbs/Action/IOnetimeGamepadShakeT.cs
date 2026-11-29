namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOnetimeGamepadShakeT
{
	public EGamepadShakeType Type { get; set; }

	public bool IsIgnoreTimeDilation { get; set; }

	public string GamepadShakeTag { get; set; }

	public byte NullMask { get; set; }

	public IOnetimeGamepadShakeT()
	{
		Type = EGamepadShakeType.Onetime;
		IsIgnoreTimeDilation = false;
		GamepadShakeTag = null;
		NullMask = 0;
	}
}
