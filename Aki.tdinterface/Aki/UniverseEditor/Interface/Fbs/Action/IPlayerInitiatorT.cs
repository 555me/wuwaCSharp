namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayerInitiatorT
{
	public ENpcGroupPerformInitiatorType Type { get; set; }

	public IPlayerInitiatorT()
	{
		Type = ENpcGroupPerformInitiatorType.Player;
	}
}
