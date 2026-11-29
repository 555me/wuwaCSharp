namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBlackCatWarningT
{
	public ECommonTipType Type { get; set; }

	public string WarningText { get; set; }

	public IBlackCatWarningT()
	{
		Type = ECommonTipType.ChallengeCondition;
		WarningText = null;
	}
}
