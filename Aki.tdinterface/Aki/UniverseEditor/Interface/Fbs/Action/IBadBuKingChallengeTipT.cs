namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBadBuKingChallengeTipT
{
	public ECommonTipType Type { get; set; }

	public string WarningText { get; set; }

	public IBadBuKingChallengeTipT()
	{
		Type = ECommonTipType.ChallengeCondition;
		WarningText = null;
	}
}
