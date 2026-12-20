using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MotorcycleRailMove;

public class MotorcycleAccelerateAlongRailMoveData(Entity owner, MotorcycleRailComponent? relatedRail) : MotorcycleRailMoveDataBase(EMotorcycleRailMoveDataType.AccelerateAlongRail, owner, relatedRail)
{
	public readonly MotorcycleRailMoveConfig MoveConfig = new MotorcycleRailMoveConfig();

	public SplineCurve? Spline;

	public List<IMotorSlideSplinePoint> SplinePointOptions = new List<IMotorSlideSplinePoint>();

	public TRailMoveUpdater? MoveUpdater;

	public TRailMoveGetter? MoveGetter;

	private float CurrentSpeed;

	private float TargetSpeed;

	private float Acceleration;

	private float CurrentDistAlongSpline;

	private bool IsMoveAlongSplineForward = true;

	private readonly Vector CurrentLocation = Vector.Create();

	private readonly Rotator CurrentRotator = Rotator.Create();

	private readonly Vector TmpVector1 = Vector.Create();

	private readonly Vector TmpVector2 = Vector.Create();

	private readonly Vector TmpVector3 = Vector.Create();

	private readonly Vector TmpVector4 = Vector.Create();

	private readonly Vector TmpVector5 = Vector.Create();

	private readonly Transform TmpTransform1 = Transform.Create();

	private bool IsBlocked;

	private float BlockingTime;

	private int CurrentSegmentPointIndex = -1;

	private LinearMoveConfig LinearMoveConfig => MoveConfig.AccelerateAlongRailConfig.LinearMoveConfig;

	private CommonConfig CommonConfig => MoveConfig.AccelerateAlongRailConfig.CommonConfig;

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
			instance.Error((ELogModule)317, (ELogAuthor)40, "[MotorcycleAccelerateAlongRailMoveData] OnEnter Failed: Spline is undefined", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		if (MoveGetter == null || !MoveGetter(CurrentLocation, CurrentRotator))
		{
			Log instance2 = Log.Instance;
			(string, object) reference2 = ("SplineId", RelatedRail?.GetRailSplineId());
			instance2.Error((ELogModule)317, (ELogAuthor)40, "[MotorcycleAccelerateAlongRailMoveData] OnEnter Failed: 拿不到位置旋转", new ReadOnlySpan<(string, object)>(in reference2));
			return false;
		}
		float num = Spline.FindInputKeyClosestToWorldLocation(CurrentLocation);
		CurrentDistAlongSpline = MathUtils.Instance.Clamp(Spline.GetDistanceAlongSplineAtSplineInputKey(num), 0f, Spline.GetSplineLength());
		Spline.GetLocationAtSplineInputKey(num, (ESplineCoordinateSpace)1, CurrentLocation);
		Vector tmpVector = TmpVector1;
		Vector tmpVector2 = TmpVector2;
		Vector tmpVector3 = TmpVector3;
		Vector tmpVector4 = TmpVector4;
		Vector tmpVector5 = TmpVector5;
		if ((lastRailMoveData == null || !lastRailMoveData.GetVelocity(tmpVector)) && (MoveGetter == null || !MoveGetter(null, null, tmpVector)))
		{
			Log instance3 = Log.Instance;
			(string, object) reference3 = ("SplineId", RelatedRail?.GetRailSplineId());
			instance3.Error((ELogModule)317, (ELogAuthor)40, "[MotorcycleAccelerateAlongRailMoveData] OnEnter Failed: 拿不到速度", new ReadOnlySpan<(string, object)>(in reference3));
			return false;
		}
		if (tmpVector.IsNearlyZero(1.0))
		{
			tmpVector.Reset();
		}
		CurrentRotator.Quaternion((Quat)null).GetForwardVector(tmpVector2);
		if (tmpVector2.IsNearlyZero(9.999999747378752E-05))
		{
			Log instance4 = Log.Instance;
			(string, object) reference4 = ("SplineId", RelatedRail?.GetRailSplineId());
			instance4.Warn((ELogModule)317, (ELogAuthor)40, "[MotorcycleAccelerateAlongRailMoveData] OnEnter Failed: 朝向出错", new ReadOnlySpan<(string, object)>(in reference4));
			return false;
		}
		double num2 = MathUtils.Instance.DotProduct((IVector)(object)tmpVector, (IVector)(object)tmpVector2);
		if (!tmpVector.IsNearlyZero(9.999999747378752E-05) && num2 < 0.0)
		{
			tmpVector2.Multiply(num2, tmpVector3);
			tmpVector.SubtractionEqual(tmpVector3);
			if (tmpVector.IsNearlyZero(1.0))
			{
				tmpVector.Reset();
			}
		}
		Spline.GetDirectionAtDistanceAlongSpline(CurrentDistAlongSpline, (ESplineCoordinateSpace)1, tmpVector4);
		double num3 = Vector.DotProduct(tmpVector4, tmpVector2);
		if (MathUtils.Instance.IsNearlyZero(num3, (double?)null))
		{
			Log instance5 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("SplineId", RelatedRail?.GetRailSplineId());
			buffer[1] = ("SplineDir", tmpVector4);
			buffer[2] = ("CurrentRotForward", tmpVector2);
			instance5.Warn((ELogModule)317, (ELogAuthor)40, "[MotorcycleAccelerateAlongRailMoveData] OnEnter Failed: 朝向和样条方向点乘为0", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		IsMoveAlongSplineForward = num3 > 0.0;
		if (!IsMoveAlongSplineForward)
		{
			tmpVector4.UnaryNegation(tmpVector4);
		}
		double value = Vector.DotProduct(tmpVector4, tmpVector);
		CurrentSpeed = (float)MathUtils.Instance.Clamp(Math.Abs(value), (double)LinearMoveConfig.MinSpeed, (double)LinearMoveConfig.MaxSpeed);
		Spline.GetQuaternionAtDistanceAlongSpline(CurrentDistAlongSpline, (ESplineCoordinateSpace)1, MathUtils.Instance.CommonTempQuat);
		MathUtils.Instance.CommonTempQuat.GetUpVector(tmpVector5);
		MathUtils.Instance.LookRotationForwardFirst(tmpVector4, tmpVector5, (object)CurrentRotator);
		BaseTagComponent component = OwnerEntity.GetComponent<BaseTagComponent>();
		foreach (var (value2, flag2) in CommonConfig.ModifyVehicleTagsOnEnter)
		{
			if (flag2)
			{
				component?.AddTag(value2);
			}
			else
			{
				component?.RemoveTag(value2);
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
		if (CurrentSegmentPointIndex != -1)
		{
			OnLeaveSegment(CurrentSegmentPointIndex);
		}
	}

	public override bool GetVelocity(Vector outVelocity)
	{
		if (Spline != null)
		{
			outVelocity.Reset();
			Spline.GetDirectionAtDistanceAlongSpline(CurrentDistAlongSpline, (ESplineCoordinateSpace)1, outVelocity);
			outVelocity.MultiplyEqual((double)MathUtils.Instance.Clamp(Math.Abs(CurrentSpeed), LinearMoveConfig.MinSpeed, LinearMoveConfig.MaxSpeed));
			if (!IsMoveAlongSplineForward)
			{
				outVelocity.MultiplyEqual(-1.0);
			}
			return true;
		}
		return base.GetVelocity(outVelocity);
	}

	public void TickUpdateMove(float deltaSeconds)
	{
		if (Spline == null)
		{
			return;
		}
		IMotorSlideSplinePoint currentSegmentPointOption = GetCurrentSegmentPointOption();
		TargetSpeed = Math.Abs(((currentSegmentPointOption != null) ? currentSegmentPointOption.MaxSpeed : ((float?)null)) ?? BasicRailMoveConfig.DefaultMoveSpeed);
		Acceleration = Math.Abs(((currentSegmentPointOption != null) ? currentSegmentPointOption.AbsAcceleration : ((float?)null)).GetValueOrDefault());
		if (MathUtils.Instance.IsNearlyZero((double)CurrentSpeed, (double?)null) && MathUtils.Instance.IsNearlyZero((double)Acceleration, (double?)null))
		{
			CurrentSpeed = BasicRailMoveConfig.DefaultMoveSpeed;
		}
		float num = Math.Min(deltaSeconds, BasicRailMoveConfig.MaxDeltaTimeForMoveUpdate);
		float num2 = MathUtils.Instance.Clamp(Math.Abs(CurrentSpeed), LinearMoveConfig.MinSpeed, LinearMoveConfig.MaxSpeed);
		float num3 = MathUtils.Instance.Clamp(Math.Abs(TargetSpeed), LinearMoveConfig.MinSpeed, LinearMoveConfig.MaxSpeed);
		float num4 = Math.Abs(Acceleration) * (float)((num3 - num2 > 0f) ? 1 : (-1));
		float num5 = Math.Abs(num3 - num2);
		float num6 = (IsMoveAlongSplineForward ? Math.Abs(Spline.GetSplineLength() - CurrentDistAlongSpline) : Math.Abs(0f - CurrentDistAlongSpline));
		float num7 = num4 * num;
		float num8 = num;
		if (num4 != 0f && Math.Abs(num7) > num5)
		{
			num7 = num5;
			num8 = num7 / num4;
		}
		float num9 = num2 * num8 + 0.5f * num4 * num8 * num8;
		if (num9 > num6)
		{
			num9 = num6;
			if (num4 == 0f)
			{
				num7 = 0f;
				num8 = num9 / num2;
			}
			else
			{
				num7 = MathF.Sqrt(2f * num4 * num9 + num2 * num2) - num2;
				num8 = num7 / num4;
			}
		}
		float num10 = num - num8;
		float num11 = (num2 + num7) * num10;
		if (num9 + num11 > num6)
		{
			num11 = num6 - num9;
			num10 = num11 / (num2 + num7);
		}
		if (IsMoveAlongSplineForward)
		{
			CurrentSpeed = MathUtils.Instance.Clamp(num2 + num7, 0f, num3);
			CurrentDistAlongSpline = MathUtils.Instance.Clamp(CurrentDistAlongSpline + (num9 + num11), 0f, Spline.GetSplineLength());
		}
		else
		{
			CurrentSpeed = MathUtils.Instance.Clamp(num2 + num7, 0f, num3);
			CurrentDistAlongSpline = MathUtils.Instance.Clamp(CurrentDistAlongSpline - (num9 + num11), 0f, Spline.GetSplineLength());
		}
		Spline.GetLocationAtDistanceAlongSpline(CurrentDistAlongSpline, (ESplineCoordinateSpace)1, CurrentLocation);
		Vector tmpVector = TmpVector1;
		Vector tmpVector2 = TmpVector2;
		Spline.GetDirectionAtDistanceAlongSpline(CurrentDistAlongSpline, (ESplineCoordinateSpace)1, tmpVector);
		if (!IsMoveAlongSplineForward)
		{
			tmpVector.UnaryNegation(tmpVector);
		}
		Spline.GetQuaternionAtDistanceAlongSpline(CurrentDistAlongSpline, (ESplineCoordinateSpace)1, MathUtils.Instance.CommonTempQuat);
		MathUtils.Instance.CommonTempQuat.GetUpVector(tmpVector2);
		MathUtils.Instance.LookRotationForwardFirst(tmpVector, tmpVector2, (object)CurrentRotator);
		UpdateCurrentSegmentPointIndex();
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
			instance.Warn((ELogModule)317, (ELogAuthor)40, "[MotorcycleAccelerateAlongRailMoveData] Finish move on blocking", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (Spline != null)
		{
			if (IsMoveAlongSplineForward)
			{
				IsFinishMove = CurrentDistAlongSpline >= Spline.GetSplineLength();
			}
			else
			{
				IsFinishMove = CurrentDistAlongSpline <= 0f;
			}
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

	private void UpdateCurrentSegmentPointIndex()
	{
		int? num = (IsFinishMove ? GetCurrentSegmentPointIndex() : new int?(-1));
		if (!num.HasValue || CurrentSegmentPointIndex == num)
		{
			return;
		}
		if (num == -1)
		{
			OnLeaveSegment(CurrentSegmentPointIndex);
			CurrentSegmentPointIndex = num.Value;
		}
		else if (CurrentSegmentPointIndex == -1)
		{
			CurrentSegmentPointIndex = num.Value;
			OnEnterSegment(CurrentSegmentPointIndex);
		}
		else if (IsMoveAlongSplineForward)
		{
			while (CurrentSegmentPointIndex < num)
			{
				OnLeaveSegment(CurrentSegmentPointIndex);
				CurrentSegmentPointIndex++;
				OnEnterSegment(CurrentSegmentPointIndex);
			}
		}
		else
		{
			while (CurrentSegmentPointIndex > num)
			{
				OnLeaveSegment(CurrentSegmentPointIndex);
				CurrentSegmentPointIndex--;
				OnEnterSegment(CurrentSegmentPointIndex);
			}
		}
	}

	private void OnEnterSegment(int pointIndex)
	{
		if (pointIndex != -1)
		{
			IMotorSlideSplinePoint val = SplinePointOptions[pointIndex];
			if (val != null && val.SubCameraTag != 0)
			{
				OwnerEntity.GetComponent<BaseTagComponent>()?.AddTag(val.SubCameraTag);
			}
		}
	}

	private void OnLeaveSegment(int pointIndex)
	{
		if (pointIndex != -1)
		{
			IMotorSlideSplinePoint val = SplinePointOptions[pointIndex];
			if (val != null && val.SubCameraTag != 0)
			{
				OwnerEntity.GetComponent<BaseTagComponent>()?.RemoveTag(val.SubCameraTag);
			}
		}
	}

	public IMotorSlideSplinePoint? GetCurrentSegmentPointOption()
	{
		if (Spline == null)
		{
			return null;
		}
		float inputKeyAtDistanceAlongSpline = Spline.GetInputKeyAtDistanceAlongSpline(CurrentDistAlongSpline);
		int nearestPositionIndexAtInputKey = Spline.GetNearestPositionIndexAtInputKey(inputKeyAtDistanceAlongSpline);
		return SplinePointOptions[nearestPositionIndexAtInputKey];
	}

	public int? GetCurrentSegmentPointIndex()
	{
		if (Spline == null)
		{
			return null;
		}
		float inputKeyAtDistanceAlongSpline = Spline.GetInputKeyAtDistanceAlongSpline(CurrentDistAlongSpline);
		return Spline.GetNearestPositionIndexAtInputKey(inputKeyAtDistanceAlongSpline);
	}

	public bool GetIsMoveAlongSplineForward()
	{
		return IsMoveAlongSplineForward;
	}
}
