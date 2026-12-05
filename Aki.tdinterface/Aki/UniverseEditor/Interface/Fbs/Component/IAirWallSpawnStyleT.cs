namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAirWallSpawnStyleT
{
	public EAirWallSpawnStyle Type { get; set; }

	public IAirWallSpawnStyleT()
	{
		Type = EAirWallSpawnStyle.AlongSpline;
	}
}
