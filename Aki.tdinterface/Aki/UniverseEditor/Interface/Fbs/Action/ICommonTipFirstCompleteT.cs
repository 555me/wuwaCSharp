namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonTipFirstCompleteT
{
	public ECommonTipType Type { get; set; }

	public string TidText { get; set; }

	public ICommonTipFirstCompleteT()
	{
		Type = ECommonTipType.ChallengeCondition;
		TidText = null;
	}
}
