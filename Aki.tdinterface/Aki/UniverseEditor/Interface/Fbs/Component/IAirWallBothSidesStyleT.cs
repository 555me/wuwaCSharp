namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAirWallBothSidesStyleT
{
	public EAirWallSpawnStyle Type { get; set; }

	public float GapWidth { get; set; }

	public IAirWallBothSidesStyleT()
	{
		Type = EAirWallSpawnStyle.AlongSpline;
		GapWidth = 0f;
	}
}
