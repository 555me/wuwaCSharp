namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonTipChallengeConditionT
{
	public ECommonTipType Type { get; set; }

	public string TidMainText { get; set; }

	public string TidSubText { get; set; }

	public ICommonTipChallengeConditionT()
	{
		Type = ECommonTipType.ChallengeCondition;
		TidMainText = null;
		TidSubText = null;
	}
}
