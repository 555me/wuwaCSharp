namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAirPassageMoveLimitT
{
	public float DirectionAngleLimit { get; set; }

	public float EdgeLimitCurveFactor { get; set; }

	public IAirPassageMoveLimitT()
	{
		DirectionAngleLimit = 0f;
		EdgeLimitCurveFactor = 0f;
	}
}
