using System;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventEntityLookAt : LevelEventBase
{
	private const int TURN_SPEED = 200;

	private const int TOLERANCE = 10;

	private EntityHandle? EntityHandle;

	private EntityLookAt? Param;

	private bool CanTick;

	private EMovementMode MovementMode;

	public LevelEventEntityLookAt(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (inParams == null)
		{
			FinishExecute(value: false);
			return;
		}
		Param = (EntityLookAt?)(object)((inParams is EntityLookAt) ? inParams : null);
		CanTick = false;
		CreateWaitEntityTask(Param.EntityId);
	}

	protected override void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		FinishExecute(value: true);
	}

	protected override void ExecuteWhenEntitiesReady()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(Param.EntityId);
		if (entityByPbDataId == null)
		{
			Log.Instance.Warn((ELogModule)119, (ELogAuthor)27, "执行转向动作时实体不存在:", new ReadOnlySpan<(string, object)>(("PbDataId", (object)Param.EntityId)));
			FinishExecute(value: true);
			return;
		}
		EntityHandle = entityByPbDataId;
		CharacterActorComponent component = ((Entity)entityByPbDataId.Entity).GetComponent<CharacterActorComponent>();
		UCharacterMovementComponent val = ((Entity)entityByPbDataId.Entity).GetComponent<BaseMoveComponent>()?.CharacterMovement;
		if (!ObjectUtils.IsValid((UObject)(object)val))
		{
			FinishExecute(value: false);
			return;
		}
		MovementMode = TEnumAsByte<EMovementMode>.op_Implicit(val.MovementMode);
		val.MovementMode = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)1);
		Vector val2 = Vector.Create((double)Param.Pos.X.GetValueOrDefault(), (double)Param.Pos.Y.GetValueOrDefault(), (double)Param.Pos.Z.GetValueOrDefault());
		AiControllerLibrary.TurnToTarget(component, val2, 200f);
		Vector val3 = Vector.Create();
		Rotator val4 = Rotator.Create();
		val2.Subtraction(component.ActorLocationProxy, val3);
		val3.ToOrientationRotator((IRotator)(object)val4);
		val4.Pitch = 0f;
		val4.Roll = 0f;
		EntitySimplyMoveInfoPackagePush val5 = EntitySimplyMoveInfoPackagePush.Create();
		EntitySimplyMoveInfo val6 = EntitySimplyMoveInfo.Create();
		val6.EntityId = entityByPbDataId.CreatureDataId;
		val6.Location = component.ActorLocationProxy.ToProtocolVector();
		val6.Rotation = val4.ToProtocolRotator();
		val5.MoveInfos.Add(val6);
		Net.Instance.Send((EPushMessageId)23337, (IMessage)(object)val5);
		if (IsAsync)
		{
			FinishExecute(value: true);
		}
		else
		{
			CanTick = true;
		}
	}

	protected override void OnTick(float deltaTime)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (!CanTick)
		{
			return;
		}
		EntityHandle? entityHandle = EntityHandle;
		if (entityHandle == null || !entityHandle.IsInit)
		{
			FinishExecute(value: true);
			return;
		}
		WorldEntity? entity = EntityHandle.Entity;
		CharacterActorComponent characterActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
		if (characterActorComponent.InputRotatorProxy.Equals(characterActorComponent.ActorRotationProxy, 10f))
		{
			((EntityComponent)characterActorComponent).Entity.GetComponent<BaseMoveComponent>().CharacterMovement.MovementMode = TEnumAsByte<EMovementMode>.op_Implicit(MovementMode);
			FinishExecute(value: true);
		}
	}

	protected override void OnReset()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle = null;
		CanTick = false;
		MovementMode = (EMovementMode)0;
	}
}
