namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetNpcSupportedWalkingPerformT
{
	public ENpcGroupPerformType Type { get; set; }

	public IPlayerInitiatorT Initiator { get; set; }

	public int Target { get; set; }

	public ISetNpcSupportedWalkingPerformT()
	{
		Type = ENpcGroupPerformType.HandInHand;
		Initiator = null;
		Target = 0;
	}
}
