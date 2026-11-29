using UnrealEngine;

public class TipsSplineActorData(int id, int pbDataId)
{
	public int Id = id;

	public int PbDataId = pbDataId;

	public TsGameSplineActor? Actor;

	public USplineComponent? SplineComp;
}
