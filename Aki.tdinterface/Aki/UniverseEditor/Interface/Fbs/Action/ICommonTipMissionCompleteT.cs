namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonTipMissionCompleteT
{
	public ECommonTipType Type { get; set; }

	public string TidMainText { get; set; }

	public string TidSubText { get; set; }

	public ICommonTipMissionCompleteT()
	{
		Type = ECommonTipType.ChallengeCondition;
		TidMainText = null;
		TidSubText = null;
	}
}
