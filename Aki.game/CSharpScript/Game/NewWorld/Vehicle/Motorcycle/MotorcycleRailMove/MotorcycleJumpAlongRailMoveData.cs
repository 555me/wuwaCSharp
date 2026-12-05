using System;
using System.Collections.Generic;
using CSharpScript.Game.NewWorld.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MotorcycleRailMove;

public class MotorcycleJumpAlongRailMoveData(Entity owner, MotorcycleRailComponent? relatedRail) : MotorcycleRailMoveDataBase(EMotorcycleRailMoveDataType.JumpAlongRail, owner, relatedRail)
{
	public MotorcycleRailMoveConfig MoveConfig = new MotorcycleRailMoveConfig();

	public SplineCurve? TargetSpline;

	public bool TargetIsForward = true;

	public Vector GravityDir = Vector.Create();

	public TRailMoveUpdater? MoveUpdater;

	public TRailMoveGetter? MoveGetter;

	private readonly Vector StartLocation = Vector.Create();

	private readonly Vector EndLocation = Vector.Create();

	private readonly Rotator StartRotation = Rotator.Create();

	private readonly Rotator EndRotation = Rotator.Create();

	private readonly Vector PlaneVelocity = Vector.Create();

	private readonly Vector CurrentGravityUpVelocity = Vector.Create();

	private readonly Vector CurrentLocation = Vector.Create();

	private readonly Rotator CurrentRotator = Rotator.Create();

	private float CurrentMovingTime;

	private readonly RailMoveContext RailMoveContext = new RailMoveContext();

	private readonly Vector TmpVector1 = Vector.Create();

	private readonly Vector TmpVector2 = Vector.Create();

	private readonly Vector TmpVector3 = Vector.Create();

	private readonly Vector TmpVector4 = Vector.Create();

	private readonly Transform TmpTransform1 = Transform.Create();

	private bool IsBlocked;

	private float BlockingTime;

	private ParabolaMoveConfig ParabolaMoveConfig => MoveConfig.JumpAlongRailConfig.ParabolaMoveConfig;

	private CommonConfig CommonConfig => MoveConfig.JumpAlongRailConfig.CommonConfig;

	private BasicRailMoveConfig BasicRailMoveConfig => MoveConfig.BasicRailMoveConfig;

	public override void OnTick(float deltaSeconds)
	{
		TickUpdateMove(deltaSeconds);
		UpdateIsBlocked(deltaSeconds);
		ApplyMove();
		UpdateIsFinishMove();
	}

	public override bool OnEnter(MotorcycleRailMoveDataBase? lastRailMoveData)
	{
		if (TargetSpline == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("SplineId", RelatedRail?.GetRailSplineId());
			instance.Error((ELogModule)314, (ELogAuthor)40, "[MotorcycleJumpAlongRailMoveData] OnEnter Failed: Spline is undefined", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		if (ParabolaMoveConfig.Duration <= 0f)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("SplineId", RelatedRail?.GetRailSplineId());
			buffer[1] = ("Duration", ParabolaMoveConfig.Duration);
			instance2.Error((ELogModule)314, (ELogAuthor)40, "[MotorcycleJumpAlongRailMoveData] OnEnter Failed: Duration有误", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		TRailMoveGetter? moveGetter = MoveGetter;
		if (moveGetter == null || !moveGetter(StartLocation, StartRotation))
		{
			Log instance3 = Log.Instance;
			(string, object) reference2 = ("SplineId", RelatedRail?.GetRailSplineId());
			instance3.Error((ELogModule)314, (ELogAuthor)40, "[MotorcycleJumpAlongRailMoveData] OnEnter Failed: 拿不到位置旋转", new ReadOnlySpan<(string, object)>(in reference2));
			return false;
		}
		CurrentLocation.FromUeVector(StartLocation);
		CurrentRotator.FromUeRotator(StartRotation);
		RailMoveContext.SourceLoc.FromUeVector(StartLocation);
		RailMoveContext.SourceRot.FromUeRotator(StartRotation);
		RailMoveContext.RailSpline = TargetSpline;
		if ((lastRailMoveData == null || !lastRailMoveData.GetVelocity(RailMoveContext.SourceVel)) && !MoveGetter(null, null, RailMoveContext.SourceVel))
		{
			Log instance4 = Log.Instance;
			(string, object) reference3 = ("SplineId", RelatedRail?.GetRailSplineId());
			instance4.Error((ELogModule)314, (ELogAuthor)40, "[MotorcycleJumpAlongRailMoveData] OnEnter Failed: 拿不到速度", new ReadOnlySpan<(string, object)>(in reference3));
			return false;
		}
		if (RailMoveContext.SourceVel.IsNearlyZero(1.0))
		{
			RailMoveContext.SourceVel.Reset();
		}
		RailMoveContext.IsForward = TargetIsForward;
		if (!MotorcycleRailMoveUtils.Instance.CalcRailMoveTargetAdvanceBySpeed(RailMoveContext, ParabolaMoveConfig.Duration, ParabolaMoveConfig.MinSpeedAlongRail, ParabolaMoveConfig.MaxSpeedAlongRail))
		{
			Log instance5 = Log.Instance;
			(string, object) reference4 = ("SplineId", RelatedRail?.GetRailSplineId());
			instance5.Warn((ELogModule)314, (ELogAuthor)40, "[MotorcycleJumpAlongRailMoveData] OnEnter Failed: 计算终点失败", new ReadOnlySpan<(string, object)>(in reference4));
			return false;
		}
		TRailMoveChecker[] checkList = new TRailMoveChecker[2]
		{
			MotorcycleRailMoveUtils.Instance.RailMoveCheckerCheckVehicleNotReverseMove,
			MotorcycleRailMoveUtils.Instance.RailMoveCheckerCheckRailLenLeft
		};
		if (!MotorcycleRailMoveUtils.Instance.ExecCheckList(RailMoveContext, null, checkList, bEnableLog: true, "MotorcycleJumpAlongRailMoveData"))
		{
			Log instance6 = Log.Instance;
			(string, object) reference5 = ("SplineId", RelatedRail?.GetRailSplineId());
			instance6.Warn((ELogModule)314, (ELogAuthor)40, "[MotorcycleJumpAlongRailMoveData] OnEnter Failed: 检查不通过", new ReadOnlySpan<(string, object)>(in reference5));
			return false;
		}
		EndLocation.FromUeVector(RailMoveContext.RailMoveTarget.TargetLoc);
		EndRotation.FromUeRotator(RailMoveContext.RailMoveTarget.TargetRot);
		Vector tmpVector = TmpVector1;
		Vector tmpVector2 = TmpVector2;
		Vector tmpVector3 = TmpVector3;
		Vector tmpVector4 = TmpVector4;
		EndLocation.Subtraction(StartLocation, tmpVector);
		double num = Vector.DotProduct(tmpVector, GravityDir);
		GravityDir.Multiply(num, tmpVector2);
		tmpVector.Subtraction(tmpVector2, tmpVector3);
		tmpVector3.Division((double)ParabolaMoveConfig.Duration, PlaneVelocity);
		GravityDir.Multiply((double)ParabolaMoveConfig.GravityAccelerationAbs, tmpVector4);
		tmpVector2.Addition(tmpVector4.MultiplyEqual(-0.5 * (double)ParabolaMoveConfig.Duration * (double)ParabolaMoveConfig.Duration), CurrentGravityUpVelocity);
		CurrentGravityUpVelocity.DivisionEqual((double)ParabolaMoveConfig.Duration);
		BaseTagComponent component = OwnerEntity.GetComponent<BaseTagComponent>();
		foreach (var (value, flag2) in CommonConfig.ModifyVehicleTagsOnEnter)
		{
			if (flag2)
			{
				component?.AddTag(value);
			}
			else
			{
				component?.RemoveTag(value);
			}
		}
		return true;
	}

	public override void OnExit()
	{
		BaseTagComponent component = OwnerEntity.GetComponent<BaseTagComponent>();
		foreach (var (value, flag2) in CommonConfig.ModifyVehicleTagsOnExit)
		{
			if (flag2)
			{
				component?.AddTag(value);
			}
			else
			{
				component?.RemoveTag(value);
			}
		}
	}

	public override bool GetVelocity(Vector outVelocity)
	{
		CurrentGravityUpVelocity.Addition(PlaneVelocity, outVelocity);
		return true;
	}

	public void TickUpdateMove(float deltaSeconds)
	{
		float num = Math.Min(Math.Min(ParabolaMoveConfig.Duration - CurrentMovingTime, deltaSeconds), BasicRailMoveConfig.MaxDeltaTimeForMoveUpdate);
		CurrentMovingTime += num;
		Vector tmpVector = TmpVector1;
		Vector tmpVector2 = TmpVector2;
		Vector tmpVector3 = TmpVector3;
		PlaneVelocity.Addition(CurrentGravityUpVelocity, tmpVector2);
		tmpVector2.Multiply((double)num, tmpVector3);
		GravityDir.Multiply(0.5 * (double)ParabolaMoveConfig.GravityAccelerationAbs * (double)num * (double)num, tmpVector);
		tmpVector3.AdditionEqual(tmpVector);
		CurrentLocation.AdditionEqual(tmpVector3);
		Vector tmpVector4 = TmpVector1;
		GravityDir.Multiply((double)(ParabolaMoveConfig.GravityAccelerationAbs * num), tmpVector4);
		CurrentGravityUpVelocity.AdditionEqual(tmpVector4);
		Rotator.Lerp(StartRotation, EndRotation, CurrentMovingTime / ParabolaMoveConfig.Duration, CurrentRotator);
	}

	private void ApplyMove()
	{
		if (!CommonConfig.EnableBlockingCheck || !IsBlocked)
		{
			Vector tmpVector = TmpVector1;
			bool velocity = GetVelocity(tmpVector);
			MoveUpdater?.Invoke(CurrentLocation, CurrentRotator, velocity ? tmpVector : null, CommonConfig.EnableBlockingCheck);
		}
	}

	private void UpdateIsFinishMove()
	{
		if (CommonConfig.EnableBlockingCheck && IsBlocked && BlockingTime > CommonConfig.MaxBlockingTimeOut)
		{
			IsFinishMove = true;
			IsFinishMoveOnFailure = true;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("BlockingTime", BlockingTime);
			buffer[1] = ("CurrentLocation", CurrentLocation);
			instance.Warn((ELogModule)314, (ELogAuthor)40, "[MotorcycleJumpAlongRailMoveData] Finish move on blocking", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			IsFinishMove = CurrentMovingTime >= ParabolaMoveConfig.Duration;
		}
	}

	private void UpdateIsBlocked(float deltaSeconds)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (!CommonConfig.EnableBlockingCheck || IsFinishMove)
		{
			return;
		}
		VehicleActorComponent component = OwnerEntity.GetComponent<VehicleActorComponent>();
		VehicleMoveComponent component2 = OwnerEntity.GetComponent<VehicleMoveComponent>();
		if (component != null && component2 != null && component2.VehicleMovement != null)
		{
			bool isBlocked = IsBlocked;
			TmpTransform1.Set((IVector)(object)CurrentLocation, (IQuat)(object)CurrentRotator.Quaternion((Quat)null), (IVector)(object)Vector.OneVectorProxy);
			IsBlocked = !component2.VehicleMovement.IsValidTransform(TmpTransform1.ToUeTransform(), new TArray<AActor>());
			if (IsBlocked)
			{
				float num = (isBlocked ? Math.Min(deltaSeconds, BasicRailMoveConfig.MaxDeltaTimeForMoveUpdate) : 0f);
				BlockingTime += num;
			}
			else
			{
				BlockingTime = 0f;
			}
		}
	}
}
