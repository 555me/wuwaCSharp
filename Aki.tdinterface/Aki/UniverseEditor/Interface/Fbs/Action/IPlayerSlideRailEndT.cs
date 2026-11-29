namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayerSlideRailEndT
{
	public ESlideRailEndType Type { get; set; }

	public IPlayerSlideRailEndT()
	{
		Type = ESlideRailEndType.Player;
	}
}
