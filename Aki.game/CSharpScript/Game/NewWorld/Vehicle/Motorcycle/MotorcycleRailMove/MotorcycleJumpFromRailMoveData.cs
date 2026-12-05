using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MotorcycleRailMove;

public class MotorcycleJumpFromRailMoveData(Entity owner, MotorcycleRailComponent? relatedRail) : MotorcycleRailMoveDataBase(EMotorcycleRailMoveDataType.JumpFromRail, owner, relatedRail)
{
	public readonly MotorcycleRailMoveConfig MoveConfig = new MotorcycleRailMoveConfig();

	public SplineCurve? Spline;

	public List<IMotorSlideSplinePoint> SplinePointOptions = new List<IMotorSlideSplinePoint>();

	public Vector GravityDir = Vector.Create();

	public EMotorcycleSide JumpSideDir = EMotorcycleSide.Middle;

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

	private readonly Vector TmpVector1 = Vector.Create();

	private readonly Vector TmpVector2 = Vector.Create();

	private readonly Vector TmpVector3 = Vector.Create();

	private readonly Vector TmpVector4 = Vector.Create();

	private readonly Vector TmpVector5 = Vector.Create();

	private readonly Transform TmpTransform1 = Transform.Create();

	private bool IsBlocked;

	private float BlockingTime;

	private JumpOffRailConfig JumpOffRailConfig => MoveConfig.JumpOffRailConfig;

	private ParabolaMoveConfig ParabolaMoveConfig => MoveConfig.JumpOffRailConfig.ParabolaMoveConfig;

	private CommonConfig CommonConfig => MoveConfig.JumpOffRailConfig.CommonConfig;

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
		if (Spline == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("SplineId", RelatedRail?.GetRailSplineId());
			instance.Error((ELogModule)314, (ELogAuthor)40, "[MotorcycleJumpFromRailMoveData] OnEnter Failed: Spline is undefined", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		if (ParabolaMoveConfig.Duration <= 0f)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("SplineId", RelatedRail?.GetRailSplineId());
			buffer[1] = ("Duration", ParabolaMoveConfig.Duration);
			instance2.Error((ELogModule)314, (ELogAuthor)40, "[MotorcycleJumpFromRailMoveData] OnEnter Failed: Duration有误", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		TRailMoveGetter? moveGetter = MoveGetter;
		if (moveGetter == null || !moveGetter(StartLocation, StartRotation))
		{
			Log instance3 = Log.Instance;
			(string, object) reference2 = ("SplineId", RelatedRail?.GetRailSplineId());
			instance3.Error((ELogModule)314, (ELogAuthor)40, "[MotorcycleJumpFromRailMoveData] OnEnter Failed: 拿不到位置旋转", new ReadOnlySpan<(string, object)>(in reference2));
			return false;
		}
		CurrentLocation.FromUeVector(StartLocation);
		CurrentRotator.FromUeRotator(StartRotation);
		Vector tmpVector = TmpVector1;
		Vector tmpVector2 = TmpVector2;
		Vector tmpVector3 = TmpVector3;
		Vector tmpVector4 = TmpVector4;
		Vector tmpVector5 = TmpVector5;
		if (lastRailMoveData == null || !lastRailMoveData.GetVelocity(tmpVector))
		{
			TRailMoveGetter? moveGetter2 = MoveGetter;
			if (moveGetter2 == null || !moveGetter2(null, null, tmpVector))
			{
				Log instance4 = Log.Instance;
				(string, object) reference3 = ("SplineId", RelatedRail?.GetRailSplineId());
				instance4.Error((ELogModule)314, (ELogAuthor)40, "[MotorcycleJumpFromRailMoveData] OnEnter Failed: 拿不到速度", new ReadOnlySpan<(string, object)>(in reference3));
				return false;
			}
		}
		if (tmpVector.IsNearlyZero(1.0))
		{
			tmpVector.Reset();
		}
		CurrentRotator.Quaternion((Quat)null).GetForwardVector(tmpVector2);
		if (tmpVector2.IsNearlyZero(9.999999747378752E-05))
		{
			Log instance5 = Log.Instance;
			(string, object) reference4 = ("SplineId", RelatedRail?.GetRailSplineId());
			instance5.Warn((ELogModule)314, (ELogAuthor)40, "[MotorcycleJumpFromRailMoveData] OnEnter Failed: 朝向出错", new ReadOnlySpan<(string, object)>(in reference4));
			return false;
		}
		if (!tmpVector.IsNearlyZero(9.999999747378752E-05) && MathUtils.Instance.DotProduct((IVector)(object)tmpVector, (IVector)(object)tmpVector2) < 0.0)
		{
			Log instance6 = Log.Instance;
			(string, object) reference5 = ("SplineId", RelatedRail?.GetRailSplineId());
			instance6.Warn((ELogModule)314, (ELogAuthor)40, "[MotorcycleJumpFromRailMoveData] OnEnter Failed: 朝向和运动方向相反", new ReadOnlySpan<(string, object)>(in reference5));
			return false;
		}
		int num = 0;
		if (JumpSideDir == EMotorcycleSide.Left)
		{
			num = -1;
		}
		else if (JumpSideDir == EMotorcycleSide.Right)
		{
			num = 1;
		}
		tmpVector3.Set(0.0, (double)(JumpOffRailConfig.SideOffsetAbs * (float)num), 0.0);
		StartRotation.Quaternion((Quat)null).RotateVector(tmpVector3, tmpVector3);
		StartLocation.Addition(tmpVector3, EndLocation);
		tmpVector.Multiply((double)ParabolaMoveConfig.Duration, tmpVector3);
		EndLocation.Addition(tmpVector3, EndLocation);
		StartRotation.Quaternion((Quat)null).GetForwardVector(tmpVector4);
		GravityDir.UnaryNegation(tmpVector5);
		MathUtils.Instance.LookRotationForwardFirst(tmpVector4, tmpVector5, (object)EndRotation);
		Vector tmpVector6 = TmpVector1;
		Vector tmpVector7 = TmpVector2;
		Vector tmpVector8 = TmpVector3;
		Vector tmpVector9 = TmpVector4;
		EndLocation.Subtraction(StartLocation, tmpVector6);
		double num2 = Vector.DotProduct(tmpVector6, GravityDir);
		GravityDir.Multiply(num2, tmpVector7);
		tmpVector6.Subtraction(tmpVector7, tmpVector8);
		tmpVector8.Division((double)ParabolaMoveConfig.Duration, PlaneVelocity);
		GravityDir.Multiply((double)ParabolaMoveConfig.GravityAccelerationAbs, tmpVector9);
		tmpVector7.Addition(tmpVector9.MultiplyEqual((double)(-0.5f * ParabolaMoveConfig.Duration * ParabolaMoveConfig.Duration)), CurrentGravityUpVelocity);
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
		float val = Math.Min(ParabolaMoveConfig.Duration - CurrentMovingTime, deltaSeconds);
		val = Math.Min(val, BasicRailMoveConfig.MaxDeltaTimeForMoveUpdate);
		CurrentMovingTime += val;
		Vector tmpVector = TmpVector1;
		Vector tmpVector2 = TmpVector2;
		Vector tmpVector3 = TmpVector3;
		PlaneVelocity.Addition(CurrentGravityUpVelocity, tmpVector2);
		tmpVector2.Multiply((double)val, tmpVector3);
		GravityDir.Multiply((double)(0.5f * ParabolaMoveConfig.GravityAccelerationAbs * val * val), tmpVector);
		tmpVector3.AdditionEqual(tmpVector);
		CurrentLocation.AdditionEqual(tmpVector3);
		Vector tmpVector4 = TmpVector1;
		GravityDir.Multiply((double)(ParabolaMoveConfig.GravityAccelerationAbs * val), tmpVector4);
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
			instance.Warn((ELogModule)314, (ELogAuthor)40, "[MotorcycleJumpFromRailMoveData] Finish move on blocking", (ReadOnlySpan<(string, object)>)buffer);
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
			IsBlocked = !component2.VehicleMovement.IsValidTransform(TmpTransform1.ToUeTransform(), (TArray<AActor>)null);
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
