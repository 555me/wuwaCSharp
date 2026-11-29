namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcGroupPerformInitiatorTypeT
{
	public ENpcGroupPerformInitiatorType Type { get; set; }

	public INpcGroupPerformInitiatorTypeT()
	{
		Type = ENpcGroupPerformInitiatorType.Player;
	}
}
