using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.LevelGamePlay.LevelAi.Tasks;

public class LevelAiTaskMoveTo : LevelAiTask
{
	public Vector? Target;

	public EMoveSpeed MoveState = (EMoveSpeed)2;

	public float MoveSpeed;

	private BaseMoveComponent? MoveComp;

	protected override ELevelAiNodeResult ExecuteTask()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		MoveComp = ((EntityComponent)CreatureDataComponent).Entity.GetComponent<BaseMoveComponent>();
		if (MoveComp == null)
		{
			return ELevelAiNodeResult.Failed;
		}
		MoveCharacterPoint moveCharacterPoint = new MoveCharacterPoint
		{
			Index = 0,
			Position = Target,
			MoveSpeed = MoveSpeed,
			MoveState = (EPatrolMoveState)MoveState
		};
		MoveCharacterConfig moveCharacterConfig = new MoveCharacterConfig();
		moveCharacterConfig.Points = OneOf<MoveCharacterPoint, IList<MoveCharacterPoint>>.op_Implicit((IList<MoveCharacterPoint>)new MoveCharacterPoint[1] { moveCharacterPoint });
		moveCharacterConfig.Navigation = true;
		moveCharacterConfig.IsFly = false;
		moveCharacterConfig.DebugMode = true;
		moveCharacterConfig.Loop = false;
		moveCharacterConfig.Callback = TaskFinishCallBack;
		moveCharacterConfig.ReturnFalseWhenNavigationFailed = false;
		MoveCharacterConfig config = moveCharacterConfig;
		MoveComp.MoveAlongPath(config, "LevelAiTaskMoveTo.ExecuteTask");
		return ELevelAiNodeResult.InProgress;
	}

	protected override ELevelAiNodeResult AbortTask()
	{
		MoveComp.StopMoveNew("LevelAiTaskMoveTo.AbortTask");
		return ELevelAiNodeResult.Aborted;
	}

	private void TaskFinishCallBack(ELevelEventState result)
	{
		MoveComp.StopMoveNew("LevelAiTaskMoveTo.TaskFinishCallBack");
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

	public LevelAiTaskMoveTo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}
}
