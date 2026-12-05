using System;
using System.Collections.Generic;
using CSharpScript.Game.NewWorld.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MotorcycleRailMove;

public class MotorcycleSimpleMoveToRailMoveData(Entity owner, MotorcycleRailComponent? relatedRail) : MotorcycleRailMoveDataBase(EMotorcycleRailMoveDataType.SimpleMoveToRail, owner, relatedRail)
{
	public readonly MotorcycleRailMoveConfig MoveConfig = new MotorcycleRailMoveConfig();

	public SplineCurve? TargetSpline;

	public TRailMoveUpdater? MoveUpdater;

	public TRailMoveGetter? MoveGetter;

	private readonly Vector StartLocation = Vector.Create();

	private readonly Vector TargetLocation = Vector.Create();

	private readonly Vector Velocity = Vector.Create();

	private readonly Quat StartQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat TargetQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private float Time;

	private float CurrentTime;

	private readonly Vector CurrentLocation = Vector.Create();

	private readonly Rotator CurrentRotator = Rotator.Create();

	private readonly RailMoveContext RailMoveContext = new RailMoveContext();

	private readonly Vector TmpVector1 = Vector.Create();

	private readonly Rotator TmpRotator1 = Rotator.Create();

	private readonly Transform TmpTransform1 = Transform.Create();

	private bool IsBlocked;

	private float BlockingTime;

	private DirectlyEnterRailConfig DirectlyEnterRailConfig => MoveConfig.DirectlyEnterRailConfig;

	private LinearMoveConfig LinearMoveConfig => MoveConfig.DirectlyEnterRailConfig.LinearMoveConfig;

	private CommonConfig CommonConfig => MoveConfig.DirectlyEnterRailConfig.CommonConfig;

	private BasicRailMoveConfig BasicRailMoveConfig => MoveConfig.BasicRailMoveConfig;

	public override bool OnEnter(MotorcycleRailMoveDataBase? lastRailMoveData)
	{
		if (TargetSpline == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("SplineId", RelatedRail?.GetRailSplineId());
			instance.Error((ELogModule)314, (ELogAuthor)40, "[MotorcycleSimpleMoveToRailMoveData] OnEnter Failed: Spline is undefined", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		Rotator tmpRotator = TmpRotator1;
		if (MoveGetter == null || !MoveGetter(StartLocation, tmpRotator))
		{
			Log instance2 = Log.Instance;
			(string, object) reference2 = ("SplineId", RelatedRail?.GetRailSplineId());
			instance2.Error((ELogModule)314, (ELogAuthor)40, "[MotorcycleSimpleMoveToRailMoveData] OnEnter Failed: 拿不到位置旋转", new ReadOnlySpan<(string, object)>(in reference2));
			return false;
		}
		tmpRotator.Quaternion(StartQuat);
		RailMoveContext.SourceLoc.FromUeVector(StartLocation);
		StartQuat.Rotator(RailMoveContext.SourceRot);
		RailMoveContext.RailSpline = TargetSpline;
		if ((lastRailMoveData == null || !lastRailMoveData.GetVelocity(RailMoveContext.SourceVel)) && (MoveGetter == null || !MoveGetter(null, null, RailMoveContext.SourceVel)))
		{
			Log instance3 = Log.Instance;
			(string, object) reference3 = ("SplineId", RelatedRail?.GetRailSplineId());
			instance3.Error((ELogModule)314, (ELogAuthor)40, "[MotorcycleSimpleMoveToRailMoveData] OnEnter Failed: 拿不到速度", new ReadOnlySpan<(string, object)>(in reference3));
			return false;
		}
		if (RailMoveContext.SourceVel.IsNearlyZero(1.0))
		{
			RailMoveContext.SourceVel.Reset();
		}
		List<TRailMoveChecker> checkList = new List<TRailMoveChecker>
		{
			MotorcycleRailMoveUtils.Instance.RailMoveCheckerCheckVehicleNotReverseMove,
			MotorcycleRailMoveUtils.Instance.RailMoveCheckerCheckAngleBetweenVehicleUpAndRailUp,
			MotorcycleRailMoveUtils.Instance.RailMoveCheckerCheckAngleBetweenVehicleForwardAndRailTangent,
			MotorcycleRailMoveUtils.Instance.RailMoveCheckerCheckAngleBetweenVehicleVelocityAndRailTangent,
			MotorcycleRailMoveUtils.Instance.RailMoveCheckerCheckRailLenLeft,
			MotorcycleRailMoveUtils.Instance.RailMoveCheckerCheckRelativeLocation
		};
		RailMoveContext.IsForward = true;
		bool flag = MotorcycleRailMoveUtils.Instance.CalcRailMoveTargetNotAdvanceBySpeed(RailMoveContext, DirectlyEnterRailConfig.LinearMoveConfig.MinSpeed, DirectlyEnterRailConfig.LinearMoveConfig.MaxSpeed);
		if (flag)
		{
			flag = MotorcycleRailMoveUtils.Instance.ExecCheckList(RailMoveContext, DirectlyEnterRailConfig.EnterRailCondition, checkList, bEnableLog: true, GetType().Name);
		}
		if (!flag)
		{
			RailMoveContext.IsForward = false;
			flag = MotorcycleRailMoveUtils.Instance.CalcRailMoveTargetNotAdvanceBySpeed(RailMoveContext, DirectlyEnterRailConfig.LinearMoveConfig.MinSpeed, DirectlyEnterRailConfig.LinearMoveConfig.MaxSpeed);
			if (flag)
			{
				flag = MotorcycleRailMoveUtils.Instance.ExecCheckList(RailMoveContext, DirectlyEnterRailConfig.EnterRailCondition, checkList, bEnableLog: true, GetType().Name);
			}
		}
		if (!flag)
		{
			Log instance4 = Log.Instance;
			(string, object) reference4 = ("SplineId", RelatedRail?.GetRailSplineId());
			instance4.Warn((ELogModule)314, (ELogAuthor)40, "[MotorcycleSimpleMoveToRailMoveData] OnEnter Failed: 计算终点并检查失败", new ReadOnlySpan<(string, object)>(in reference4));
			return false;
		}
		TargetLocation.FromUeVector(RailMoveContext.RailMoveTarget.TargetLoc);
		RailMoveContext.RailMoveTarget.TargetRot.Quaternion(TargetQuat);
		Vector tmpVector = TmpVector1;
		TargetLocation.Subtraction(StartLocation, tmpVector);
		double num = tmpVector.Size();
		tmpVector.Normalize(9.99999993922529E-09);
		double num2 = RailMoveContext.SourceVel.DotProduct(tmpVector);
		if (MathUtils.Instance.IsNearlyZero(num2, (double?)null) || num2 < 0.0)
		{
			num2 = BasicRailMoveConfig.DefaultMoveSpeed;
		}
		num2 = MathUtils.Instance.Clamp(num2, (double)LinearMoveConfig.MinSpeed, (double)LinearMoveConfig.MaxSpeed);
		tmpVector.Multiply(num2, Velocity);
		Time = (float)(num / num2);
		BaseTagComponent component = OwnerEntity.GetComponent<BaseTagComponent>();
		foreach (var (value, flag3) in DirectlyEnterRailConfig.CommonConfig.ModifyVehicleTagsOnEnter)
		{
			if (flag3)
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
		foreach (var (value, flag2) in DirectlyEnterRailConfig.CommonConfig.ModifyVehicleTagsOnExit)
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

	public override void OnTick(float deltaSeconds)
	{
		TickUpdateMove(deltaSeconds);
		UpdateIsBlocked(deltaSeconds);
		ApplyMove();
		UpdateIsFinishMove();
	}

	public override bool GetVelocity(Vector outVelocity)
	{
		outVelocity.DeepCopy(Velocity);
		return true;
	}

	public void TickUpdateMove(float deltaSeconds)
	{
		float val = Math.Min(Time - CurrentTime, deltaSeconds);
		val = Math.Min(val, BasicRailMoveConfig.MaxDeltaTimeForMoveUpdate);
		CurrentTime += val;
		Velocity.Multiply((double)CurrentTime, CurrentLocation);
		CurrentLocation.AdditionEqual(StartLocation);
		Quat.Slerp(StartQuat, TargetQuat, CurrentTime / Time, MathUtils.Instance.CommonTempQuat);
		MathUtils.Instance.CommonTempQuat.Rotator(CurrentRotator);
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
			Log.Instance.Warn((ELogModule)314, (ELogAuthor)40, "[MotorcycleSimpleMoveToRailMoveData] Finish move on blocking", new ReadOnlySpan<(string, object)>(("BlockingTime", (object)BlockingTime)));
		}
		else
		{
			IsFinishMove = CurrentTime >= Time;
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
