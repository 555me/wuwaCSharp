namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICameraOffsetInMovementDirectionT
{
	public float MinInterpolationSpeed { get; set; }

	public float MaxInterpolationSpeed { get; set; }

	public float OffsetDistance1 { get; set; }

	public float OffsetDistance2 { get; set; }

	public IBaseCurveT OffsetCurve { get; set; }

	public int CenteringWaitTime { get; set; }

	public int StartupWaitTime { get; set; }

	public byte NullMask { get; set; }

	public ICameraOffsetInMovementDirectionT()
	{
		MinInterpolationSpeed = 0f;
		MaxInterpolationSpeed = 0f;
		OffsetDistance1 = 0f;
		OffsetDistance2 = 0f;
		OffsetCurve = null;
		CenteringWaitTime = 0;
		StartupWaitTime = 0;
		NullMask = 0;
	}
}
