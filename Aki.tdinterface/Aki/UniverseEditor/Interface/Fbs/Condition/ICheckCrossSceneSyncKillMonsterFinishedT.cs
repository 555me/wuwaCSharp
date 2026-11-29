namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckCrossSceneSyncKillMonsterFinishedT
{
	public ECondition Type { get; set; }

	public int SyncId { get; set; }

	public int EntityBundleId { get; set; }

	public ECompare Compare { get; set; }

	public ICheckCrossSceneSyncKillMonsterFinishedT()
	{
		Type = ECondition.CompareVar;
		SyncId = 0;
		EntityBundleId = 0;
		Compare = ECompare.Eq;
	}
}
