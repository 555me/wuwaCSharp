namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDreamlessWarningT
{
	public ECommonTipType Type { get; set; }

	public string WarningText { get; set; }

	public IDreamlessWarningT()
	{
		Type = ECommonTipType.ChallengeCondition;
		WarningText = null;
	}
}
