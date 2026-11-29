using System;
using Aki.Protocol;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using Google.Protobuf;
using UnrealEngine;

public class VehicleMovementSyncComponent : BaseMovementSyncComponent
{
	private const float MOTORCYCLE_MOVE_SYNC_INTERVAL = 0.3f;

	public static readonly float VehiclePathRatioSyncInterval = 2f;

	protected VehicleInputComponent? InputComp;

	protected VehicleMoveComponent? VehicleMoveComp;

	protected BaseVehiclePerformComponent? PerformComp;

	private float LastSendRatioTime;

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		if (!base.OnStart())
		{
			return false;
		}
		InputComp = ((EntityComponent)this).Entity.GetComponent<VehicleInputComponent>();
		VehicleMoveComp = ((EntityComponent)this).Entity.GetComponent<VehicleMoveComponent>();
		PerformComp = ((EntityComponent)this).Entity.GetComponent<BaseVehiclePerformComponent>();
		SingleModeSendInterval = GetSingleModeMoveSyncInterval();
		return true;
	}

	protected override bool DefaultEnableMovementSync()
	{
		return true;
	}

	public override MoveReplaySample GetCurrentMoveSample()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		MoveReplaySample currentMoveSample = base.GetCurrentMoveSample();
		if (GameModeModel.Instance.IsMulti)
		{
			Vector actorVelocityProxy = ((VehicleActorComponent)ActorComp).ActorVelocityProxy;
			currentMoveSample.LinearVelocity = new Vector
			{
				X = (float)actorVelocityProxy.X,
				Y = (float)actorVelocityProxy.Y,
				Z = (float)actorVelocityProxy.Z
			};
		}
		return currentMoveSample;
	}

	protected override void ApplyMoveSample(int movementMode, Vector location, Rotator rotator, Vector linearVelocity, Vector slideForward, int controllerPlayerId, int input, float controllerPitch, float timeScale, long serverTimeStamp, float originRtt)
	{
		base.ApplyMoveSample(movementMode, location, rotator, linearVelocity, slideForward, controllerPlayerId, input, controllerPitch, timeScale, serverTimeStamp, originRtt);
		MoveComp?.SetForceSpeed((IVector)(object)linearVelocity);
		VehicleMoveComp?.SetForceSpeed((IVector)(object)linearVelocity);
	}

	protected override void CustomAfterTickInternal(float delta)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected Obj, but got Unknown
		(int, MoveStateInfo)? entitySplineMoveInfo = VehiclePathMoveController.Instance.GetEntitySplineMoveInfo(((EntityComponent)this).Entity);
		if (entitySplineMoveInfo.HasValue)
		{
			BaseVehiclePerformComponent? performComp = PerformComp;
			if (performComp == null || (int)performComp.VehicleType != 5)
			{
				if (Time.Instance.NowSeconds - (double)LastSendRatioTime >= (double)VehiclePathRatioSyncInterval)
				{
					SplineMoveRequest val = new SplineMoveRequest();
					val.EntityId = ActorComp.CreatureData.GetCreatureDataId();
					val.PathId = entitySplineMoveInfo.Value.Item1;
					val.PathRatio = (int)(entitySplineMoveInfo.Value.Item2.PathRatio * 10000.0);
					val.Pos = new Vector
					{
						X = (float)ActorComp.ActorLocationProxy.X,
						Y = (float)ActorComp.ActorLocationProxy.Y,
						Z = (float)ActorComp.ActorLocationProxy.Z
					};
					CombatLog.Instance.Info(CombatLog.EDebugModule.Move, ((EntityComponent)this).Entity, "SendSplineMove", ("Ratio", (object)entitySplineMoveInfo.Value.Item2.PathRatio));
					LastSendRatioTime = (float)Time.Instance.NowSeconds;
					Net.Instance.Call((ERequestMessageId)17162, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
				}
				return;
			}
		}
		BaseActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.CreatureData.IsVehicle())
		{
			base.CustomAfterTickInternal(delta);
		}
	}

	public override void CollectSampleAndSend(bool immediately = false)
	{
		BaseActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.CreatureData.IsVehicle())
		{
			base.CollectSampleAndSend(immediately);
		}
	}

	public void HandleSplineMoveNotify(int splineId, int pathRatio)
	{
		if (VehiclePathMoveController.Instance.GetEntitySplineMoveInfo(((EntityComponent)this).Entity).HasValue)
		{
			CombatLog.Instance.Info(CombatLog.EDebugModule.Move, ((EntityComponent)this).Entity, "ReceiveSplineMove", ("Ratio", (object)((float)pathRatio * 0.0001f)));
			VehiclePathMoveController.Instance.SyncEntityPathRatio(((EntityComponent)this).Entity, splineId, (float)pathRatio * 0.0001f);
		}
	}

	protected override void CustomPreTickInternal(float delta)
	{
		if (!VehiclePathMoveController.Instance.GetEntitySplineMoveInfo(((EntityComponent)this).Entity).HasValue)
		{
			base.CustomPreTickInternal(delta);
		}
	}

	protected float GetSingleModeMoveSyncInterval()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		Nullable val = PerformComp?.VehicleType;
		if (val.HasValue && (int)val.GetValueOrDefault() == 5)
		{
			return 0.3f;
		}
		return 1f;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		VehicleMovementSyncComponent vehicleMovementSyncComponent = (VehicleMovementSyncComponent)(object)componentTemplate;
		if (vehicleMovementSyncComponent.InputComp == null)
		{
			InputComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputComp), "InputComp"))
		{
			return false;
		}
		if (vehicleMovementSyncComponent.VehicleMoveComp == null)
		{
			VehicleMoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehicleMoveComp), "VehicleMoveComp"))
		{
			return false;
		}
		if (vehicleMovementSyncComponent.PerformComp == null)
		{
			PerformComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PerformComp), "PerformComp"))
		{
			return false;
		}
		LastSendRatioTime = vehicleMovementSyncComponent.LastSendRatioTime;
		return true;
	}
}
