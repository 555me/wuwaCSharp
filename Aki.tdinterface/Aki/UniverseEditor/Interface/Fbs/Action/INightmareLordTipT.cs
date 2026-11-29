namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INightmareLordTipT
{
	public ECommonTipType Type { get; set; }

	public string TidMainText { get; set; }

	public string TidSubText { get; set; }

	public INightmareLordTipT()
	{
		Type = ECommonTipType.ChallengeCondition;
		TidMainText = null;
		TidSubText = null;
	}
}
