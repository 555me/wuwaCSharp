namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAiFollowerSlideRailEndT
{
	public ESlideRailEndType Type { get; set; }

	public int AiEntityId { get; set; }

	public IAiFollowerSlideRailEndT()
	{
		Type = ESlideRailEndType.Player;
		AiEntityId = 0;
	}
}
