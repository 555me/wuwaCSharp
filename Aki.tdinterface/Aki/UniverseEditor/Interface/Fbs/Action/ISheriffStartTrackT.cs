namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISheriffStartTrackT
{
	public ECommonTipType Type { get; set; }

	public int AnomalyId { get; set; }

	public ISheriffStartTrackT()
	{
		Type = ECommonTipType.ChallengeCondition;
		AnomalyId = 0;
	}
}
