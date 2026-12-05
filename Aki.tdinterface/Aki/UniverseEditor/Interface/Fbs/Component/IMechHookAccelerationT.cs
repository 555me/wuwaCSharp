namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMechHookAccelerationT
{
	public int MaxSpeed { get; set; }

	public string SpeedSampleCurve { get; set; }

	public IMechHookAccelerationT()
	{
		MaxSpeed = 0;
		SpeedSampleCurve = null;
	}
}
