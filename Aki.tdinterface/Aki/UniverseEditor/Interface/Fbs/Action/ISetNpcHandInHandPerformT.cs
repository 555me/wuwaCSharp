namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetNpcHandInHandPerformT
{
	public ENpcGroupPerformType Type { get; set; }

	public IHandInHandInitiatorT Initiator { get; set; }

	public int Follower { get; set; }

	public ISetNpcHandInHandPerformT()
	{
		Type = ENpcGroupPerformType.HandInHand;
		Initiator = null;
		Follower = 0;
	}
}
