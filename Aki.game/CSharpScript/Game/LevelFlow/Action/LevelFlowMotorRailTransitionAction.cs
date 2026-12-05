using System;
using CSharpScript.Game.LevelGamePlay.Common;
using CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MotorcycleRailMove;
using UnrealEngine;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowMotorRailTransitionAction : LevelFlowActionBase
{
	private int EntityId;

	private int SplineEntityId;

	private VehicleActorComponent? ActorComp;

	private MotorcycleJumpToRailMoveData? MoveData;

	public LevelFlowMotorRailTransitionAction Init(int entityId, int splineEntityId)
	{
		EntityId = entityId;
		SplineEntityId = splineEntityId;
		return this;
	}

	protected override void OnExecute()
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected Obj, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(EntityId);
		if (entityById == null || !entityById.IsInit || entityById.Entity == null)
		{
			Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "[MoveWithSpline]实体无效", new ReadOnlySpan<(string, object)>(("EntityId", (object)EntityId)));
			FinishExecute(isSuccess: false);
			return;
		}
		WorldEntity entity = entityById.Entity;
		ActorComp = ((Entity)entity).GetComponent<VehicleActorComponent>();
		if (ActorComp == null)
		{
			Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "[MoveWithSpline]实体没有ActorComp", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)entity).Id)));
			FinishExecute(isSuccess: false);
			return;
		}
		if (((Entity)entity).GetComponent<VehicleMoveComponent>() == null)
		{
			Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "[MoveWithSpline]实体没有MoveComp", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)entity).Id)));
			FinishExecute(isSuccess: false);
			return;
		}
		USplineComponent val = GameSplineModel.Instance.LoadAndGetSplineComponent(SplineEntityId, ((ObjectBase)entity).Id, EIdType.EntityId);
		SplineCurve val2 = new SplineCurve(10);
		val2.Init(val.SplineCurves.Position, val.SplineCurves.ReparamTable.Points, val.SplineCurves.Rotation, val.SplineCurves.Scale);
		val2.SetSplineTransform(Transform.Create((ITransform)(object)((USceneComponent)val).D_GetSocketTransform(FName.op_Implicit((string)null), (ERelativeTransformSpace)0)), true);
		MotorcycleRailMoveConfig other = new MotorcycleRailMoveConfig();
		MotorcycleJumpToRailMoveData motorcycleJumpToRailMoveData = new MotorcycleJumpToRailMoveData((Entity)(object)entity, null);
		motorcycleJumpToRailMoveData.MoveConfig.DeepCopy(other);
		motorcycleJumpToRailMoveData.TargetSpline = val2;
		motorcycleJumpToRailMoveData.GravityDir.DeepCopy(GravityUtils.Instance.GetGravityDirectForActor(ActorComp));
		motorcycleJumpToRailMoveData.MoveUpdater = VehicleRailMoveUpdater;
		motorcycleJumpToRailMoveData.MoveGetter = VehicleRailMoveGetter;
		MoveData = motorcycleJumpToRailMoveData;
		motorcycleJumpToRailMoveData.Enter(null);
	}

	protected override void OnTick(float deltaTime)
	{
		if (MoveData == null)
		{
			FinishExecute(isSuccess: false);
		}
		else if (MoveData.IsFinishMove)
		{
			FinishExecute(isSuccess: true);
		}
		else
		{
			MoveData?.Tick(deltaTime);
		}
	}

	private void VehicleRailMoveUpdater(Vector? loc, Rotator? rot, Vector? velocity, bool bSweep = true)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp == null)
		{
			return;
		}
		if (loc != null && rot != null)
		{
			ActorComp.SetActorLocationAndRotation(loc.ToUeVector(false), rot.ToUeRotator(), "LevelFlowMotorRailTransitionAction");
		}
		else if (loc != null)
		{
			ActorComp.SetActorLocation(loc.ToUeVector(false), "LevelFlowMotorRailTransitionAction", sweep: false);
		}
		else if (rot != null)
		{
			ActorComp.SetActorRotation(rot.ToUeRotator(), "LevelFlowMotorRailTransitionAction", sweep: false);
		}
		if (velocity != null)
		{
			VehicleMoveComponent? vehicleMoveComp = ActorComp.VehicleMoveComp;
			UKuroVehicleMovementComponent val = vehicleMoveComp?.VehicleMovement;
			vehicleMoveComp?.SetForceSpeed((IVector)(object)velocity);
			UMotorWheelDisplayInfoObject val2 = ((val != null) ? val.WheelDisplayInfosObj : null);
			if (val2 != null && val2.DisplayInfos.Num() >= 2)
			{
				float wheelSpeed = (float)velocity.Size();
				val2.DisplayInfos.Get(0).WheelSpeed = wheelSpeed;
				val2.DisplayInfos.Get(1).WheelSpeed = wheelSpeed;
				val2.DisplayInfos.Get(0).WheelAccel = 0f;
				val2.DisplayInfos.Get(1).WheelAccel = 0f;
			}
			ActorComp.ResetCachedVelocityTime();
		}
	}

	private bool VehicleRailMoveGetter(Vector? outLoc, Rotator? outRot, Vector? outVelocity)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp == null)
		{
			return false;
		}
		if (outLoc != null)
		{
			outLoc.DeepCopy(ActorComp.ActorLocationProxy);
		}
		if (outRot != null)
		{
			outRot.DeepCopy(ActorComp.ActorRotationProxy);
		}
		if (outVelocity != null)
		{
			MotorcycleJumpToRailMoveData? moveData = MoveData;
			if (moveData != null && moveData.GetVelocity(outVelocity))
			{
				return true;
			}
			TsBaseVehicle actor = ActorComp.Actor;
			UKuroVehicleMovementComponent val = ((actor != null) ? ((AKuroBaseVehicle)actor).VehicleMovementComponent : null);
			if (val != null && ((UnrealObject)val).IsValid())
			{
				FVector velocity = ((UMovementComponent)val).Velocity;
				outVelocity.FromUeVector(ref velocity);
				return true;
			}
			AActor? owner = ActorComp.Owner;
			Nullable val2 = ((owner != null) ? new Nullable(owner.D_GetVelocity()) : ((Nullable)null));
			if (val2.HasValue)
			{
				FVectorDouble value = val2.Value;
				outVelocity.FromUeVector(ref value);
				return true;
			}
			return false;
		}
		return true;
	}

	protected override void LogExecuteInfo()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("ActionId", ActionId);
		buffer[1] = ("ActionName", GetType().Name);
		buffer[2] = ("EntityId", EntityId);
		buffer[3] = ("SplineEntityId", SplineEntityId);
		instance.Info((ELogModule)275, (ELogAuthor)59, "执行行为", (ReadOnlySpan<(string, object)>)buffer);
	}
}
