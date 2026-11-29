namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMp4GamepadShakeFadeInConfigT
{
	public float FadeInTime { get; set; }

	public EMp4GamepadShakeCurve FadeInCurve { get; set; }

	public byte NullMask { get; set; }

	public IMp4GamepadShakeFadeInConfigT()
	{
		FadeInTime = 0f;
		FadeInCurve = EMp4GamepadShakeCurve.Linear;
		NullMask = 0;
	}
}
