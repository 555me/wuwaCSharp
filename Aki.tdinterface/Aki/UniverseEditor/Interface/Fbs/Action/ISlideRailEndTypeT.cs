namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISlideRailEndTypeT
{
	public ESlideRailEndType Type { get; set; }

	public ISlideRailEndTypeT()
	{
		Type = ESlideRailEndType.Player;
	}
}
