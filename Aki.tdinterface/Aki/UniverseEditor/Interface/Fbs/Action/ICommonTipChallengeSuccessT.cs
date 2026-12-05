namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonTipChallengeSuccessT
{
	public ECommonTipType Type { get; set; }

	public string TidMainText { get; set; }

	public ICommonTipChallengeSuccessT()
	{
		Type = ECommonTipType.ChallengeCondition;
		TidMainText = null;
	}
}
