namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBeamLayoutConfigWallT
{
	public EBeamLayoutType Type { get; set; }

	public int Count { get; set; }

	public float Distance { get; set; }

	public IBeamLayoutConfigWallT()
	{
		Type = EBeamLayoutType.BeamWall;
		Count = 0;
		Distance = 0f;
	}
}
