namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckSheriffUnlockEndingT
{
	public ECondition Type { get; set; }

	public int AnomalyId { get; set; }

	public int EndingId { get; set; }

	public ICheckSheriffUnlockEndingT()
	{
		Type = ECondition.CompareVar;
		AnomalyId = 0;
		EndingId = 0;
	}
}
