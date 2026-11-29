namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckSyncLevelPlayCompleteNumberT
{
	public ECondition Type { get; set; }

	public int SyncId { get; set; }

	public ECompare Compare { get; set; }

	public int Number { get; set; }

	public ICheckSyncLevelPlayCompleteNumberT()
	{
		Type = ECondition.CompareVar;
		SyncId = 0;
		Compare = ECompare.Eq;
		Number = 0;
	}
}
