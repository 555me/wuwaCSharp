using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.LevelAi;

public class LevelAiStandaloneNode : LevelAiNode
{
	public bool PlanNextNodesAfterThis = true;

	public List<LevelAiStandaloneNode> NextNodes = new List<LevelAiStandaloneNode>();

	public List<LevelAiDecorator> Decorators = new List<LevelAiDecorator>();

	public virtual void MakePlanExpansions(PlanningContext context, LevelAiWorldState worldState)
	{
	}

	public virtual void GetNextSteps(GetNextStepsContext context, LevelAiPlanStepId thisStepId)
	{
		context.SubmitPlanStep(thisStepId);
	}

	public virtual bool OnSubLevelStepFinished(LevelAiPlanInstance planInstance, LevelAiPlanStepId thisStepId, LevelAiPlanStepId finishedSubLevelStepId, ELevelAiNodeResult result, bool bFinishedLevel)
	{
		return true;
	}
}
