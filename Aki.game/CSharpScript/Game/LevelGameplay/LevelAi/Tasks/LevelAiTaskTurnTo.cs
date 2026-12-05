using System;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelAi.Tasks;

public class LevelAiTaskTurnTo : LevelAiTask
{
	private const float TURN_SPEED = 200f;

	private const float TOLERANCE = 10f;

	private CharacterActorComponent? Character;

	private EMovementMode MovementMode;

	protected override ELevelAiNodeResult ExecuteTask()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		ActionParams? val = Params;
		EntityLookAt val2 = (EntityLookAt)(object)((val is EntityLookAt) ? val : null);
		if (val2 == null)
		{
			return ELevelAiNodeResult.Failed;
		}
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(val2.EntityId);
		if (entityByPbDataId == null)
		{
			Log.Instance.Error((ELogModule)96, (ELogAuthor)30, "执行转向动作时实体不存在:", new ReadOnlySpan<(string, object)>(("PbDataId", (object)val2.EntityId)));
			return ELevelAiNodeResult.Failed;
		}
		Character = ((Entity)entityByPbDataId.Entity).GetComponent<CharacterActorComponent>();
		UCharacterMovementComponent val3 = ((Entity)entityByPbDataId.Entity).GetComponent<BaseMoveComponent>()?.CharacterMovement;
		if (val3 == null || !((UnrealObject)val3).IsValid())
		{
			return ELevelAiNodeResult.Failed;
		}
		MovementMode = TEnumAsByte<EMovementMode>.op_Implicit(val3.MovementMode);
		val3.MovementMode = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)1);
		Vector targetLocation = Vector.Create((double)val2.Pos.X.GetValueOrDefault(), (double)val2.Pos.Y.GetValueOrDefault(), (double)val2.Pos.Z.GetValueOrDefault());
		AiControllerLibrary.TurnToTarget(Character, targetLocation, 200f);
		NotifyTick = true;
		return ELevelAiNodeResult.InProgress;
	}

	protected override void TickTask(float deltaTime)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (Character.InputRotatorProxy.Equals(Character.ActorRotationProxy, 10f))
		{
			((EntityComponent)Character).Entity.GetComponent<BaseMoveComponent>().CharacterMovement.MovementMode = TEnumAsByte<EMovementMode>.op_Implicit(MovementMode);
			FinishLatentTask(ELevelAiNodeResult.Succeeded);
		}
	}

	protected override ELevelAiNodeResult AbortTask()
	{
		Character?.ClearInput();
		return ELevelAiNodeResult.Aborted;
	}

	protected override void OnTaskFinished(ELevelAiNodeResult result)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Character = null;
		MovementMode = (EMovementMode)0;
	}
}
