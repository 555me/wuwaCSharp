namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICloseAirWallT
{
	public EToggleAirWall Type { get; set; }

	public ICloseAirWallT()
	{
		Type = EToggleAirWall.Open;
	}
}
