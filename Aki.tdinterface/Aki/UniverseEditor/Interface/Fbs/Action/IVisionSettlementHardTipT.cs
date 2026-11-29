namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisionSettlementHardTipT
{
	public ECommonTipType Type { get; set; }

	public string TidMainText { get; set; }

	public string TidSubText { get; set; }

	public IVisionSettlementHardTipT()
	{
		Type = ECommonTipType.ChallengeCondition;
		TidMainText = null;
		TidSubText = null;
	}
}
