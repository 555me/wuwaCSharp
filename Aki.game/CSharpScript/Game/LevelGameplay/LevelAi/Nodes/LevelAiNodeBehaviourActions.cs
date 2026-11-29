using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.LevelAi.Tasks;

namespace CSharpScript.Game.LevelGamePlay.LevelAi.Nodes;

public class LevelAiNodeBehaviourActions : LevelAiStandaloneNode
{
	public List<ActionInfo>? Actions;

	public bool CanRecordPlanProgress;

	public int Cost;

	private bool ActionsInited;

	private readonly LevelAiPlanStepId LastAbortedSubLevelStepId = new LevelAiPlanStepId();

	public override void MakePlanExpansions(PlanningContext context, LevelAiWorldState worldState)
	{
		if (Actions != null)
		{
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("LevelIndex", context.CurrentLevelIndex);
			buffer[1] = ("StepIndex", context.CurrentStepIndex);
			PrintDescription("Behaviour Actions Make Plan Expansions", buffer);
			if (!ActionsInited)
			{
				InitActions();
			}
			if (!CanRecordPlanProgress)
			{
				LastAbortedSubLevelStepId.Reset();
			}
			(LevelAiPlan PlanCopy, LevelAiPlanStep OutAddedStep, LevelAiPlanStepId OutAddedStepId) tuple = context.MakePlanCopyWithAddedStep();
			LevelAiPlan item = tuple.PlanCopy;
			LevelAiPlanStep item2 = tuple.OutAddedStep;
			LevelAiPlanStepId item3 = tuple.OutAddedStepId;
			item2.SubLevelIndex = context.AddLevel(item, item3);
			context.SubmitCandidatePlan(item);
		}
	}

	public override void GetNextSteps(GetNextStepsContext context, LevelAiPlanStepId thisStepId)
	{
		if (!LastAbortedSubLevelStepId.Equal(LevelAiPlanStepId.None))
		{
			int levelIndex = LastAbortedSubLevelStepId.LevelIndex;
			int stepIndex = LastAbortedSubLevelStepId.StepIndex;
			if (context.IsExecutingPlan)
			{
				LastAbortedSubLevelStepId.Reset();
			}
			if (levelIndex >= 0 && stepIndex >= 0)
			{
				context.AddNextStepsAfter(new LevelAiPlanStepId(levelIndex, stepIndex - 1));
				return;
			}
		}
		LevelAiPlanStep step = context.GetStep(thisStepId);
		context.AddNextStepsAfter(new LevelAiPlanStepId(step.SubLevelIndex));
	}

	public override bool OnSubLevelStepFinished(LevelAiPlanInstance planInstance, LevelAiPlanStepId thisStepId, LevelAiPlanStepId finishedSubLevelStepId, ELevelAiNodeResult result, bool bFinishedLevel)
	{
		if (result == ELevelAiNodeResult.Aborted)
		{
			LastAbortedSubLevelStepId.CopyFrom(finishedSubLevelStepId);
		}
		return true;
	}

	private void InitActions()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		LevelAiTaskSuccess levelAiTaskSuccess = new LevelAiTaskSuccess();
		levelAiTaskSuccess.Serialize(CharacterPlanComponent, CreatureDataComponent, Description);
		levelAiTaskSuccess.Cost = Cost;
		NextNodes.Add(levelAiTaskSuccess);
		LevelAiRegistry instance = LevelAiRegistry.Instance;
		LevelAiStandaloneNode levelAiStandaloneNode = levelAiTaskSuccess;
		for (int i = 0; i < Actions.Count; i++)
		{
			ActionInfo val = Actions[i];
			LevelAiTask levelAiTask = instance.FindTaskCtor(val.Name)();
			levelAiTask.Serialize(CharacterPlanComponent, CreatureDataComponent, Description + " 任务" + i, val.Params);
			levelAiStandaloneNode.NextNodes.Add(levelAiTask);
			levelAiStandaloneNode = levelAiTask;
		}
		ActionsInited = true;
	}
}
