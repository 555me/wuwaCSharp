namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHitTimeScaleRatioT
{
	public float TimeRatio { get; set; }

	public float MaxExtraTime { get; set; }

	public float ValueRatio { get; set; }

	public byte NullMask { get; set; }

	public IHitTimeScaleRatioT()
	{
		TimeRatio = 0f;
		MaxExtraTime = 0f;
		ValueRatio = 0f;
		NullMask = 0;
	}
}
