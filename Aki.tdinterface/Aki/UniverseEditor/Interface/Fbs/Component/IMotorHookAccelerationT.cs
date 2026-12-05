namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMotorHookAccelerationT
{
	public int MaxSpeed { get; set; }

	public string SpeedSampleCurve { get; set; }

	public IMotorHookAccelerationT()
	{
		MaxSpeed = 0;
		SpeedSampleCurve = null;
	}
}
