namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonTipTriggerDelegationT
{
	public ECommonTipType Type { get; set; }

	public string TidMainText { get; set; }

	public string TidSubText { get; set; }

	public ICommonTipTriggerDelegationT()
	{
		Type = ECommonTipType.ChallengeCondition;
		TidMainText = null;
		TidSubText = null;
	}
}
