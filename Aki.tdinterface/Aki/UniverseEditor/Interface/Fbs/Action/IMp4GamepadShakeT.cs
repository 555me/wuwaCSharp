namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMp4GamepadShakeT
{
	public EGamepadShakeType Type { get; set; }

	public IMp4GamepadShakeFadeInConfigT FadeInConfig { get; set; }

	public IMp4GamepadShakeFadeOutConfigT FadeOutConfig { get; set; }

	public float ShakeScale { get; set; }

	public byte NullMask { get; set; }

	public IMp4GamepadShakeT()
	{
		Type = EGamepadShakeType.Onetime;
		FadeInConfig = null;
		FadeOutConfig = null;
		ShakeScale = 0f;
		NullMask = 0;
	}
}
