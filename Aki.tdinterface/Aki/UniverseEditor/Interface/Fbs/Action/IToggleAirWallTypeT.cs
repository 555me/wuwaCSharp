namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IToggleAirWallTypeT
{
	public EToggleAirWall Type { get; set; }

	public IToggleAirWallTypeT()
	{
		Type = EToggleAirWall.Open;
	}
}
