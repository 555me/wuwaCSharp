namespace Aki.TDConfigMgr.Action;

public class IMp4GamepadShake_SetValue
{
	public EGamepadShakeType Type;

	public IMp4GamepadShakeFadeInConfig? FadeInConfig;

	public IMp4GamepadShakeFadeOutConfig? FadeOutConfig;

	public float? ShakeScale;
}
