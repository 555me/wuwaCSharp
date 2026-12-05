namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisionSettlementTipT
{
	public ECommonTipType Type { get; set; }

	public string TidMainText { get; set; }

	public string TidSubText { get; set; }

	public IVisionSettlementTipT()
	{
		Type = ECommonTipType.ChallengeCondition;
		TidMainText = null;
		TidSubText = null;
	}
}
