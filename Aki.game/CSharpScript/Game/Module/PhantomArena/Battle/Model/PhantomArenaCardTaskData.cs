using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Model;

public class PhantomArenaCardTaskData
{
	private List<PhantomBattleFourTaskInfo> TaskInfoList = new List<PhantomBattleFourTaskInfo>();

	private bool IsAllFinishInternal;

	public int FinishTaskNum;

	public bool IsExecuteFourCostLogic;

	public int TaskCardConfigId;

	public bool IsOwn { get; private set; }

	public bool IsAllFinish => IsAllFinishInternal;

	public int AllTaskNum => TaskInfoList.Count;

	public PhantomArenaCardTaskData(bool isOwn)
	{
		IsOwn = isOwn;
	}

	public void SetTaskData(PhantomBattleGamerFourCTaskInfo data)
	{
		TaskInfoList = new List<PhantomBattleFourTaskInfo>((IEnumerable<PhantomBattleFourTaskInfo>)data.PhantomBattleFourTaskInfos);
		IsAllFinishInternal = data.IsFinish;
		TaskCardConfigId = data.CardConfId;
		FinishTaskNum = 0;
		foreach (PhantomBattleFourTaskInfo taskInfo in TaskInfoList)
		{
			if (taskInfo.IsFinish)
			{
				FinishTaskNum++;
			}
		}
		EventSystem.Instance.Emit(EEventName.NotifyCardTaskData, IsOwn);
	}

	public int GetConditionDescCurrentProgress(int conditionId)
	{
		int result = 0;
		foreach (PhantomBattleFourTaskInfo taskInfo in TaskInfoList)
		{
			if (taskInfo.ConditionId == conditionId)
			{
				result = taskInfo.CurProgress;
			}
		}
		return result;
	}
}
