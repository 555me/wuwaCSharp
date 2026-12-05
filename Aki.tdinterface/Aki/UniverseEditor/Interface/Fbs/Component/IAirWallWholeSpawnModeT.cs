namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAirWallWholeSpawnModeT
{
	public EAirWallSpawnMode Type { get; set; }

	public TAirWallSpawnStyleUnion SpawnStyle { get; set; }

	public float Thickness { get; set; }

	public float Height { get; set; }

	public float Depth { get; set; }

	public IAirWallWholeSpawnModeT()
	{
		Type = EAirWallSpawnMode.Whole;
		SpawnStyle = null;
		Thickness = 0f;
		Height = 0f;
		Depth = 0f;
	}
}
