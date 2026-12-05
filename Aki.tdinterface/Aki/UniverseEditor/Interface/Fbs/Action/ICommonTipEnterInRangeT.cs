namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonTipEnterInRangeT
{
	public ECommonTipType Type { get; set; }

	public string TidText { get; set; }

	public ICommonTipEnterInRangeT()
	{
		Type = ECommonTipType.ChallengeCondition;
		TidText = null;
	}
}
