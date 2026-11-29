namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetNpcHuggingBearPerformT
{
	public ENpcGroupPerformType Type { get; set; }

	public IPlayerInitiatorT Initiator { get; set; }

	public int Target { get; set; }

	public ENpcGroupPerformNpcType NpcType { get; set; }

	public ISetNpcHuggingBearPerformT()
	{
		Type = ENpcGroupPerformType.HandInHand;
		Initiator = null;
		Target = 0;
		NpcType = ENpcGroupPerformNpcType.LevelBCommonMale;
	}
}
