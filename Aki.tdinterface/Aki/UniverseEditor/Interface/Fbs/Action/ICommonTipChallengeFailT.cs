namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonTipChallengeFailT
{
	public ECommonTipType Type { get; set; }

	public string TidMainText { get; set; }

	public ICommonTipChallengeFailT()
	{
		Type = ECommonTipType.ChallengeCondition;
		TidMainText = null;
	}
}
