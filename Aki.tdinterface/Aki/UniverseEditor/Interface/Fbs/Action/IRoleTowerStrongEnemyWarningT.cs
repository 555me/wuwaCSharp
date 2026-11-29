namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRoleTowerStrongEnemyWarningT
{
	public ECommonTipType Type { get; set; }

	public string TidMainText { get; set; }

	public IRoleTowerStrongEnemyWarningT()
	{
		Type = ECommonTipType.ChallengeCondition;
		TidMainText = null;
	}
}
