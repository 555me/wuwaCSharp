namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonTipReachChallengeT
{
	public ECommonTipType Type { get; set; }

	public string TidMainText { get; set; }

	public ICommonTipReachChallengeT()
	{
		Type = ECommonTipType.ChallengeCondition;
		TidMainText = null;
	}
}
