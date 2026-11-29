namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPhotographicTipT
{
	public ECommonTipType Type { get; set; }

	public string MainText { get; set; }

	public IPhotographicTipT()
	{
		Type = ECommonTipType.ChallengeCondition;
		MainText = null;
	}
}
