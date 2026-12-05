using System;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelAi.Tasks;

public class LevelAiTaskEntityTurnTo : LevelAiTask
{
	private const float TURN_SPEED = 200f;

	private const float TOLERANCE = 10f;

	private CharacterActorComponent? Character;

	private EMovementMode MovementMode;

	private readonly Vector TargetPos = Vector.Create();

	protected override ELevelAiNodeResult ExecuteTask()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		ActionParams? val = Params;
		EntityTurnTo val2 = (EntityTurnTo)(object)((val is EntityTurnTo) ? val : null);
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
		if (!GetTurnToPosition(TargetPos, val2))
		{
			return ELevelAiNodeResult.Failed;
		}
		MovementMode = TEnumAsByte<EMovementMode>.op_Implicit(val3.MovementMode);
		val3.MovementMode = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)1);
		AiControllerLibrary.TurnToTarget(Character, TargetPos, 200f);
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

	private bool GetTurnToPosition(Vector outPosition, EntityTurnTo @params)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected I4, but got Unknown
		EActorTurnToMode type = @params.Target.Type;
		switch (type - 2)
		{
		case 0:
		{
			EntityHandle entityHandle = CreatureModel.Instance?.GetEntityByPbDataId(@params.EntityId);
			if (entityHandle == null || !entityHandle.Valid)
			{
				return false;
			}
			BaseActorComponent component = ((Entity)entityHandle.Entity).GetComponent<BaseActorComponent>();
			outPosition.DeepCopy(component.ActorLocationProxy);
			break;
		}
		case 2:
		{
			TsBaseCharacter baseCharacter = Global.BaseCharacter;
			if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid())
			{
				return false;
			}
			outPosition.DeepCopy(baseCharacter.CharacterActorComponent.ActorLocationProxy);
			break;
		}
		case 1:
		{
			IActorTurnToData target = @params.Target;
			IActorTurnToPositionData val = (IActorTurnToPositionData)(object)((target is IActorTurnToPositionData) ? target : null);
			outPosition.Set((double)val.Pos.X.GetValueOrDefault(), (double)val.Pos.Y.GetValueOrDefault(), (double)val.Pos.Z.GetValueOrDefault());
			break;
		}
		default:
			return false;
		}
		return true;
	}
}
