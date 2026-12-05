namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAxisLockScreenConfigT
{
	public float TriggerAngle { get; set; }

	public float FadeInTime { get; set; }

	public float FadeOutTime { get; set; }

	public IAxisLockScreenConfigT()
	{
		TriggerAngle = 0f;
		FadeInTime = 0f;
		FadeOutTime = 0f;
	}
}
