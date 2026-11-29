namespace CSharpScript.Game.LevelGamePlay.LevelAi;

public class PlanningContext
{
	private readonly LevelAiPlanner? Planner;

	private readonly LevelAiStandaloneNode? AddingNode;

	private readonly LevelAiPlan? PlanToExpand;

	private readonly LevelAiPlanStepId? CurrentPlanStepId;

	private readonly LevelAiWorldState? WorldState;

	public int CurrentLevelIndex => CurrentPlanStepId.LevelIndex;

	public int CurrentStepIndex => CurrentPlanStepId.StepIndex;

	public PlanningContext(LevelAiPlanner planner, LevelAiStandaloneNode addingNode, LevelAiPlan planToExpand, LevelAiPlanStepId currentPlanStepId, LevelAiWorldState worldState)
	{
		Planner = planner;
		AddingNode = addingNode;
		PlanToExpand = planToExpand;
		CurrentPlanStepId = currentPlanStepId;
		WorldState = worldState;
	}

	public (LevelAiPlan PlanCopy, LevelAiPlanStep OutAddedStep, LevelAiPlanStepId OutAddedStepId) MakePlanCopyWithAddedStep()
	{
		LevelAiPlan levelAiPlan = PlanToExpand.MakeCopy();
		LevelAiPlanLevel levelAiPlanLevel = levelAiPlan.Levels[CurrentPlanStepId.LevelIndex];
		LevelAiPlanStep levelAiPlanStep = new LevelAiPlanStep(AddingNode, WorldState);
		levelAiPlanLevel.Steps.Add(levelAiPlanStep);
		LevelAiPlanStepId item = new LevelAiPlanStepId(CurrentPlanStepId.LevelIndex, levelAiPlanLevel.Steps.Count - 1);
		return (PlanCopy: levelAiPlan, OutAddedStep: levelAiPlanStep, OutAddedStepId: item);
	}

	public int AddLevel(LevelAiPlan newPlan, LevelAiPlanStepId? parentStepId = null)
	{
		if (parentStepId == null)
		{
			parentStepId = LevelAiPlanStepId.None;
		}
		newPlan.Levels.Add(new LevelAiPlanLevel(WorldState, parentStepId));
		return newPlan.Levels.Count - 1;
	}

	public void SubmitCandidatePlanStep(LevelAiTask task, LevelAiWorldState worldState, int cost)
	{
		LevelAiPlan levelAiPlan = PlanToExpand.MakeCopy();
		LevelAiPlanStep item = new LevelAiPlanStep(task, worldState, cost);
		LevelAiPlanLevel levelAiPlanLevel = levelAiPlan.Levels[CurrentPlanStepId.LevelIndex];
		levelAiPlanLevel.Steps.Add(item);
		levelAiPlanLevel.Cost += cost;
		levelAiPlan.Cost += cost;
		SubmitCandidatePlan(levelAiPlan);
	}

	public void SubmitCandidatePlan(LevelAiPlan candidatePlan)
	{
		Planner.SubmitCandidatePlan(candidatePlan);
	}
}
