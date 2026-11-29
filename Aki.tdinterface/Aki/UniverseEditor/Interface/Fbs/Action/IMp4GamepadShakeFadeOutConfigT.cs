namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMp4GamepadShakeFadeOutConfigT
{
	public float FadeOutTime { get; set; }

	public EMp4GamepadShakeCurve FadeOutCurve { get; set; }

	public byte NullMask { get; set; }

	public IMp4GamepadShakeFadeOutConfigT()
	{
		FadeOutTime = 0f;
		FadeOutCurve = EMp4GamepadShakeCurve.Linear;
		NullMask = 0;
	}
}
