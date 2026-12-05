namespace CSharpScript.Game.LevelGamePlay.LevelAi.Tasks;

public class LevelAiTaskSuccess : LevelAiTask
{
	public int Cost;

	protected override void CreatePlanSteps(PlanningContext context, LevelAiWorldState worldStateAfterTask)
	{
		context.SubmitCandidatePlanStep(this, worldStateAfterTask, Cost);
	}
}
