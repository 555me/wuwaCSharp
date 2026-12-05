using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelAi;

public class LevelAiTask : LevelAiStandaloneNode
{
	protected bool NotifyTick;

	protected bool NotifyTaskFinished;

	protected ActionParams? Params;

	public override void Serialize(CharacterPlanComponent ownerComponent, CreatureDataComponent creatureDataComp, string description, ActionParams? @params = null)
	{
		base.Serialize(ownerComponent, creatureDataComp, description);
		Params = @params;
	}

	public override void MakePlanExpansions(PlanningContext context, LevelAiWorldState worldState)
	{
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("LevelIndex", context.CurrentLevelIndex);
		buffer[1] = ("StepIndex", context.CurrentStepIndex);
		PrintDescription("Task Make Plan Expansions", buffer);
		CreatePlanSteps(context, worldState.MakeCopy());
	}

	public ELevelAiNodeResult WrappedExecuteTask()
	{
		PrintDescription("Execute Task", default(ReadOnlySpan<(string, object)>));
		return ExecuteTask();
	}

	public ELevelAiNodeResult WrappedAbortTask()
	{
		PrintDescription("Abort Task", default(ReadOnlySpan<(string, object)>));
		return AbortTask();
	}

	public void WrappedTickTask(float deltaTime)
	{
		if (NotifyTick)
		{
			TickTask(deltaTime);
		}
	}

	public void WrappedOnTaskFinished(ELevelAiNodeResult result)
	{
		if (NotifyTaskFinished)
		{
			PrintDescription("Task Finished", ("Result", (object)result));
			OnTaskFinished(result);
		}
	}

	protected virtual void CreatePlanSteps(PlanningContext context, LevelAiWorldState worldStateAfterTask)
	{
		context.SubmitCandidatePlanStep(this, worldStateAfterTask, 0);
	}

	protected void FinishLatentTask(ELevelAiNodeResult taskResult)
	{
		ActiveTaskInfo activeTaskInfo = CharacterPlanComponent.FindActiveTaskInfo(this);
		activeTaskInfo?.PlanInstance.OnTaskFinished(this, activeTaskInfo.PlanStepId, taskResult);
	}

	protected virtual ELevelAiNodeResult ExecuteTask()
	{
		return ELevelAiNodeResult.Succeeded;
	}

	protected virtual ELevelAiNodeResult AbortTask()
	{
		return ELevelAiNodeResult.Aborted;
	}

	protected virtual void TickTask(float deltaTime)
	{
	}

	protected virtual void OnTaskFinished(ELevelAiNodeResult result)
	{
	}
}
