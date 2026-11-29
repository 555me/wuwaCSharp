using System;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelAi.Tasks;

public class LevelAiTaskTurnAndPlayMontage : LevelAiTask
{
	private enum ETaskPhase
	{
		None,
		ExecuteTurnTo,
		TickTurnTo,
		ExecutePlayMontage,
		Finish
	}

	private const float TURN_SPEED = 200f;

	private const float TOLERANCE = 10f;

	private CharacterActorComponent? Character;

	private EMovementMode MovementMode;

	private int PlayingMontageId;

	private float LoopDuration;

	private int RepeatTimes;

	private ETaskPhase Phase;

	protected override ELevelAiNodeResult ExecuteTask()
	{
		Phase = ETaskPhase.ExecuteTurnTo;
		NotifyTick = true;
		return ELevelAiNodeResult.InProgress;
	}

	protected override void TickTask(float deltaTime)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		switch (Phase)
		{
		case ETaskPhase.ExecuteTurnTo:
			ExecuteTurnTo();
			Phase = ETaskPhase.TickTurnTo;
			break;
		case ETaskPhase.TickTurnTo:
			if (GravityUtils.Instance.GetAngleOffsetFromCurrentToInputAbs(Character) < 10f)
			{
				((EntityComponent)Character).Entity.GetComponent<BaseMoveComponent>().CharacterMovement.MovementMode = TEnumAsByte<EMovementMode>.op_Implicit(MovementMode);
				Phase = ETaskPhase.ExecutePlayMontage;
			}
			break;
		case ETaskPhase.ExecutePlayMontage:
			ExecutePlayMontage();
			Phase = ETaskPhase.Finish;
			break;
		default:
			Log.Instance.Error((ELogModule)98, (ELogAuthor)51, "[TurnToAndPlayMontage] 阶段切换出错", new ReadOnlySpan<(string, object)>(("CurPhase", (object)Phase)));
			break;
		case ETaskPhase.Finish:
			break;
		}
	}

	protected override ELevelAiNodeResult AbortTask()
	{
		if (Phase < ETaskPhase.ExecutePlayMontage)
		{
			Character?.ClearInput();
		}
		else
		{
			((EntityComponent)CreatureDataComponent).Entity.GetComponent<BasePerformComponent>().VolatileMontageStopByLoad(EPerformMode.Ecology, PlayingMontageId, EStopMethod.BlendOut);
		}
		return ELevelAiNodeResult.Aborted;
	}

	protected override void OnTaskFinished(ELevelAiNodeResult result)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Character = null;
		MovementMode = (EMovementMode)0;
	}

	private void ExecuteTurnTo()
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (!(Params is TurnAndPlayMontageParam turnAndPlayMontageParam))
		{
			FinishLatentTask(ELevelAiNodeResult.Failed);
			return;
		}
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(turnAndPlayMontageParam.EntityId);
		if (entityByPbDataId == null)
		{
			Log.Instance.Error((ELogModule)98, (ELogAuthor)30, "执行转向动作时实体不存在:", new ReadOnlySpan<(string, object)>(("PbDataId", (object)turnAndPlayMontageParam.EntityId)));
			FinishLatentTask(ELevelAiNodeResult.Failed);
			return;
		}
		Character = ((Entity)entityByPbDataId.Entity).GetComponent<CharacterActorComponent>();
		UCharacterMovementComponent val = ((Entity)entityByPbDataId.Entity).GetComponent<BaseMoveComponent>()?.CharacterMovement;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			FinishLatentTask(ELevelAiNodeResult.Failed);
			return;
		}
		MovementMode = TEnumAsByte<EMovementMode>.op_Implicit(val.MovementMode);
		val.MovementMode = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)1);
		Vector targetLocation = Vector.Create(((IVector2D)turnAndPlayMontageParam.Pos).X, ((IVector2D)turnAndPlayMontageParam.Pos).Y, turnAndPlayMontageParam.Pos.Z);
		AiControllerLibrary.TurnToTarget(Character, targetLocation, 200f);
	}

	private void ExecutePlayMontage()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		if (!(Params is TurnAndPlayMontageParam turnAndPlayMontageParam))
		{
			FinishLatentTask(ELevelAiNodeResult.Failed);
			return;
		}
		LoopDuration = turnAndPlayMontageParam.LoopDuration;
		RepeatTimes = turnAndPlayMontageParam.RepeatTimes;
		BasePerformComponent component = ((EntityComponent)CreatureDataComponent).Entity.GetComponent<BasePerformComponent>();
		IMontageId montage = new IMontageId
		{
			IsAbp = turnAndPlayMontageParam.IsAbpMontage,
			MontageId = turnAndPlayMontageParam.MontageId
		};
		IAnimStateParam montageStateParam = component.GetMontageStateParam(montage);
		string montagePath = component.GetMontagePath(montage);
		if (montagePath == null)
		{
			FinishLatentTask(ELevelAiNodeResult.Succeeded);
			return;
		}
		PlayingMontageId = component.VolatileMontagePlayByLoad(EPerformMode.Ecology, montagePath, montageStateParam, null, (UAnimMontage? val, bool _) =>
		{
			FinishLatentTask(ELevelAiNodeResult.Succeeded);
		}, LoopDuration, RepeatTimes, false, false, false);
	}
}
