namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITrapDefenseTipT
{
	public ECommonTipType Type { get; set; }

	public string MainText { get; set; }

	public ETrapDefenseTipType TipType { get; set; }

	public ITrapDefenseTipT()
	{
		Type = ECommonTipType.ChallengeCondition;
		MainText = null;
		TipType = ETrapDefenseTipType.OpenNewAreaTip;
	}
}
