using System;
using UnrealEngine;

public class MotorcycleSplineMoveComponent : VehicleSplineMoveComponent
{
	public class RoadBlockDetectRecord
	{
		public float StartDist;

		public float EndDist;

		public int DetectFrame = -1;

		public float BlockDist = -1f;
	}

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor redColor = new FLinearColor(1f, 0f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor greenColor = new FLinearColor(0f, 1f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor yellowColor = new FLinearColor(1f, 1f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor blueColor = new FLinearColor(0f, 0f, 1f, 1f);

	private const float AUTOPILOT_BRAKING_THRESHOLD_MIN = 30f;

	private const float AUTOPILOT_BRAKING_THRESHOLD_MAX = 90f;

	private const float ROAD_BLOCK_DETECT_RADIUS = 15f;

	private const float ROAD_BLOCK_DETECT_DIS = 4000f;

	private const float ROAD_BLOCK_DETECT_MAX_ANGLE = 10f;

	[StaticVariableRuleIgnore]
	private static readonly double ROAD_BLOCK_DETECT_MAX_ANGLE_COS = Math.Cos(0.1745329201221466);

	private const float ROAD_BLOCK_DETECT_HEIGHT = 100f;

	private const float ROAD_BLOCK_RIGHT_OFFSET = -500f;

	private const float ROAD_BLOCK_NEW_PREDICT_DIST = 1000f;

	private const float ROAD_BLOCK_DETECT_ADD_DIST_AT_END = 100f;

	private const int MAX_DETECT_TIMES_ONE_FRAME = 1;

	private const int PARTITION_SEARCH_RADIUS_MIN = 200;

	private const int PARTITION_SEARCH_RADIUS_MAX = 50000;

	private const int ROAD_BLOCK_DETECTE_MAX_CACHE_FRAME = 15;

	[StaticVariableRuleIgnore]
	private static readonly float MIN_DETECT_DIST = 266.66666f;

	private const string PROFILE_KEY = "Motor SplineMove RoadBlock";

	private readonly Stat OnTick1 = Stat.Create("MotorcycleSplineMoveComponent Tick", "", "");

	protected Quat QuatDelta = Quat.Create(0.0, 0.0, 0.0, 1.0);

	protected Vector MoveDelta = Vector.Create();

	protected bool AutopilotBrakingInternal;

	protected bool AutopilotSprintInternal;

	private DoublyLinkedList<RoadBlockDetectRecord>? DetectedRecordList;

	public bool IsDebug;

	protected bool AutopilotBraking
	{
		get
		{
			return AutopilotBrakingInternal;
		}
		set
		{
			if (AutopilotBrakingInternal != value)
			{
				AutopilotBrakingInternal = value;
				MotorcycleMoveComponent component = ((EntityComponent)this).Entity.GetComponent<MotorcycleMoveComponent>();
				if (component != null)
				{
					component.BackBraking = value;
				}
			}
		}
	}

	protected bool AutopilotSprint
	{
		get
		{
			return AutopilotSprintInternal;
		}
		set
		{
			if (AutopilotSprintInternal != value)
			{
				AutopilotSprintInternal = value;
				if (value)
				{
					TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["载具.摩托.移动.冲刺.路网自动"]);
				}
				else
				{
					TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["载具.摩托.移动.冲刺.路网自动"]);
				}
			}
		}
	}

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInit()
	{
		DetectedRecordList = new DoublyLinkedList<RoadBlockDetectRecord>((RoadBlockDetectRecord)null);
		return ((EntityComponent)this).OnInit();
	}

	protected override void PositionAdjust(float timeKey, float deltaSeconds)
	{
		CalAdjustRotation(timeKey, deltaSeconds);
		PositionAdjustCommon(timeKey, deltaSeconds);
	}

	protected override void MoveToTargetLocation(float deltaSeconds)
	{
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		if (IsDebug)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("TimeKey", SplineTimeKey);
			buffer[1] = ("Current", VehicleActorComp.ActorLocationProxy);
			buffer[2] = ("Target", TargetLocation);
			buffer[3] = ("QuatDelta", QuatDelta);
			instance.Warn((ELogModule)84, (ELogAuthor)6, "SplineMove MoveToTargetLocation", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (TargetLocation.Equals(VehicleActorComp.ActorLocationProxy, 9.999999747378752E-05) && QuatDelta.Equals(Quat.IdentityProxy, 0.0001f))
		{
			return;
		}
		VehicleActorComponent? vehicleActorComp = VehicleActorComp;
		object obj;
		if (vehicleActorComp == null)
		{
			obj = null;
		}
		else
		{
			TsBaseVehicle? vehicleOwner = vehicleActorComp.VehicleOwner;
			obj = ((vehicleOwner != null) ? ((AKuroBaseVehicle)vehicleOwner).VehicleMovementComponent : null);
		}
		UKuroVehicleMovementComponent val = (UKuroVehicleMovementComponent)obj;
		if (val == null)
		{
			base.MoveToTargetLocation(deltaSeconds);
			ActorComp.AddActorWorldRotation(QuatDelta.Rotator((Rotator)null).ToUeRotator(), "MotorSplineMove");
			ActorComp.ResetRotationCachedTime();
			return;
		}
		TargetLocation.Subtraction(ActorComp.ActorLocationProxy, TmpVector);
		Vector tmpVector = TmpVector1;
		FVector motorNormal = val.GetMotorNormal();
		tmpVector.FromUeVector(ref motorNormal);
		double num = TmpVector.DotProduct(TmpVector1);
		if (num < 0.0)
		{
			MoveDelta.DeepCopy(TmpVector);
		}
		else
		{
			Vector.VectorPlaneProject(TmpVector, TmpVector1, MoveDelta);
		}
		if (IsDebug)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("dot", num);
			buffer2[1] = ("Offset", TmpVector);
			buffer2[2] = ("Normal", TmpVector1);
			buffer2[3] = ("MoveDelta", MoveDelta);
			instance2.Warn((ELogModule)84, (ELogAuthor)6, "SplineMove MoveToTargetLocation2", (ReadOnlySpan<(string, object)>)buffer2);
		}
		val.MoveMotorcycle(MoveDelta.ToUeVectorOld(), QuatDelta.ToUeQuat(), true);
		if (ActorComp?.DebugMovementComp != null)
		{
			ActorComp.DebugMovementComp.MarkDebugRecord("SplineMove.SetActorLocation", (EKDMRecordType)1);
		}
		ActorComp.ResetLocationCachedTime();
		ActorComp.ResetRotationCachedTime();
	}

	protected void CalAdjustRotation(float timeKey, float deltaSeconds)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Vector actorForwardProxy = ActorComp.ActorForwardProxy;
		float num = CurrentSplineMoveParams.PredictDist;
		if (!IsPositiveMoving)
		{
			num *= -1f;
		}
		USplineComponent spline = CurrentSplineMoveParams.Spline;
		float distanceAlongSplineAtSplineInputKey = spline.GetDistanceAlongSplineAtSplineInputKey(SplineTimeKey);
		Vector tmpVector = TmpVector;
		FVectorDouble val = spline.D_GetLocationAtDistanceAlongSpline(distanceAlongSplineAtSplineInputKey + num, (ESplineCoordinateSpace)1);
		tmpVector.FromUeVector(ref val);
		TmpVector.SubtractionEqual(ActorComp.ActorLocationProxy);
		SplineQuat.UnRotateVector(actorForwardProxy, TmpVector);
		bool flag = false;
		if (Math.Abs(TmpVector.Z) > (double)CurrentSplineMoveParams.AdjustFacingLimitPitchSin)
		{
			TmpVector.Z = (float)Math.Sign(TmpVector.Z) * CurrentSplineMoveParams.AdjustFacingLimitPitchSin;
			flag = true;
		}
		double num2 = Math.Sqrt(1.0 - TmpVector.Z * TmpVector.Z);
		if (MathUtils.Instance.IsNearlyZero(TmpVector.X, (double?)null) && MathUtils.Instance.IsNearlyZero(TmpVector.Y, (double?)null))
		{
			TmpVector.X = num2;
			TmpVector.Y = 0.0;
		}
		else
		{
			float num3 = CurrentSplineMoveParams.AdjustFacingLimit * ((float)Math.PI / 180f);
			if (CurrentSplineMoveParams?.AdjustFacingLimitCurve != null)
			{
				ActorComp.ActorLocationProxy.Subtraction(SplineLocation, TmpVector1);
				SplineQuat.UnRotateVector(TmpVector1, TmpVector1);
				double value = TmpVector1.Y / (double)CurrentSplineMoveParams.MaxOffsetDist;
				num3 *= CurrentSplineMoveParams.AdjustFacingLimitCurve.GetFloatValue((float)Math.Abs(value));
			}
			double num4 = Math.Atan2(TmpVector.Y, TmpVector.X);
			if (num4 > (double)num3)
			{
				TmpVector.X = Math.Cos(num3);
				TmpVector.Y = Math.Sin(num3);
				flag = true;
			}
			else if (num4 < (double)(0f - num3))
			{
				TmpVector.X = Math.Cos(0f - num3);
				TmpVector.Y = Math.Sin(0f - num3);
				flag = true;
			}
			else
			{
				TmpVector.X = Math.Cos(num4);
				TmpVector.Y = Math.Sin(num4);
			}
			Vector tmpVector2 = TmpVector;
			tmpVector2.X *= num2;
			Vector tmpVector3 = TmpVector;
			tmpVector3.Y *= num2;
		}
		if (flag)
		{
			if (IsDebug)
			{
				SplineQuat.UnRotateVector(ActorComp.ActorForwardProxy, TmpVector1);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray6<(string, object)> buffer = default;
				buffer[0] = ("TimeKey", SplineTimeKey);
				buffer[1] = ("OnlyForward", CurrentSplineMoveParams.OnlyForward);
				buffer[2] = ("Local", TmpVector1);
				buffer[3] = ("NewLocal", TmpVector);
				buffer[4] = ("Limit", CurrentSplineMoveParams.AdjustFacingLimit);
				buffer[5] = ("PitchCos", CurrentSplineMoveParams.AdjustFacingLimitPitchSin);
				instance.Warn((ELogModule)84, (ELogAuthor)6, "Motor SplineMove CalAdjustRotation", (ReadOnlySpan<(string, object)>)buffer);
			}
			SplineQuat.RotateVector(TmpVector, TmpVector1);
			Quat.FindBetween(actorForwardProxy, TmpVector1, QuatDelta);
		}
		else
		{
			QuatDelta.Reset();
		}
	}

	protected override void InputAdjust()
	{
		if (CurrentSplineMoveParams == null)
		{
			return;
		}
		if (CurrentSplineMoveParams.AutopilotRoute != null)
		{
			if (DetectRoadBlock())
			{
				InputAdjustInternal(0f, 0f, canAutoBrakeAndSprint: true, -500f, 1000f);
			}
			else
			{
				InputAdjustInternal(0f, 0f, canAutoBrakeAndSprint: true);
			}
			return;
		}
		if (CurrentSplineMoveParams.AutoDriveStandbyTime >= 0f && ((EntityComponent)this).Entity.GetComponent<MotorcycleInputComponent>().LastInputSeconds + (double)CurrentSplineMoveParams.AutoDriveStandbyTime <= Time.Instance.NowSeconds)
		{
			InputAdjustInternal(0f, 0f);
			return;
		}
		UCurveFloat inputCorrectionCurve = CurrentSplineMoveParams.InputCorrectionCurve;
		if (inputCorrectionCurve == null)
		{
			InputAdjustInternal(-1f, 1f);
			return;
		}
		TmpVector.DeepCopy(SplineDirection);
		if (!IsPositiveMoving)
		{
			TmpVector.MultiplyEqual(-1.0);
		}
		ActorComp.ActorLocationProxy.Subtraction(SplineLocation, TmpVector1);
		SplineQuat.UnRotateVector(TmpVector1, TmpVector1);
		TmpVector1.X = 0.0;
		double num = (Using3d ? TmpVector1.Size() : TmpVector1.Y) / (double)CurrentSplineMoveParams.MaxOffsetDist;
		float floatValue = inputCorrectionCurve.GetFloatValue((float)num);
		float left = 0f - inputCorrectionCurve.GetFloatValue((float)(0.0 - num));
		InputAdjustInternal(left, floatValue);
	}

	private void InputAdjustInternal(float left, float right, bool canAutoBrakeAndSprint = false, float predictRightOffset = 0f, float newPredictLength = 0f)
	{
		if (Using3d)
		{
			InputAdjust3dInternal(left, right, newPredictLength);
		}
		else
		{
			InputAdjust2dInternal(left, right, canAutoBrakeAndSprint, predictRightOffset, newPredictLength);
		}
	}

	private void InputAdjust2dInternal(float left, float right, bool canAutoBrakeAndSprint = false, float predictRightOffset = 0f, float newPredictLength = 0f)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		float num = ((newPredictLength > 0f) ? newPredictLength : CurrentSplineMoveParams.PredictDist);
		if (!IsPositiveMoving)
		{
			num *= -1f;
		}
		USplineComponent spline = CurrentSplineMoveParams.Spline;
		float distanceAlongSplineAtSplineInputKey = spline.GetDistanceAlongSplineAtSplineInputKey(SplineTimeKey);
		Vector tmpVector = TmpVector;
		FVectorDouble val = spline.D_GetLocationAtDistanceAlongSpline(distanceAlongSplineAtSplineInputKey + num, (ESplineCoordinateSpace)1);
		tmpVector.FromUeVector(ref val);
		if (predictRightOffset != 0f)
		{
			SplineQuat.GetRightVector(TmpVector1);
			TmpVector1.MultiplyEqual((double)(IsPositiveMoving ? predictRightOffset : (0f - predictRightOffset)));
			TmpVector.AdditionEqual(TmpVector1);
		}
		if (IsDebug)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("TimeKey", SplineTimeKey);
			buffer[1] = ("location", SplineLocation);
			buffer[2] = ("dist", distanceAlongSplineAtSplineInputKey);
			buffer[3] = ("WithOffset", TmpVector);
			instance.Warn((ELogModule)84, (ELogAuthor)6, "Motor auto pilot", (ReadOnlySpan<(string, object)>)buffer);
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)ActorComp.Owner, ActorComp.ActorLocation, TmpVector.ToUeVector(false), 5f, greenColor, 0f, 10f);
		}
		TmpVector.SubtractionEqual(ActorComp.ActorLocationProxy);
		TmpVector.Normalize(9.99999993922529E-09);
		float angleOffsetInGravityForActor = GravityUtils.Instance.GetAngleOffsetInGravityForActor(ActorComp, ActorComp.ActorForwardProxy, TmpVector);
		float num2 = angleOffsetInGravityForActor / CurrentSplineMoveParams.InputCorrectionBaseAngle;
		if ((double)(num2 + right) < VehicleActorComp.InputDirectProxy.Y)
		{
			num2 += right;
		}
		else
		{
			num2 = ((!((double)(num2 + left) > VehicleActorComp.InputDirectProxy.Y)) ? ((float)VehicleActorComp.InputDirectProxy.Y) : (num2 + left));
		}
		VehicleActorComponent? vehicleActorComp = VehicleActorComp;
		SplineMoveParams? currentSplineMoveParams = CurrentSplineMoveParams;
		vehicleActorComp.SetInputDirectByNumber((currentSplineMoveParams != null && currentSplineMoveParams.DisableAutoForward) ? ((float)VehicleActorComp.InputDirectProxy.X) : 1f, MathUtils.Instance.Clamp(num2, -1f, 1f), 0f, EInputDirectSpace.Relative);
		if (canAutoBrakeAndSprint)
		{
			if (Math.Abs(angleOffsetInGravityForActor) > (AutopilotBraking ? 30f : 90f))
			{
				AutopilotBraking = true;
			}
			else
			{
				AutopilotBraking = false;
			}
			AutopilotSprint = !AutopilotBraking && CurrentSplineMoveParams.AutoSprint && MathUtils.Instance.IsNearlyZero((double)predictRightOffset, (double?)null) && TagComp.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.无限氮气.路网"]);
		}
		else
		{
			AutopilotBraking = false;
			AutopilotSprint = false;
		}
	}

	private void InputAdjust3dInternal(float left, float right, float newPredictLength = 0f)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		ActorComp.ActorLocationProxy.Subtraction(SplineLocation, TmpVector1);
		SplineQuat.UnRotateVector(TmpVector1, TmpVector1);
		if (TmpVector1.Normalize(9.99999993922529E-09))
		{
			TmpVector1.MultiplyEqual((double)((0f - (left + right)) / 2f));
		}
		else
		{
			TmpVector1.Reset();
		}
		float num = (right - left) / 2f;
		float num2 = ((newPredictLength > 0f) ? newPredictLength : CurrentSplineMoveParams.PredictDist);
		if (!IsPositiveMoving)
		{
			num2 *= -1f;
		}
		USplineComponent spline = CurrentSplineMoveParams.Spline;
		float distanceAlongSplineAtSplineInputKey = spline.GetDistanceAlongSplineAtSplineInputKey(SplineTimeKey);
		Vector tmpVector = TmpVector;
		FVectorDouble val = spline.D_GetLocationAtDistanceAlongSpline(distanceAlongSplineAtSplineInputKey + num2, (ESplineCoordinateSpace)1);
		tmpVector.FromUeVector(ref val);
		if (IsDebug)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("TimeKey", SplineTimeKey);
			buffer[1] = ("location", SplineLocation);
			buffer[2] = ("dist", distanceAlongSplineAtSplineInputKey);
			buffer[3] = ("WithOffset", TmpVector);
			instance.Warn((ELogModule)84, (ELogAuthor)6, "Motor auto pilot", (ReadOnlySpan<(string, object)>)buffer);
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)ActorComp.Owner, ActorComp.ActorLocation, TmpVector.ToUeVector(false), 5f, greenColor, 0f, 10f);
			SplineDirection.Multiply((double)(IsPositiveMoving ? 500 : (-500)), TmpVector);
			TmpVector.AdditionEqual(SplineLocation);
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)ActorComp.Owner, SplineLocation.ToUeVector(false), TmpVector.ToUeVector(false), 5f, blueColor, 0f, 10f);
		}
		TmpVector.SubtractionEqual(ActorComp.ActorLocationProxy);
		TmpVector.Normalize(9.99999993922529E-09);
		SplineQuat.UnRotateVector(TmpVector, TmpVector);
		double num3 = (90.0 - Math.Acos(TmpVector.Z) * 57.295780181884766) / (double)CurrentSplineMoveParams.InputCorrectionBaseAngle;
		double num4 = ((!MathUtils.Instance.IsNearlyZero(TmpVector.X, (double?)null) || !MathUtils.Instance.IsNearlyZero(TmpVector.Y, (double?)null)) ? (Math.Atan2(TmpVector.Y, TmpVector.X) * 57.295780181884766 / (double)CurrentSplineMoveParams.InputCorrectionBaseAngle) : 0.0);
		_ = IsDebug;
		num3 += TmpVector1.Z;
		double num5 = num4 + TmpVector1.Y;
		SplineQuat.UnRotateVector(ActorComp.ActorForwardProxy, TmpVector);
		double num6 = (90.0 - Math.Acos(TmpVector.Z) * 57.295780181884766) / (double)CurrentSplineMoveParams.InputCorrectionBaseAngle;
		double num7 = ((!MathUtils.Instance.IsNearlyZero(TmpVector.X, (double?)null) || !MathUtils.Instance.IsNearlyZero(TmpVector.Y, (double?)null)) ? (Math.Atan2(TmpVector.Y, TmpVector.X) * 57.295780181884766 / (double)CurrentSplineMoveParams.InputCorrectionBaseAngle) : 0.0);
		MotorcycleActorComponent motorcycleActorComponent = ActorComp as MotorcycleActorComponent;
		double num8 = num6 + motorcycleActorComponent.AirRotateInputProxy.X;
		double num9 = num7 + motorcycleActorComponent.AirRotateInputProxy.Y;
		_ = IsDebug;
		double num10 = num3 - num8;
		double num11 = num5 - num9;
		double num12 = Math.Sqrt(num10 * num10 + num11 * num11);
		if (num12 < (double)num)
		{
			return;
		}
		double num13 = (num12 - (double)num) / num12;
		num10 *= num13;
		num11 *= num13;
		TmpVector.Set(num10 + motorcycleActorComponent.AirRotateInputProxy.X, num11 + motorcycleActorComponent.AirRotateInputProxy.Y, 0.0);
		_ = IsDebug;
		if (false)
		{
			double num14 = TmpVector.SizeSquared();
			if (num14 > 1.0)
			{
				TmpVector.DivisionEqual(Math.Sqrt(num14));
			}
		}
		else
		{
			TmpVector.X = MathUtils.Instance.Clamp(TmpVector.X, -1.0, 1.0);
			TmpVector.Y = MathUtils.Instance.Clamp(TmpVector.Y, -1.0, 1.0);
		}
		motorcycleActorComponent.SetAirRotateInput((IVector)(object)TmpVector);
	}

	protected override void UpdateSplineLocationAndDirection()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		Using3d = (int)ActorComp.VehicleMoveComp.GetMotorSubState() == 5;
		USplineComponent spline = CurrentSplineMoveParams.Spline;
		float maxOffsetDist = CurrentSplineMoveParams.MaxOffsetDist;
		float searchRadius = MathUtils.Instance.Clamp(maxOffsetDist * 2f, 200f, 50000f);
		int num = spline.GetNumberOfSplinePoints() - 1;
		bool flag = CurrentSplineMoveParams.AutopilotRoute != null && LastTimeKey != -1f && num >= 5;
		float num2 = (flag ? FindInputKeyInCurrentRouteRange(spline, num) : FindInputKeyByPartition(spline, searchRadius));
		if (num2 < 0f)
		{
			num2 = FindInputKeyByPartition(spline, 50000f);
		}
		if (IsDebug)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("timeKey", num2);
			buffer[1] = ("UseRangeSearch", flag);
			instance.Warn((ELogModule)84, (ELogAuthor)104, "MotorSplineMove Update (Partition)", (ReadOnlySpan<(string, object)>)buffer);
		}
		SplineTimeKey = num2;
		Vector splineLocation = SplineLocation;
		FVectorDouble val = spline.D_GetLocationAtSplineInputKey(num2, (ESplineCoordinateSpace)1);
		splineLocation.FromUeVector(ref val);
		Vector splineDirection = SplineDirection;
		FVector directionAtSplineInputKey = spline.GetDirectionAtSplineInputKey(num2, (ESplineCoordinateSpace)1);
		val = FVectorDouble.op_Implicit(ref directionAtSplineInputKey);
		splineDirection.DeepCopy(ref val);
		if (CurrentSplineMoveParams.OnlyForward || CurrentSplineMoveParams.OnlyPositiveMove)
		{
			IsPositiveMoving = true;
		}
		else
		{
			Vector actorForwardProxy = ActorComp.ActorForwardProxy;
			double num3 = SplineDirection.DotProduct(actorForwardProxy);
			IsPositiveMoving = num3 >= 0.0;
		}
		if (IsPlannerMove())
		{
			GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, SplineDirection);
		}
		SplineDirection.Normalize(9.99999993922529E-09);
		ActorComp.ActorGravityDirectProxy.UnaryNegation(TmpVector);
		if (IsPositiveMoving)
		{
			TmpVector1.DeepCopy(SplineDirection);
		}
		else
		{
			SplineDirection.UnaryNegation(TmpVector1);
		}
		if (Using3d)
		{
			MathUtils.Instance.LookRotationForwardFirst(TmpVector1, TmpVector, (object)SplineQuat);
		}
		else
		{
			MathUtils.Instance.LookRotationUpFirst(TmpVector1, TmpVector, (object)SplineQuat);
		}
		CurrentSplineMoveParams.UpdateParamsByTimeKey(SplineTimeKey);
	}

	private float FindInputKeyInCurrentRouteRange(USplineComponent splineComp, int maxTimeKey)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		float lastTimeKey = LastTimeKey;
		float lastTimeKey2 = LastTimeKey;
		if (IsPositiveMoving)
		{
			lastTimeKey = LastTimeKey - 1f;
			lastTimeKey2 = LastTimeKey + 3f;
		}
		else
		{
			lastTimeKey = LastTimeKey - 3f;
			lastTimeKey2 = LastTimeKey + 1f;
		}
		FVectorDouble actorLocation;
		if (!splineComp.IsClosedLoop())
		{
			actorLocation = ActorComp.ActorLocation;
			return splineComp.D_FindInputKeyClosestToWorldLocationInRange(ref actorLocation, (int)lastTimeKey, (int)lastTimeKey2);
		}
		if (lastTimeKey < 0f)
		{
			actorLocation = ActorComp.ActorLocation;
			float num2 = splineComp.D_FindInputKeyClosestToWorldLocationInRange(ref actorLocation, (int)(lastTimeKey + (float)maxTimeKey), maxTimeKey);
			actorLocation = ActorComp.ActorLocation;
			float num3 = splineComp.D_FindInputKeyClosestToWorldLocationInRange(ref actorLocation, 0, (int)lastTimeKey2);
			Vector tmpVector = TmpVector;
			actorLocation = splineComp.D_GetLocationAtSplineInputKey(num2, (ESplineCoordinateSpace)1);
			tmpVector.FromUeVector(ref actorLocation);
			Vector tmpVector2 = TmpVector1;
			actorLocation = splineComp.D_GetLocationAtSplineInputKey(num3, (ESplineCoordinateSpace)1);
			tmpVector2.FromUeVector(ref actorLocation);
			if (Vector.DistSquared(ActorComp.ActorLocationProxy, TmpVector) < Vector.DistSquared(ActorComp.ActorLocationProxy, TmpVector1))
			{
				return num2;
			}
			return num3;
		}
		if (lastTimeKey2 > (float)maxTimeKey)
		{
			actorLocation = ActorComp.ActorLocation;
			float num4 = splineComp.D_FindInputKeyClosestToWorldLocationInRange(ref actorLocation, 0, (int)(lastTimeKey2 - (float)maxTimeKey));
			actorLocation = ActorComp.ActorLocation;
			float num5 = splineComp.D_FindInputKeyClosestToWorldLocationInRange(ref actorLocation, (int)lastTimeKey, maxTimeKey);
			Vector tmpVector3 = TmpVector;
			actorLocation = splineComp.D_GetLocationAtSplineInputKey(num4, (ESplineCoordinateSpace)1);
			tmpVector3.FromUeVector(ref actorLocation);
			Vector tmpVector4 = TmpVector1;
			actorLocation = splineComp.D_GetLocationAtSplineInputKey(num5, (ESplineCoordinateSpace)1);
			tmpVector4.FromUeVector(ref actorLocation);
			if (Vector.DistSquared(ActorComp.ActorLocationProxy, TmpVector) < Vector.DistSquared(ActorComp.ActorLocationProxy, TmpVector1))
			{
				return num4;
			}
			return num5;
		}
		actorLocation = ActorComp.ActorLocation;
		return splineComp.D_FindInputKeyClosestToWorldLocationInRange(ref actorLocation, (int)lastTimeKey, (int)lastTimeKey2);
	}

	private float FindInputKeyByPartition(USplineComponent splineComp, float searchRadius)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val;
		if (CurrentSplineMoveParams.UseSplineGravity || Using3d)
		{
			val = ActorComp.ActorLocationProxy.ToUeVector(false);
			return splineComp.D_FindInputKeyClosestToWorldLocationByPartition(ref val, searchRadius);
		}
		val = ActorComp.ActorLocationProxy.ToUeVector(false);
		return splineComp.D_FindInputKeyClosestToWorldLocationByPartitionInGravity(ref val, ActorComp.ActorGravityDirectProxy.ToUeVectorOld(), searchRadius, CurrentSplineMoveParams.LayerVerticalLimit);
	}

	private bool DetectRoadBlock(float detectDistance = 4000f)
	{
		float num = detectDistance;
		if (!IsPositiveMoving)
		{
			num *= -1f;
		}
		float distanceAlongSplineAtSplineInputKey = CurrentSplineMoveParams.Spline.GetDistanceAlongSplineAtSplineInputKey(SplineTimeKey);
		float num2 = distanceAlongSplineAtSplineInputKey + num;
		DoublyLinkedNode<RoadBlockDetectRecord> val = DetectedRecordList.GetHeadNode().Next;
		while (val?.Element != null && val != DetectedRecordList.GetHeadNode())
		{
			DoublyLinkedNode<RoadBlockDetectRecord> next = val.Next;
			if (val.Element.DetectFrame < Time.Instance.Frame - 15)
			{
				DetectedRecordList.RemoveThis(val);
			}
			val = next;
		}
		TryRoadBlockDetect(distanceAlongSplineAtSplineInputKey, num2);
		if (IsDebug)
		{
			DrawBlockDetectRecord();
		}
		val = DetectedRecordList.GetHeadNode().Next;
		while (val?.Element != null && val != DetectedRecordList.GetHeadNode())
		{
			RoadBlockDetectRecord element = val.Element;
			if (element.BlockDist >= 0f && element.StartDist < num2 && element.EndDist > distanceAlongSplineAtSplineInputKey)
			{
				return true;
			}
			val = val.Next;
		}
		return false;
	}

	private void TryRoadBlockDetect(float startDist, float endDist)
	{
		for (int i = 0; i < 1; i++)
		{
			float num = (IsPositiveMoving ? startDist : (0f - startDist));
			float num2 = (IsPositiveMoving ? (endDist + 100f) : (0f - endDist - 100f));
			DoublyLinkedNode<RoadBlockDetectRecord> next = DetectedRecordList.GetHeadNode().Next;
			while (next?.Element != null && next != DetectedRecordList.GetHeadNode())
			{
				RoadBlockDetectRecord element = next.Element;
				if (element.StartDist >= num2)
				{
					break;
				}
				if (element.StartDist > num)
				{
					num2 = element.StartDist;
					break;
				}
				if (element.EndDist >= num2)
				{
					num = 0f;
					num2 = 0f;
					break;
				}
				num = element.EndDist;
				next = next.Next;
			}
			if (!(num >= num2) && !(num >= endDist))
			{
				TryRoadBlockDetectOnePiece(num, num2, next?.Pre);
				continue;
			}
			break;
		}
	}

	private bool TryRoadBlockDetectOnePiece(float inStartDist, float inEndDist, DoublyLinkedNode<RoadBlockDetectRecord>? currentNode)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		float num = Math.Abs(inStartDist);
		float num2 = Math.Abs(inEndDist);
		USplineComponent spline = CurrentSplineMoveParams.Spline;
		Vector tmpVector = TmpVector;
		FVectorDouble val = spline.D_GetLocationAtDistanceAlongSpline(num, (ESplineCoordinateSpace)1);
		tmpVector.FromUeVector(ref val);
		Vector tmpVector2 = TmpVector2;
		FVector directionAtDistanceAlongSpline = spline.GetDirectionAtDistanceAlongSpline(num, (ESplineCoordinateSpace)1);
		tmpVector2.FromUeVector(ref directionAtDistanceAlongSpline);
		float num3 = num2;
		while (Math.Abs(num3 - num) > MIN_DETECT_DIST * 2f)
		{
			Vector tmpVector3 = TmpVector1;
			val = spline.D_GetLocationAtDistanceAlongSpline(num3, (ESplineCoordinateSpace)1);
			tmpVector3.FromUeVector(ref val);
			TmpVector1.SubtractionEqual(TmpVector);
			if (!TmpVector1.Normalize(9.99999993922529E-09) || Vector.DotProduct(TmpVector1, TmpVector2) > ROAD_BLOCK_DETECT_MAX_ANGLE_COS)
			{
				break;
			}
			num3 = (num3 + num) * 0.5f;
		}
		UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
		((UTraceBaseElement)actorTrace).WorldContextObject = (UObject)(object)ActorComp.Owner;
		actorTrace.Radius = 15f;
		((UTraceBaseElement)actorTrace).ActorsToIgnore.Empty(true);
		VehiclePerformComponent? performComp = PerformComp;
		object obj;
		if (performComp == null)
		{
			obj = null;
		}
		else
		{
			Entity? driver = performComp.Driver;
			obj = ((driver == null) ? null : driver.GetComponent<BaseActorComponent>()?.Owner);
		}
		AActor val2 = (AActor)obj;
		if (val2 != null)
		{
			((UTraceBaseElement)actorTrace).ActorsToIgnore.Add(val2);
		}
		Vector gravityDirect = ActorComp?.MoveComp?.GravityDirect ?? Vector.DownVectorProxy;
		GravityUtils.Instance.AddZnInGravity(gravityDirect, TmpVector, 100.0);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)TmpVector);
		Vector tmpVector4 = TmpVector1;
		val = spline.D_GetLocationAtDistanceAlongSpline(num3, (ESplineCoordinateSpace)1);
		tmpVector4.FromUeVector(ref val);
		GravityUtils.Instance.AddZnInGravity(gravityDirect, TmpVector1, 100.0);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)TmpVector1);
		UCapsuleComponent capsuleComponent = ((ACharacter)VehicleActorComp.VehicleOwner).CapsuleComponent;
		bool flag = TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)capsuleComponent, (UTraceBaseElement)(object)actorTrace, "Motor SplineMove RoadBlock", "Motor SplineMove RoadBlock");
		RoadBlockDetectRecord roadBlockDetectRecord = new RoadBlockDetectRecord
		{
			StartDist = inStartDist,
			EndDist = (float)Math.Sign(num2) * num3,
			DetectFrame = Time.Instance.Frame
		};
		if (flag)
		{
			roadBlockDetectRecord.BlockDist = ((UTraceBaseElement)actorTrace).HitResult.TimeArray.Get(0) * (roadBlockDetectRecord.EndDist - roadBlockDetectRecord.StartDist);
		}
		else
		{
			roadBlockDetectRecord.BlockDist = -1f;
		}
		if (currentNode != null)
		{
			DetectedRecordList.Insert(roadBlockDetectRecord, currentNode);
			return flag;
		}
		DetectedRecordList.AddTail(roadBlockDetectRecord);
		return flag;
	}

	private void DrawBlockDetectRecord()
	{
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		USplineComponent spline = CurrentSplineMoveParams.Spline;
		DoublyLinkedNode<RoadBlockDetectRecord> next = DetectedRecordList.GetHeadNode().Next;
		Vector gravityDirect = ActorComp?.MoveComp?.GravityDirect ?? Vector.DownVectorProxy;
		while (next?.Element != null && next != DetectedRecordList.GetHeadNode())
		{
			RoadBlockDetectRecord element = next.Element;
			float num = element.StartDist;
			FVectorDouble val;
			if (element.BlockDist >= 0f)
			{
				num += element.BlockDist;
				Vector tmpVector = TmpVector;
				val = spline.D_GetLocationAtDistanceAlongSpline(Math.Abs(element.StartDist), (ESplineCoordinateSpace)1);
				tmpVector.FromUeVector(ref val);
				GravityUtils.Instance.AddZnInGravity(gravityDirect, TmpVector, 100.0);
				Vector tmpVector2 = TmpVector1;
				val = spline.D_GetLocationAtDistanceAlongSpline(Math.Abs(num), (ESplineCoordinateSpace)1);
				tmpVector2.FromUeVector(ref val);
				GravityUtils.Instance.AddZnInGravity(gravityDirect, TmpVector1, 100.0);
				UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)ActorComp.Owner, TmpVector.ToUeVector(false), TmpVector1.ToUeVector(false), redColor, 0.05f, 25f);
			}
			Vector tmpVector3 = TmpVector;
			val = spline.D_GetLocationAtDistanceAlongSpline(Math.Abs(num), (ESplineCoordinateSpace)1);
			tmpVector3.FromUeVector(ref val);
			GravityUtils.Instance.AddZnInGravity(gravityDirect, TmpVector, 100.0);
			Vector tmpVector4 = TmpVector1;
			val = spline.D_GetLocationAtDistanceAlongSpline(Math.Abs(element.EndDist), (ESplineCoordinateSpace)1);
			tmpVector4.FromUeVector(ref val);
			GravityUtils.Instance.AddZnInGravity(gravityDirect, TmpVector1, 100.0);
			UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)ActorComp.Owner, TmpVector.ToUeVector(false), TmpVector1.ToUeVector(false), greenColor, 0.05f, 25f);
			next = next.Next;
		}
	}

	protected override void OnSelectNextSplineMoveBegin()
	{
		AutopilotBraking = false;
		AutopilotSprint = false;
		base.OnSelectNextSplineMoveBegin();
	}

	protected override void OnSelectNextSplineMoveEnd()
	{
		base.OnSelectNextSplineMoveEnd();
		((EntityComponent)this).Entity.GetComponent<MotorcycleInputComponent>()?.ForceRefreshBraking();
		DetectedRecordList.RemoveAllNodeWithoutHead();
	}

	public void ForceClearUpdate()
	{
		LastTimeKey = -1f;
	}

	protected override void UpdateSplineGravity(ESplineGravityUpdateType type)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		base.UpdateSplineGravity(type);
		if (IsDebug)
		{
			SplineMoveParams? currentSplineMoveParams = CurrentSplineMoveParams;
			if (currentSplineMoveParams != null && currentSplineMoveParams.UseSplineGravity)
			{
				TmpVector.DeepCopy(VehicleActorComp.VehicleMoveComp.GravityUp);
				TmpVector.MultiplyEqual(300.0);
				TmpVector.AdditionEqual(ActorComp.ActorLocationProxy);
				UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)ActorComp.Owner, ActorComp.ActorLocation, TmpVector.ToUeVector(false), 5f, yellowColor, 0f, 10f);
				Vector tmpVector = TmpVector;
				FVector motorNormal = ActorComp.VehicleMoveComp.VehicleMovement.GetMotorNormal();
				tmpVector.FromUeVector(ref motorNormal);
				TmpVector.MultiplyEqual(300.0);
				TmpVector.AdditionEqual(ActorComp.ActorLocationProxy);
				UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)ActorComp.Owner, ActorComp.ActorLocation, TmpVector.ToUeVector(false), 5f, blueColor, 0f, 10f);
			}
		}
	}

	protected override void OnPositiveMovingChanged()
	{
		DetectedRecordList.RemoveAllNodeWithoutHead();
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		MotorcycleSplineMoveComponent motorcycleSplineMoveComponent = (MotorcycleSplineMoveComponent)(object)componentTemplate;
		if (motorcycleSplineMoveComponent.OnTick1 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnTick1), "OnTick1"))
		{
			return false;
		}
		if (motorcycleSplineMoveComponent.QuatDelta == null)
		{
			QuatDelta = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)QuatDelta), "QuatDelta"))
		{
			return false;
		}
		if (motorcycleSplineMoveComponent.MoveDelta == null)
		{
			MoveDelta = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveDelta), "MoveDelta"))
		{
			return false;
		}
		AutopilotBrakingInternal = motorcycleSplineMoveComponent.AutopilotBrakingInternal;
		AutopilotSprintInternal = motorcycleSplineMoveComponent.AutopilotSprintInternal;
		if (motorcycleSplineMoveComponent.DetectedRecordList == null)
		{
			DetectedRecordList = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DetectedRecordList), "DetectedRecordList"))
		{
			return false;
		}
		IsDebug = motorcycleSplineMoveComponent.IsDebug;
		return true;
	}

	static MotorcycleSplineMoveComponent()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
	}
}
