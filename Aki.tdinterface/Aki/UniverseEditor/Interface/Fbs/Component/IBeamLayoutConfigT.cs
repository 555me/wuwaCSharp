namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBeamLayoutConfigT
{
	public EBeamLayoutType Type { get; set; }

	public IBeamLayoutConfigT()
	{
		Type = EBeamLayoutType.BeamWall;
	}
}
