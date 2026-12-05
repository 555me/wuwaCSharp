using System.Collections.Generic;

public class BattlePassTaskData
{
	public List<TItem> RewardItemList = new List<TItem>();

	public int TaskId;

	public EBattlePassTaskState TaskState = EBattlePassTaskState.Running;

	public EBattlePassTaskUpdateState UpdateType;

	public int CurrentProgress;

	public int TargetProgress;

	public int Exp;

	public int? SkipId;
}
