using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.LevelAi.Tasks;

public class LevelAiTaskMoveAlong : LevelAiTask
{
	public List<MoveCharacterPoint>? PathPoint;

	public bool Navigation = true;

	public bool ResetAllPoints;

	private BaseMoveComponent? MoveComp;

	protected override ELevelAiNodeResult ExecuteTask()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		MoveComp = ((EntityComponent)CreatureDataComponent).Entity.GetComponent<BaseMoveComponent>();
		if (MoveComp == null)
		{
			return ELevelAiNodeResult.Failed;
		}
		MoveCharacterConfig config = new MoveCharacterConfig
		{
			Points = OneOf<MoveCharacterPoint, IList<MoveCharacterPoint>>.op_Implicit((IList<MoveCharacterPoint>)PathPoint),
			Navigation = Navigation,
			IsFly = false,
			DebugMode = true,
			Loop = false,
			Callback = TaskFinishCallBack,
			UsePreviousIndex = true,
			UseNearestPoint = true,
			ReturnFalseWhenNavigationFailed = false,
			ResetAllPoints = ResetAllPoints
		};
		MoveComp.MoveAlongPath(config, "LevelAiTaskMoveAlong.ExecuteTask");
		return ELevelAiNodeResult.InProgress;
	}

	protected override ELevelAiNodeResult AbortTask()
	{
		MoveComp.StopMoveNew("LevelAiTaskMoveAlong.AbortTask");
		return ELevelAiNodeResult.Aborted;
	}

	private void TaskFinishCallBack(ELevelEventState result)
	{
		MoveComp.StopMoveNew("LevelAiTaskMoveAlong.TaskFinishCallBack");
		switch (result)
		{
		case ELevelEventState.Success:
			FinishLatentTask(ELevelAiNodeResult.Succeeded);
			break;
		case ELevelEventState.Failure:
		case ELevelEventState.Error:
			FinishLatentTask(ELevelAiNodeResult.Failed);
			break;
		}
	}
}
