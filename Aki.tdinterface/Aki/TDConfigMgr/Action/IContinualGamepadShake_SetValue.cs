namespace Aki.TDConfigMgr.Action;

public class IContinualGamepadShake_SetValue
{
	public EGamepadShakeType Type;

	public bool? IsIgnoreTimeDilation;

	public float Duration;

	public bool IsLoop;

	public string? GamepadShakeTag;
}
