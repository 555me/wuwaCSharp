namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAirWallAlongSplineStyleT
{
	public EAirWallSpawnStyle Type { get; set; }

	public EAirWallAlignType AlignType { get; set; }

	public IAirWallCoverT Cover { get; set; }

	public IAirWallAlongSplineStyleT()
	{
		Type = EAirWallSpawnStyle.AlongSpline;
		AlignType = EAirWallAlignType.Center;
		Cover = null;
	}
}
