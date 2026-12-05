using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.LevelAi;

public class GetNextStepsContext
{
	private readonly LevelAiPlan Plan;

	private readonly List<LevelAiPlanStepId> OutStepIds;

	private int NumSubmittedSteps;

	public bool IsExecutingPlan;

	public GetNextStepsContext(LevelAiPlan plan, bool bIsExecutingPlan, List<LevelAiPlanStepId> outStepIds)
	{
		Plan = plan;
		IsExecutingPlan = bIsExecutingPlan;
		OutStepIds = outStepIds;
		NumSubmittedSteps = 0;
	}

	public void SubmitPlanStep(LevelAiPlanStepId planStepId)
	{
		OutStepIds.Add(planStepId);
		NumSubmittedSteps++;
	}

	public int AddNextStepsAfter(LevelAiPlanStepId inStepId)
	{
		if (!Plan.HasLevel(inStepId.LevelIndex))
		{
			return 0;
		}
		int numSubmittedSteps = NumSubmittedSteps;
		LevelAiPlanLevel levelAiPlanLevel = Plan.Levels[inStepId.LevelIndex];
		for (int i = inStepId.StepIndex + 1; i < levelAiPlanLevel.Steps.Count; i++)
		{
			LevelAiPlanStep levelAiPlanStep = levelAiPlanLevel.Steps[i];
			LevelAiPlanStepId thisStepId = new LevelAiPlanStepId(inStepId.LevelIndex, i);
			levelAiPlanStep.Node.GetNextSteps(this, thisStepId);
			if (NumSubmittedSteps - numSubmittedSteps > 0)
			{
				return NumSubmittedSteps - numSubmittedSteps;
			}
		}
		if (!levelAiPlanLevel.ParentStepId.Equal(LevelAiPlanStepId.None))
		{
			return AddNextStepsAfter(levelAiPlanLevel.ParentStepId);
		}
		return NumSubmittedSteps - numSubmittedSteps;
	}

	public int GetNumSubmittedSteps()
	{
		return NumSubmittedSteps;
	}

	public LevelAiPlanStep? GetStep(LevelAiPlanStepId inStepId)
	{
		return Plan.GetStep(inStepId);
	}
}
