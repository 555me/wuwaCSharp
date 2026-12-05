namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISlashAndTowerTipT
{
	public ECommonTipType Type { get; set; }

	public string WarningText { get; set; }

	public ISlashAndTowerTipT()
	{
		Type = ECommonTipType.ChallengeCondition;
		WarningText = null;
	}
}
