using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class GuessJokerRoundPlayStage(GuessJokerStageFsm stageFsm) : GuessJokerStageBase(stageFsm)
{
	protected List<GuessJokerTaskBase> TaskList = new List<GuessJokerTaskBase>();

	protected GuessJokerTaskBase? CurrentTask;

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.GuessJokerCardUpdateTaskData, (Action)OnGuessJokerCardUpdateTaskData);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.GuessJokerCardUpdateTaskData, (Action)OnGuessJokerCardUpdateTaskData);
	}

	protected override void OnEnter()
	{
		Log.Instance.Info((ELogModule)322, (ELogAuthor)79, "RoundPlay Stage OnEnter", default(ReadOnlySpan<(string, object)>));
		InitTaskList();
		TryExecuteTask();
	}

	protected override void OnTick(float deltaTime)
	{
		if (CurrentTask != null)
		{
			CurrentTask.Tick(deltaTime);
			if (CurrentTask.IsFinished())
			{
				TaskList.RemoveAt(0);
				CurrentTask = null;
				TryExecuteTask();
			}
		}
	}

	private void InitTaskList()
	{
		UpdateTaskList();
		Log.Instance.Info((ELogModule)322, (ELogAuthor)79, $"RoundPlay Stage InitTaskList: {TaskList.Count}", default(ReadOnlySpan<(string, object)>));
	}

	private void UpdateTaskList()
	{
		List<JokerGuessOp> taskDataList = GuessJokerGamePlayModel.Instance.GetTaskDataList();
		for (int i = 0; i < taskDataList.Count; i++)
		{
			JokerGuessOp taskData = taskDataList[i];
			GuessJokerTaskBase guessJokerTaskBase = CreateTaskData(taskData);
			if (guessJokerTaskBase != null)
			{
				TaskList.Add(guessJokerTaskBase);
			}
		}
	}

	private void OnGuessJokerCardUpdateTaskData()
	{
		UpdateTaskList();
		TryExecuteTask();
	}

	private void TryExecuteTask()
	{
		if (CurrentTask == null && TaskList.Count != 0)
		{
			CurrentTask = TaskList[0];
			CurrentTask.Execute();
			List<string> list = new List<string>();
			for (int i = 0; i < TaskList.Count; i++)
			{
				list.Add(TaskList[i].GetType().Name);
			}
			Log.Instance.Info((ELogModule)322, (ELogAuthor)79, "猜鬼牌待执行Task列表: " + string.Join(", ", list), default(ReadOnlySpan<(string, object)>));
		}
	}

	public GuessJokerTaskBase? CreateTaskData(JokerGuessOp taskData)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected I4, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		GuessJokerTaskBase result = null;
		JokerActionType opType = taskData.OpType;
		switch ((int)opType)
		{
		case 0:
			result = new GuessJokerRoundStartTask(taskData.NewRoundAction);
			break;
		case 1:
			result = ExecuteDrawTaskData(taskData.DrawAction);
			break;
		case 2:
			result = ExecutePlayCardTaskData(taskData.PlayAction);
			break;
		case 3:
			result = ExecuteTriggerSkillTaskData(taskData.SkillTriggerAction);
			break;
		case 4:
			result = new GuessJokerSkillExecuteTask(taskData.SkillExecAction);
			break;
		case 6:
			result = new GuessJokerUpdateHpTask(taskData.HpRefreshAction);
			break;
		case 5:
			result = new GuessJokerSettleTask(taskData.Winner);
			break;
		case 7:
			result = new GuessJokerAiCheckCardTask(taskData.DisPlayAction);
			break;
		}
		return result;
	}

	private GuessJokerTaskBase ExecuteDrawTaskData(JokerGuessDrawCardAction taskData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (GuessJokerUtils.ServerPlayerTransToClient(taskData.Drawer) == EGuessJokerPlayerType.Me)
		{
			return new GuessJokerPlayerDrawCardTask();
		}
		return new GuessJokerAiDrawCardTask(taskData);
	}

	private GuessJokerTaskBase ExecutePlayCardTaskData(JokerGuessPlayCardAction taskData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (GuessJokerUtils.ServerPlayerTransToClient(taskData.PlayActor) == EGuessJokerPlayerType.Me)
		{
			return new GuessJokerPlayerPlayCardTask();
		}
		return new GuessJokerAiPlayCardTask(taskData);
	}

	private GuessJokerTaskBase ExecuteTriggerSkillTaskData(JokerGuessSkillTriggerAction taskData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (GuessJokerUtils.ServerPlayerTransToClient(taskData.Owner) == EGuessJokerPlayerType.Me)
		{
			return new GuessJokerPlayerSkillTriggerTask(taskData);
		}
		return new GuessJokerAiSkillTriggerTask(taskData);
	}
}
