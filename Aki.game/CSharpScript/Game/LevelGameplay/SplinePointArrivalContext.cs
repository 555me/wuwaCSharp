namespace CSharpScript.Game.LevelGamePlay;

public class SplinePointArrivalContext : GeneralContext
{
	public int EntityId;

	public int SplineId;

	public int PointIndex;

	public SplinePointArrivalContext()
	{
		Type = EGeneralContextType.SplinePointArrival;
	}

	public override void Reset()
	{
		base.Reset();
		EntityId = 0;
		SplineId = 0;
		PointIndex = 0;
	}

	public static SplinePointArrivalContext Create(int entityId, int splineId, int pointIndex)
	{
		SplinePointArrivalContext obj = GeneralContext.GetObj(EGeneralContextType.SplinePointArrival, null, () => new SplinePointArrivalContext()) as SplinePointArrivalContext;
		obj.EntityId = entityId;
		obj.SplineId = splineId;
		obj.PointIndex = pointIndex;
		return obj;
	}
}
