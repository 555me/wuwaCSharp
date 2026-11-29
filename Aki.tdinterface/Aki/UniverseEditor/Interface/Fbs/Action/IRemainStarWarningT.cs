namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRemainStarWarningT
{
	public ECommonTipType Type { get; set; }

	public string WarningText { get; set; }

	public IRemainStarWarningT()
	{
		Type = ECommonTipType.ChallengeCondition;
		WarningText = null;
	}
}
