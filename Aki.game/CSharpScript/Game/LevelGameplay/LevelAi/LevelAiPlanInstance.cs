using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelAi;

public class LevelAiPlanInstance
{
	private ELevelAiPlanInstanceStatus Status;

	private CharacterPlanComponent? OwnerComponent;

	private readonly List<LevelAiPlanStepId> CurrentlyExecutingStepIds = new List<LevelAiPlanStepId>();

	private readonly List<LevelAiPlanStepId> PendingExecutionStepIds = new List<LevelAiPlanStepId>();

	private readonly List<LevelAiPlanStepId> CurrentlyAbortingStepIds = new List<LevelAiPlanStepId>();

	private LevelAiPlan? CurrentPlan;

	private LevelAiPlanner? CurrentPlanner;

	private bool CurrentPlanStartedExecution;

	private readonly bool Loop = true;

	private LevelAiPlan? SavedPlan;

	public void Initialize(CharacterPlanComponent ownerComponent)
	{
		OwnerComponent = ownerComponent;
	}

	public bool IsPlanning()
	{
		return CurrentPlanner != null;
	}

	public bool HasPlan()
	{
		if (CurrentPlan != null)
		{
			return CurrentPlanStartedExecution;
		}
		return false;
	}

	public bool HasActiveTasks()
	{
		if (CurrentlyExecutingStepIds.Count <= 0 && PendingExecutionStepIds.Count <= 0)
		{
			return CurrentlyAbortingStepIds.Count > 0;
		}
		return true;
	}

	public bool HasActivePlan()
	{
		if (HasPlan())
		{
			return HasActiveTasks();
		}
		return false;
	}

	public bool CanLoop()
	{
		if (Loop)
		{
			return !OwnerComponent.Paused;
		}
		return false;
	}

	public void Start()
	{
		if (Status != ELevelAiPlanInstanceStatus.InProgress)
		{
			Status = ELevelAiPlanInstanceStatus.InProgress;
			SavedPlan = null;
			ClearCurrentPlan();
			CancelActivePlanning();
			StartPlanning();
		}
	}

	public void Tick(float deltaTime)
	{
		if (Status == ELevelAiPlanInstanceStatus.InProgress && !HasActivePlan() && !IsPlanning())
		{
			StartPlanning();
		}
		if (Status == ELevelAiPlanInstanceStatus.InProgress && !HasActivePlan() && IsPlanning())
		{
			CurrentPlanner.DoPlanning();
		}
		if (HasActivePlan())
		{
			TickCurrentPlan(deltaTime);
		}
	}

	public void Stop()
	{
		if (Status == ELevelAiPlanInstanceStatus.InProgress)
		{
			CancelActivePlanning();
			AbortCurrentPlan();
		}
	}

	public void Pause()
	{
		if (Status == ELevelAiPlanInstanceStatus.InProgress)
		{
			if (!IsPlanning() && HasActiveTasks())
			{
				SavedPlan = CurrentPlan;
			}
			CancelActivePlanning();
			AbortCurrentPlan();
		}
	}

	public void Resume()
	{
		if (Status != ELevelAiPlanInstanceStatus.InProgress)
		{
			Status = ELevelAiPlanInstanceStatus.InProgress;
			ClearCurrentPlan();
			CancelActivePlanning();
			if (CanReuseSavedPlan())
			{
				StartPlanExecution(SavedPlan);
			}
			else
			{
				StartPlanning();
			}
			SavedPlan = null;
		}
	}

	public bool RecheckCurrentPlan()
	{
		List<LevelAiPlanStepId> list = null;
		if (CurrentPlanStartedExecution)
		{
			list = new List<LevelAiPlanStepId>(CurrentlyExecutingStepIds);
		}
		else
		{
			list = new List<LevelAiPlanStepId>();
			GetNextStepsInCurrentPlan(list, new LevelAiPlanStepId(0), bIsExecutingPlan: false);
		}
		while (list.Count > 0)
		{
			LevelAiPlanStepId planStepId = ListExtensions.Pop<LevelAiPlanStepId>((IList<LevelAiPlanStepId>)list);
			if (!UpdateSubNodes(planStepId, bCheckConditionsExecution: false, bCheckConditionsRecheck: true))
			{
				return false;
			}
		}
		return true;
	}

	public void RePlan()
	{
		if (Status == ELevelAiPlanInstanceStatus.InProgress)
		{
			AbortCurrentPlan();
			if (!IsPlanning())
			{
				StartPlanning();
			}
		}
	}

	public void AbortCurrentPlan()
	{
		if (!HasPlan())
		{
			return;
		}
		for (int num = PendingExecutionStepIds.Count - 1; num >= 0; num--)
		{
			LevelAiPlanStepId planStepId = PendingExecutionStepIds[num];
			PendingExecutionStepIds.RemoveAt(num);
			FinishSubNodesAtPlanStep(planStepId, ELevelAiNodeResult.Aborted);
		}
		if (CurrentlyExecutingStepIds.Count > 0)
		{
			for (int num2 = CurrentlyExecutingStepIds.Count - 1; num2 >= 0; num2--)
			{
				AbortExecutingPlanStep(CurrentlyExecutingStepIds[num2]);
			}
		}
		else
		{
			OnPlanAbortFinished();
		}
	}

	public void CancelActivePlanning()
	{
		if (IsPlanning())
		{
			CurrentPlanner.CancelPlanning();
			if (CurrentPlanner != null)
			{
				CurrentPlanner.Clear();
				CurrentPlanner = null;
			}
		}
	}

	private void StartPlanning()
	{
		if (IsPlanning())
		{
			Log.Instance.Error((ELogModule)96, (ELogAuthor)30, "[StartPlanning] 规划中，重复调用", default(ReadOnlySpan<(string, object)>));
		}
		else if (OwnerComponent != null && OwnerComponent.GetCurrentLevelAiAsset() != null)
		{
			CurrentPlanner = new LevelAiPlanner();
			CurrentPlanner.SetUp(OwnerComponent.GetCurrentLevelAiAsset(), OwnerComponent);
			CurrentPlanner.OnPlanningFinished = OnPlanningTaskFinished;
			CurrentPlanner.StartPlanning();
		}
	}

	private void OnPlanningTaskFinished(LevelAiPlanner sender, LevelAiPlan producedPlan)
	{
		if (OwnerComponent == null || sender != CurrentPlanner)
		{
			return;
		}
		bool wasCanceled = sender.WasCanceled;
		sender.Clear();
		CurrentPlanner = null;
		if (wasCanceled)
		{
			Stop();
		}
		else
		{
			if (Status != ELevelAiPlanInstanceStatus.InProgress)
			{
				return;
			}
			if (producedPlan != null)
			{
				if (!StartPlanExecution(producedPlan))
				{
					Stop();
				}
			}
			else
			{
				Stop();
			}
		}
	}

	private bool StartPlanExecution(LevelAiPlan plan)
	{
		if (plan == null)
		{
			return false;
		}
		if (OwnerComponent == null || OwnerComponent.GetCurrentLevelAiAsset() == null)
		{
			return false;
		}
		InitializeCurrentPlan(plan);
		if (!RecheckCurrentPlan())
		{
			ClearCurrentPlan();
			return false;
		}
		bool flag = GetNextStepsInCurrentPlan(PendingExecutionStepIds, new LevelAiPlanStepId(0)) > 0;
		CurrentPlanStartedExecution = true;
		if (flag)
		{
			StartTasksExecution();
		}
		else
		{
			OnPlanExecutionSuccessfullyFinished();
		}
		return true;
	}

	private void StartTasksExecution()
	{
		List<LevelAiPlanStepId> list = new List<LevelAiPlanStepId>();
		while (PendingExecutionStepIds.Count > 0)
		{
			LevelAiPlanStepId levelAiPlanStepId = PendingExecutionStepIds[0];
			if (levelAiPlanStepId != null && !list.Contains(levelAiPlanStepId))
			{
				PendingExecutionStepIds.RemoveAt(0);
				StartExecuteTask(levelAiPlanStepId);
				list.Add(levelAiPlanStepId);
				continue;
			}
			break;
		}
	}

	private ELevelAiNodeResult StartExecuteTask(LevelAiPlanStepId planStepId)
	{
		if (!HasPlan())
		{
			Log.Instance.Error((ELogModule)96, (ELogAuthor)30, "[StartExecuteTask] 当前没有规划", default(ReadOnlySpan<(string, object)>));
			return ELevelAiNodeResult.Failed;
		}
		if (!(CurrentPlan.GetStep(planStepId).Node is LevelAiTask levelAiTask))
		{
			Log.Instance.Error((ELogModule)96, (ELogAuthor)30, "[StartExecuteTask] 执行了非Task节点", default(ReadOnlySpan<(string, object)>));
			return ELevelAiNodeResult.Failed;
		}
		List<SubNodesInfo> list = new List<SubNodesInfo>();
		GetSubNodesInCurrentPlanToStart(list, planStepId);
		int num = list.Count - 1;
		while (num >= 0)
		{
			SubNodesInfo subNodesInfo = list[num];
			if (CheckConditionsOfDecorators(subNodesInfo, ELevelAiDecoratorCheckType.PlanExecuting))
			{
				StartSubNodesInSubNodeGroup(subNodesInfo);
				num--;
				continue;
			}
			FinishSubNodesAtPlanStep(planStepId, ELevelAiNodeResult.Aborted);
			AbortCurrentPlan();
			return ELevelAiNodeResult.Failed;
		}
		CurrentlyExecutingStepIds.Add(planStepId);
		ELevelAiNodeResult eLevelAiNodeResult = levelAiTask.WrappedExecuteTask();
		if (eLevelAiNodeResult != ELevelAiNodeResult.InProgress)
		{
			OnTaskFinished(levelAiTask, planStepId, eLevelAiNodeResult);
		}
		return eLevelAiNodeResult;
	}

	private void TickCurrentPlan(float deltaTime)
	{
		StartTasksExecution();
		foreach (LevelAiPlanStepId item in new List<LevelAiPlanStepId>(CurrentlyExecutingStepIds))
		{
			if (CurrentlyExecutingStepIds.Contains(item) && !updateAtPlanStep(item))
			{
				break;
			}
		}
		bool updateAtPlanStep(LevelAiPlanStepId planStepId)
		{
			if (!UpdateSubNodes(planStepId, bCheckConditionsExecution: true, bCheckConditionsRecheck: false))
			{
				AbortCurrentPlan();
				return false;
			}
			GetTaskInCurrentPlan(planStepId).WrappedTickTask(deltaTime);
			return true;
		}
	}

	private bool UpdateSubNodes(LevelAiPlanStepId planStepId, bool bCheckConditionsExecution, bool bCheckConditionsRecheck)
	{
		bool flag = bCheckConditionsExecution | bCheckConditionsRecheck;
		List<SubNodesInfo> list = new List<SubNodesInfo>();
		GetSubNodesInCurrentPlanToTick(list, planStepId);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			SubNodesInfo subNodesInfo = list[num];
			if (flag)
			{
				ELevelAiDecoratorCheckType checkType = (bCheckConditionsRecheck ? ELevelAiDecoratorCheckType.PlanRecheck : ELevelAiDecoratorCheckType.PlanExecuting);
				if (!CheckConditionsOfDecorators(subNodesInfo, checkType))
				{
					return false;
				}
			}
		}
		return true;
	}

	private void AbortExecutingPlanStep(LevelAiPlanStepId planStepId)
	{
		LevelAiTask taskInCurrentPlan = GetTaskInCurrentPlan(planStepId);
		int index = CurrentlyExecutingStepIds.IndexOf(planStepId);
		CurrentlyExecutingStepIds.RemoveAt(index);
		CurrentlyExecutingStepIds.Add(planStepId);
		ELevelAiNodeResult eLevelAiNodeResult = taskInCurrentPlan.WrappedAbortTask();
		if (eLevelAiNodeResult != ELevelAiNodeResult.Aborted)
		{
			Log.Instance.Error((ELogModule)96, (ELogAuthor)30, "[AbortExecutingPlanStep] 失败", default(ReadOnlySpan<(string, object)>));
		}
		else if (eLevelAiNodeResult == ELevelAiNodeResult.Aborted)
		{
			OnTaskFinished(taskInCurrentPlan, planStepId, eLevelAiNodeResult);
		}
	}

	public void OnTaskFinished(LevelAiTask task, LevelAiPlanStepId finishStepId, ELevelAiNodeResult result)
	{
		if (task == null)
		{
			Log.Instance.Error((ELogModule)96, (ELogAuthor)30, "[OnTaskFinished] Task无效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!HasPlan())
		{
			Log.Instance.Error((ELogModule)96, (ELogAuthor)30, "[OnTaskFinished] Plan无效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		task.WrappedOnTaskFinished(result);
		NotifySubLevelStepFinishedIfNeeded(finishStepId, result);
		if (result == ELevelAiNodeResult.Succeeded)
		{
			GetNextStepsInCurrentPlan(PendingExecutionStepIds, finishStepId);
		}
		FinishSubNodesAtPlanStep(finishStepId, result);
		int num = CurrentlyExecutingStepIds.IndexOf(finishStepId);
		if (num >= 0)
		{
			CurrentlyExecutingStepIds.RemoveAt(num);
		}
		switch (result)
		{
		case ELevelAiNodeResult.Succeeded:
			if (!HasActiveTasks())
			{
				OnPlanExecutionSuccessfullyFinished();
			}
			break;
		case ELevelAiNodeResult.Aborted:
		{
			int num2 = CurrentlyAbortingStepIds.IndexOf(finishStepId);
			if (num2 >= 0)
			{
				CurrentlyAbortingStepIds.RemoveAt(num2);
			}
			if (!HasActiveTasks())
			{
				OnPlanAbortFinished();
			}
			break;
		}
		default:
			AbortCurrentPlan();
			break;
		}
	}

	public bool NotifyEventBasedDecoratorCondition(LevelAiDecorator decorator, bool bFinalConditionValue)
	{
		if (!HasActivePlan())
		{
			return false;
		}
		if (!bFinalConditionValue)
		{
			decorator.PrintDescription("[NotifyEventBasedDecoratorCondition] Decorator通知RePlan", default(ReadOnlySpan<(string, object)>));
			RePlan();
			return true;
		}
		return false;
	}

	private void NotifySubLevelStepFinishedIfNeeded(LevelAiPlanStepId finishedStepId, ELevelAiNodeResult result)
	{
		if (CurrentlyExecutingStepIds.Count == 0)
		{
			return;
		}
		LevelAiPlanLevel levelAiPlanLevel = CurrentPlan.Levels[finishedStepId.LevelIndex];
		LevelAiPlanStepId parentStepId = levelAiPlanLevel.ParentStepId;
		bool bFinishedLevel = result == ELevelAiNodeResult.Succeeded && finishedStepId.StepIndex == levelAiPlanLevel.Steps.Count - 1;
		if (!parentStepId.Equal(LevelAiPlanStepId.None))
		{
			LevelAiPlanStep step = CurrentPlan.GetStep(parentStepId);
			if (step.Node != null && step.Node.OnSubLevelStepFinished(this, parentStepId, finishedStepId, result, bFinishedLevel))
			{
				NotifySubLevelStepFinishedIfNeeded(parentStepId, result);
			}
		}
	}

	private void OnPlanAbortFinished()
	{
		if (CanLoop())
		{
			Status = ELevelAiPlanInstanceStatus.InProgress;
		}
		else
		{
			Status = ELevelAiPlanInstanceStatus.Failed;
		}
		ClearCurrentPlan();
	}

	private void OnPlanExecutionSuccessfullyFinished()
	{
		if (CanLoop())
		{
			Status = ELevelAiPlanInstanceStatus.InProgress;
		}
		else
		{
			Status = ELevelAiPlanInstanceStatus.Succeeded;
		}
		ClearCurrentPlan();
	}

	private void InitializeCurrentPlan(LevelAiPlan newPlan)
	{
		if (CurrentPlan != null)
		{
			Log.Instance.Error((ELogModule)96, (ELogAuthor)30, "[OnPlanningTaskFinished] 初始化规划失败，当前规划正在运行", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CurrentPlan = newPlan;
		foreach (LevelAiPlanLevel level in CurrentPlan.Levels)
		{
			foreach (LevelAiPlanStep step in level.Steps)
			{
				step.SubNodesInfo.SubDecorators.Clear();
				foreach (LevelAiDecorator decorator in step.Node.Decorators)
				{
					step.SubNodesInfo.SubDecorators.Add(decorator);
				}
			}
		}
	}

	private void ClearCurrentPlan()
	{
		if (CurrentPlan != null)
		{
			foreach (LevelAiPlanLevel level in CurrentPlan.Levels)
			{
				foreach (LevelAiPlanStep step in level.Steps)
				{
					step.SubNodesInfo.SubDecorators.Clear();
				}
			}
			CurrentPlan = null;
		}
		CurrentlyExecutingStepIds.Clear();
		PendingExecutionStepIds.Clear();
		CurrentlyAbortingStepIds.Clear();
		CurrentPlanStartedExecution = false;
	}

	private LevelAiTask GetTaskInCurrentPlan(LevelAiPlanStepId executingStepId)
	{
		return CurrentPlan.GetStep(executingStepId).Node as LevelAiTask;
	}

	private int GetNextStepsInCurrentPlan(List<LevelAiPlanStepId> outStepIds, LevelAiPlanStepId stepId, bool bIsExecutingPlan = true)
	{
		GetNextStepsContext getNextStepsContext = new GetNextStepsContext(CurrentPlan, bIsExecutingPlan, outStepIds);
		getNextStepsContext.AddNextStepsAfter(stepId);
		return getNextStepsContext.GetNumSubmittedSteps();
	}

	private void GetSubNodesInCurrentPlanToStart(List<SubNodesInfo> outSubNodesInfoGroup, LevelAiPlanStepId stepId)
	{
		if (CurrentPlan == null || !CurrentPlan.HasStep(stepId))
		{
			return;
		}
		LevelAiPlanStepId levelAiPlanStepId = stepId;
		while (true)
		{
			LevelAiPlanLevel levelAiPlanLevel = CurrentPlan.Levels[levelAiPlanStepId.LevelIndex];
			LevelAiPlanStep levelAiPlanStep = levelAiPlanLevel.Steps[levelAiPlanStepId.StepIndex];
			if (!levelAiPlanStep.SubNodesInfo.SubNodesExecuting)
			{
				outSubNodesInfoGroup.Add(levelAiPlanStep.SubNodesInfo);
				if (levelAiPlanStepId.LevelIndex > 0)
				{
					levelAiPlanStepId = levelAiPlanLevel.ParentStepId;
					continue;
				}
				break;
			}
			break;
		}
	}

	private void GetSubNodesInCurrentPlanToTick(List<SubNodesInfo> outSubNodesInfoGroup, LevelAiPlanStepId stepId)
	{
		if (CurrentPlan == null || !CurrentPlan.HasStep(stepId))
		{
			return;
		}
		LevelAiPlanStepId levelAiPlanStepId = stepId;
		while (true)
		{
			LevelAiPlanLevel levelAiPlanLevel = CurrentPlan.Levels[levelAiPlanStepId.LevelIndex];
			LevelAiPlanStep levelAiPlanStep = levelAiPlanLevel.Steps[levelAiPlanStepId.StepIndex];
			if (levelAiPlanStep.SubNodesInfo.LastFrameSubNodesTicked != Time.Instance.Frame)
			{
				outSubNodesInfoGroup.Add(levelAiPlanStep.SubNodesInfo);
				if (levelAiPlanStepId.LevelIndex > 0)
				{
					levelAiPlanStepId = levelAiPlanLevel.ParentStepId;
					continue;
				}
				break;
			}
			break;
		}
	}

	private void GetSubNodesInCurrentPlanToFinish(List<SubNodesInfo> outSubNodesInfoGroup, LevelAiPlanStepId stepId)
	{
		if (CurrentPlan == null || !CurrentPlan.HasStep(stepId))
		{
			return;
		}
		LevelAiPlanStepId levelAiPlanStepId = stepId;
		while (true)
		{
			LevelAiPlanLevel levelAiPlanLevel = CurrentPlan.Levels[levelAiPlanStepId.LevelIndex];
			LevelAiPlanStep levelAiPlanStep = levelAiPlanLevel.Steps[levelAiPlanStepId.StepIndex];
			if (!levelAiPlanStep.SubNodesInfo.SubNodesExecuting)
			{
				break;
			}
			outSubNodesInfoGroup.Add(levelAiPlanStep.SubNodesInfo);
			bool flag = true;
			foreach (LevelAiPlanStepId pendingExecutionStepId in PendingExecutionStepIds)
			{
				if ((pendingExecutionStepId.LevelIndex != levelAiPlanStepId.LevelIndex || pendingExecutionStepId.StepIndex > levelAiPlanStepId.StepIndex) && CurrentPlan.HasStep(pendingExecutionStepId, levelAiPlanStepId.LevelIndex))
				{
					flag = false;
				}
			}
			if (flag && levelAiPlanStepId.LevelIndex > 0)
			{
				levelAiPlanStepId = levelAiPlanLevel.ParentStepId;
				continue;
			}
			break;
		}
	}

	private void GetSubNodesInCurrentPlanToAbort(List<SubNodesInfo> outSubNodesInfoGroup, LevelAiPlanStepId stepId)
	{
		if (CurrentPlan == null || !CurrentPlan.HasStep(stepId))
		{
			return;
		}
		LevelAiPlanStepId levelAiPlanStepId = stepId;
		while (true)
		{
			LevelAiPlanLevel levelAiPlanLevel = CurrentPlan.Levels[levelAiPlanStepId.LevelIndex];
			LevelAiPlanStep levelAiPlanStep = levelAiPlanLevel.Steps[levelAiPlanStepId.StepIndex];
			if (levelAiPlanStep.SubNodesInfo.SubNodesExecuting)
			{
				outSubNodesInfoGroup.Add(levelAiPlanStep.SubNodesInfo);
				if (levelAiPlanStepId.LevelIndex > 0)
				{
					levelAiPlanStepId = levelAiPlanLevel.ParentStepId;
					continue;
				}
				break;
			}
			break;
		}
	}

	private bool CheckConditionsOfDecorators(SubNodesInfo subNodesInfo, ELevelAiDecoratorCheckType checkType)
	{
		if (CurrentPlan == null)
		{
			return false;
		}
		foreach (LevelAiDecorator subDecorator in subNodesInfo.SubDecorators)
		{
			if (subDecorator.WrappedCheckCondition(checkType) == ELevelAiDecoratorCheckResult.Failed)
			{
				return false;
			}
		}
		return true;
	}

	private void StartSubNodesInSubNodeGroup(SubNodesInfo subNodesInfo)
	{
		if (subNodesInfo.SubNodesExecuting)
		{
			Log.Instance.Error((ELogModule)96, (ELogAuthor)30, "[StartSubNodesInSubNodeGroup] 错误的调用，子节点执行中", default(ReadOnlySpan<(string, object)>));
			return;
		}
		subNodesInfo.SubNodesExecuting = true;
		foreach (LevelAiDecorator subDecorator in subNodesInfo.SubDecorators)
		{
			startExecution(subDecorator);
		}
		static void startExecution(LevelAiDecorator subNode)
		{
			subNode?.WrappedExecutionStart();
		}
	}

	private void FinishSubNodesAtPlanStep(LevelAiPlanStepId planStepId, ELevelAiNodeResult result)
	{
		List<SubNodesInfo> list = new List<SubNodesInfo>();
		switch (result)
		{
		case ELevelAiNodeResult.Succeeded:
			GetSubNodesInCurrentPlanToFinish(list, planStepId);
			break;
		case ELevelAiNodeResult.Failed:
		case ELevelAiNodeResult.Aborted:
			GetSubNodesInCurrentPlanToAbort(list, planStepId);
			break;
		case ELevelAiNodeResult.InProgress:
			Log.Instance.Error((ELogModule)96, (ELogAuthor)30, "[FinishSubNodesAtPlanStep] 错误的调用，结束时节点状态为InProgress", default(ReadOnlySpan<(string, object)>));
			break;
		}
		foreach (SubNodesInfo item in list)
		{
			FinishSubNodesInSubNodeGroup(item, result);
		}
	}

	private void FinishSubNodesInSubNodeGroup(SubNodesInfo subNodesInfo, ELevelAiNodeResult result)
	{
		if (!subNodesInfo.SubNodesExecuting)
		{
			Log.Instance.Error((ELogModule)96, (ELogAuthor)30, "[FinishSubNodesInSubNodeGroup] 错误的调用，子节点非执行中", default(ReadOnlySpan<(string, object)>));
			return;
		}
		subNodesInfo.SubNodesExecuting = false;
		List<LevelAiDecorator> subDecorators = subNodesInfo.SubDecorators;
		for (int num = subDecorators.Count - 1; num >= 0; num--)
		{
			finishExecution(subDecorators[num]);
		}
		void finishExecution(LevelAiDecorator subNode)
		{
			subNode?.WrappedExecutionFinish(result);
		}
	}

	public ActiveTaskInfo? FindActiveTaskInfo(LevelAiTask task)
	{
		if (!HasActivePlan())
		{
			return null;
		}
		LevelAiPlanStepId levelAiPlanStepId = null;
		levelAiPlanStepId = CurrentlyExecutingStepIds.Find((LevelAiPlanStepId value) => task == GetTaskInCurrentPlan(value));
		if (levelAiPlanStepId != null)
		{
			return new ActiveTaskInfo
			{
				PlanInstance = this,
				PlanStepId = levelAiPlanStepId
			};
		}
		levelAiPlanStepId = CurrentlyAbortingStepIds.Find((LevelAiPlanStepId value) => task == GetTaskInCurrentPlan(value));
		if (levelAiPlanStepId != null)
		{
			return new ActiveTaskInfo
			{
				PlanInstance = this,
				PlanStepId = levelAiPlanStepId
			};
		}
		return null;
	}

	public ActiveTaskInfo? FindActiveDecoratorInfo(LevelAiDecorator decorator)
	{
		if (!HasActivePlan())
		{
			return null;
		}
		List<SubNodesInfo> subNodesInfoGroup = new List<SubNodesInfo>();
		LevelAiPlanStepId levelAiPlanStepId = null;
		levelAiPlanStepId = CurrentlyExecutingStepIds.Find(findDecorator);
		if (levelAiPlanStepId != null)
		{
			return new ActiveTaskInfo
			{
				PlanInstance = this,
				PlanStepId = levelAiPlanStepId
			};
		}
		levelAiPlanStepId = CurrentlyAbortingStepIds.Find(findDecorator);
		if (levelAiPlanStepId != null)
		{
			return new ActiveTaskInfo
			{
				PlanInstance = this,
				PlanStepId = levelAiPlanStepId
			};
		}
		return null;
		bool findDecorator(LevelAiPlanStepId value)
		{
			subNodesInfoGroup.Clear();
			CurrentPlan.GetSubNodesAtPlanStep(value, subNodesInfoGroup);
			foreach (SubNodesInfo item in subNodesInfoGroup)
			{
				foreach (LevelAiDecorator subDecorator in item.SubDecorators)
				{
					if (subDecorator == decorator)
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	private bool CanReuseSavedPlan()
	{
		return SavedPlan != null;
	}
}
