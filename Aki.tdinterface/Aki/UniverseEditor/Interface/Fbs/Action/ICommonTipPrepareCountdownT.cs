namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonTipPrepareCountdownT
{
	public ECommonTipType Type { get; set; }

	public ICommonTipPrepareCountdownT()
	{
		Type = ECommonTipType.ChallengeCondition;
	}
}
