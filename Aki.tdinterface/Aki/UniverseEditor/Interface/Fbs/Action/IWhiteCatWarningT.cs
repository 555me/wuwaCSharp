namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IWhiteCatWarningT
{
	public ECommonTipType Type { get; set; }

	public string WarningText { get; set; }

	public IWhiteCatWarningT()
	{
		Type = ECommonTipType.ChallengeCondition;
		WarningText = null;
	}
}
