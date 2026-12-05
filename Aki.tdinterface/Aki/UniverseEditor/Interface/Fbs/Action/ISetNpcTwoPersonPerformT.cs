namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetNpcTwoPersonPerformT
{
	public ENpcGroupPerformType Type { get; set; }

	public IPlayerInitiatorT Initiator { get; set; }

	public int Target { get; set; }

	public string GroupPerformMark { get; set; }

	public ENpcGroupPerformNpcType NpcType { get; set; }

	public EWaitInteractNpcMontageWaitType WaitInteractNpcType { get; set; }

	public byte NullMask { get; set; }

	public ISetNpcTwoPersonPerformT()
	{
		Type = ENpcGroupPerformType.HandInHand;
		Initiator = null;
		Target = 0;
		GroupPerformMark = null;
		NpcType = ENpcGroupPerformNpcType.LevelBCommonMale;
		WaitInteractNpcType = EWaitInteractNpcMontageWaitType.WaitForMontage;
		NullMask = 0;
	}
}
