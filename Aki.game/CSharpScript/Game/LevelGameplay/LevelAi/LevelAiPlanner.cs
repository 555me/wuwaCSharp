using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.LevelAi;

public class LevelAiPlanner
{
	private CharacterPlanComponent? OwnerComponent;

	private LevelAiPlan? CurrentPlanToExpand;

	private readonly LevelAiPlanStepId CurrentPlanStepId = new LevelAiPlanStepId();

	private LevelAiPlan? StartingPlan;

	private LevelAiPlan? FinishedPlan;

	private bool WasCanceledInternal;

	private readonly PriorityQueue<LevelAiPlan> Frontier = new PriorityQueue<LevelAiPlan>((Comparison<LevelAiPlan>)((LevelAiPlan a, LevelAiPlan b) => a.Cost - b.Cost));

	private bool IsPlanning;

	public Action<LevelAiPlanner, LevelAiPlan>? OnPlanningFinished;

	public bool WasCanceled => WasCanceledInternal;

	public void SetUp(LevelAi asset, CharacterPlanComponent owner)
	{
		OwnerComponent = owner;
		StartingPlan = new LevelAiPlan(asset, OwnerComponent.WorldState.MakeCopy());
	}

	public void StartPlanning()
	{
		if (!IsPlanning)
		{
			LevelAiPlan startingPlan = StartingPlan;
			Clear();
			Frontier.Push(startingPlan);
			IsPlanning = true;
			DoPlanning();
		}
	}

	public void CancelPlanning()
	{
		WasCanceledInternal = true;
		FinishedPlan = null;
		IsPlanning = false;
	}

	public void DoPlanning()
	{
		if (WasCanceledInternal)
		{
			return;
		}
		while (true)
		{
			CurrentPlanToExpand = DeQueueCurrentBestPlan();
			if (CurrentPlanToExpand == null)
			{
				EndPlanning();
				return;
			}
			if (CurrentPlanToExpand.IsComplete())
			{
				break;
			}
			MakeExpansionsOfCurrentPlan();
		}
		FinishedPlan = CurrentPlanToExpand;
		EndPlanning();
	}

	private void EndPlanning()
	{
		ClearIntermediateState();
		Frontier.Clear();
		OnPlanningFinished(this, FinishedPlan);
		IsPlanning = false;
	}

	public void Clear()
	{
		ClearIntermediateState();
		StartingPlan = null;
		Frontier.Clear();
		FinishedPlan = null;
	}

	private void ClearIntermediateState()
	{
		CurrentPlanToExpand = null;
		CurrentPlanStepId.Reset();
	}

	private LevelAiPlan? DeQueueCurrentBestPlan()
	{
		if (!Frontier.Empty)
		{
			return Frontier.Pop();
		}
		return null;
	}

	private void MakeExpansionsOfCurrentPlan()
	{
		if (!CurrentPlanToExpand.FindStepToAddAfter(CurrentPlanStepId) || CurrentPlanStepId.Equal(LevelAiPlanStepId.None))
		{
			Log.Instance.Error((ELogModule)96, (ELogAuthor)30, "没有未完成的任务层", new ReadOnlySpan<(string, object)>(("Owner", (object)OwnerComponent.GetCreatureDataComponent().GetPbDataId())));
			return;
		}
		IEnumerable<LevelAiStandaloneNode>? nextNodes = CurrentPlanToExpand.GetNextNodes(CurrentPlanStepId);
		LevelAiWorldState worldState = CurrentPlanToExpand.GetWorldState(CurrentPlanStepId);
		foreach (LevelAiStandaloneNode item in nextNodes)
		{
			OwnerComponent.WorldStateProxy = worldState;
			if (EnterDecorators(item))
			{
				PlanningContext context = new PlanningContext(this, item, CurrentPlanToExpand, CurrentPlanStepId, worldState);
				item.MakePlanExpansions(context, worldState);
			}
		}
		ClearIntermediateState();
	}

	private static bool EnterDecorators(LevelAiStandaloneNode node)
	{
		if (!checkCondition(node.Decorators))
		{
			return false;
		}
		return true;
		static bool checkCondition(List<LevelAiDecorator> decorators)
		{
			ELevelAiDecoratorCheckResult eLevelAiDecoratorCheckResult = ELevelAiDecoratorCheckResult.Passed;
			foreach (LevelAiDecorator decorator in decorators)
			{
				if (decorator != null)
				{
					ELevelAiDecoratorCheckResult val = decorator.WrappedCheckCondition(ELevelAiDecoratorCheckType.PlanEnter);
					eLevelAiDecoratorCheckResult = (ELevelAiDecoratorCheckResult)Math.Min((int)eLevelAiDecoratorCheckResult, (int)val);
					if (eLevelAiDecoratorCheckResult != ELevelAiDecoratorCheckResult.Passed)
					{
						return false;
					}
				}
			}
			return true;
		}
	}

	public void SubmitCandidatePlan(LevelAiPlan candidatePlan)
	{
		Frontier.Push(candidatePlan);
	}
}
