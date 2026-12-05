namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IGreatSwordChallengeT
{
	public ECommonTipType Type { get; set; }

	public string MainText { get; set; }

	public string SubText { get; set; }

	public IGreatSwordChallengeT()
	{
		Type = ECommonTipType.ChallengeCondition;
		MainText = null;
		SubText = null;
	}
}
