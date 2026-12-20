using System;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

internal sealed class CameraWaterSurfaceCollisionResolver
{
	private const float WaterFollowSpeed = 8f;

	private const float WaterPositionTolerance = 0.5f;

	private const float WaterSurfaceMargin = 5f;

	private const float WaterAboveSurfaceDistance = 5f;

	private const float WaterBelowSurfaceDistance = 30f;

	private const double GeometryTolerance = 0.001;

	private const double WaterHitPositionTolerance = 0.1;

	private FightCameraLogicComponent? Camera;

	private TsBaseCharacter? Character;

	private CharacterSwimComponent? CharSwimComp;

	private UTraceSphereElement? WaterSphereTrace;

	private bool DrawDebugEnabled;

	private float CollisionRadius;

	private double WaterCollisionDistance;

	private bool HasSurfaceContext;

	private bool InAir;

	private bool IsSwimming;

	private int TargetSide = 1;

	private bool HasWaterState;

	private bool WasDiving;

	private bool IsEnteringWater;

	private float WaterEntryElapsedTime;

	private bool IsSurfaceTransitioning;

	private bool IsStartingTransition;

	private int EntryBandTargetSide;

	private bool IsExitingWater;

	private float WaterExitElapsedTime;

	private float ActiveWaterExitDuration;

	private double WaterExitBeginPitchInGravity;

	private double WaterExitGoalPitchInGravity;

	private double WaterExitPositionAlpha;

	private double WaterArmLengthOffset;

	private readonly Vector ActualLocation = Vector.Create();

	private readonly Vector ArmOrigin = Vector.Create();

	private readonly Vector SurfaceTarget = Vector.Create();

	private readonly Vector TargetInput = Vector.Create();

	private readonly Vector TmpVector = Vector.Create();

	private readonly Vector GravityDirect = Vector.Create();

	private readonly Vector SurfacePoint = Vector.Create();

	private readonly Vector SurfaceNormal = Vector.Create();

	private readonly Vector HitSurfacePoint = Vector.Create();

	private readonly Vector HitSurfaceNormal = Vector.Create();

	private readonly Rotator WaterExitRotation = Rotator.Create();

	private bool IsSurfaceHeightEnabled
	{
		get
		{
			if (!IsSwimming && TargetSide >= 0)
			{
				return InAir;
			}
			return true;
		}
	}

	public bool IsActive
	{
		get
		{
			if (TargetSide >= 0 && !IsEnteringWater && !IsExitingWater && !IsSurfaceTransitioning && !(WaterExitPositionAlpha > 0.0))
			{
				return InAir;
			}
			return true;
		}
	}

	public bool HandlesWaterCollision
	{
		get
		{
			if (HasSurfaceContext || InAir)
			{
				return IsActive;
			}
			return false;
		}
	}

	public void Init(FightCameraLogicComponent camera)
	{
		Reset();
		Camera = camera;
	}

	public void SetCharacter(TsBaseCharacter character)
	{
		Reset();
		Character = character;
		CharacterActorComponent? characterActorComponent = character.CharacterActorComponent;
		CharSwimComp = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity.GetComponent<CharacterSwimComponent>() : null);
		if (WaterSphereTrace != null)
		{
			((TArrayBase)((UTraceBaseElement)WaterSphereTrace).ActorsToIgnore).Clear();
			((UTraceBaseElement)WaterSphereTrace).ActorsToIgnore.Add((AActor)(object)character);
		}
	}

	public void Clear()
	{
		UTraceSphereElement? waterSphereTrace = WaterSphereTrace;
		if (waterSphereTrace != null)
		{
			((UTraceBaseElement)waterSphereTrace).Dispose();
		}
		WaterSphereTrace = null;
		Character = null;
		CharSwimComp = null;
		Reset();
		Camera = null;
	}

	public void Reset()
	{
		StopWaterExit();
		HasWaterState = false;
		WasDiving = false;
		IsEnteringWater = false;
		WaterEntryElapsedTime = 0f;
		IsSurfaceTransitioning = false;
		IsStartingTransition = false;
		EntryBandTargetSide = 0;
		WaterArmLengthOffset = 0.0;
		HasSurfaceContext = false;
		InAir = false;
		IsSwimming = false;
		TargetSide = 1;
		SurfacePoint.Set(0.0, 0.0, 0.0);
		SurfaceNormal.Set(0.0, 0.0, 0.0);
	}

	public void UpdateState(float deltaTime)
	{
		WaterExitPositionAlpha = 0.0;
		if (!IsActive)
		{
			WaterArmLengthOffset = 0.0;
		}
		if (Camera == null || Character?.CharacterActorComponent == null)
		{
			Reset();
			return;
		}
		bool hasSurfaceContext = HasSurfaceContext;
		RefreshSurfaceContext();
		if (hasSurfaceContext && !HasSurfaceContext && WaterArmLengthOffset != 0.0)
		{
			IsSurfaceTransitioning = true;
		}
		bool flag = TargetSide < 0;
		if (!HasWaterState)
		{
			HasWaterState = true;
			WasDiving = flag;
			return;
		}
		if (WasDiving != flag)
		{
			WasDiving = flag;
			StopWaterExit();
			EntryBandTargetSide = 0;
			WaterEntryElapsedTime = 0f;
			IsEnteringWater = flag && Camera.WaterEntryDuration > 0f;
			IsSurfaceTransitioning = true;
			IsStartingTransition = true;
			if (!flag && IsSwimming && HasSurfaceContext)
			{
				BeginWaterExit();
			}
		}
		if (IsEnteringWater)
		{
			WaterEntryElapsedTime += Math.Max(0f, deltaTime);
			if (WaterEntryElapsedTime >= Camera.WaterEntryDuration)
			{
				IsEnteringWater = false;
				EntryBandTargetSide = 0;
				IsSurfaceTransitioning = true;
			}
		}
		if (!IsSwimming || InAir)
		{
			StopWaterExit();
		}
	}

	private void RefreshSurfaceContext()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		FightCameraLogicComponent camera = Camera;
		CharacterActorComponent characterActorComponent = Character.CharacterActorComponent;
		UCharacterMovementComponent characterMovement = ((ACharacter)characterActorComponent.Actor).CharacterMovement;
		GravityDirect.DeepCopy(camera.GravityDirect);
		TargetSide = ((!camera.IsInDivingState()) ? 1 : (-1));
		IsSwimming = characterMovement != null && characterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6) && characterMovement.CustomMovementMode == 1;
		ActualLocation.DeepCopy(camera.CameraLocation);
		ACameraActor cameraActor = camera.CameraActor;
		if (cameraActor != null && ((UnrealObject)cameraActor).IsValid())
		{
			Vector actualLocation = ActualLocation;
			FVectorDouble val = ((AActor)camera.CameraActor).D_K2_GetActorLocation();
			actualLocation.DeepCopy(ref val);
		}
		HasSurfaceContext = false;
		bool flag = WaterUtils.TryGetWaterSurfaceAndBottomDeltaZ(characterActorComponent.ActorLocation, out var surfaceDeltaZ, out var bottomDeltaZ, out var inAirVolume);
		bool flag2 = WaterUtils.TryGetWaterSurfaceAndBottomDeltaZ(ActualLocation.ToUeVector(false), out var surfaceDeltaZ2, out bottomDeltaZ, out var inAirVolume2);
		InAir = inAirVolume | inAirVolume2;
		SurfacePoint.Set(0.0, 0.0, 0.0);
		GravityDirect.Multiply(-1.0, SurfaceNormal);
		if (!IsSurfaceHeightEnabled || InAir)
		{
			return;
		}
		HasSurfaceContext = flag | flag2;
		if (!HasSurfaceContext)
		{
			return;
		}
		double num = characterActorComponent.ActorLocation.Z + surfaceDeltaZ;
		double num2 = ActualLocation.Z + surfaceDeltaZ2;
		SurfacePoint.Set(flag ? characterActorComponent.ActorLocation.X : ActualLocation.X, flag ? characterActorComponent.ActorLocation.Y : ActualLocation.Y, flag ? num : num2);
		if (flag & flag2)
		{
			TmpVector.Set(characterActorComponent.ActorLocation.X - ActualLocation.X, characterActorComponent.ActorLocation.Y - ActualLocation.Y, num - num2);
			double num3 = 0.0 - TmpVector.DotProduct(GravityDirect);
			TmpVector.Set(TmpVector.X + GravityDirect.X * num3, TmpVector.Y + GravityDirect.Y * num3, TmpVector.Z + GravityDirect.Z * num3);
			double num4 = TmpVector.SizeSquared();
			if (num4 > 1E-06)
			{
				TmpVector.MultiplyEqual(num3 / num4);
				SurfaceNormal.SubtractionEqual(TmpVector);
				SurfaceNormal.Normalize(9.99999993922529E-09);
			}
		}
	}

	public void PrepareFrame(Vector desired)
	{
		FightCameraLogicComponent camera = Camera;
		camera.CameraForward.Multiply((double)camera.TempArmLength, ArmOrigin);
		ArmOrigin.AdditionEqual(desired);
		CollisionRadius = camera.CurrentCollisionSize;
		WaterCollisionDistance = CollisionRadius + 5f;
	}

	private bool HasLegacyWaterSurface()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (CharSwimComp == null)
		{
			return false;
		}
		FVectorDouble waterLocation = CharSwimComp.GetWaterLocation();
		Vector gravityDirect = Camera.GravityDirect;
		double num = 0.0 - (waterLocation.X * gravityDirect.X + waterLocation.Y * gravityDirect.Y + waterLocation.Z * gravityDirect.Z);
		if (double.IsFinite(num))
		{
			return num > -8.988465674311579E+307;
		}
		return false;
	}

	public void InitTraceElements()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		UTraceSphereElement? waterSphereTrace = WaterSphereTrace;
		if (waterSphereTrace != null)
		{
			((UTraceBaseElement)waterSphereTrace).Dispose();
		}
		WaterSphereTrace = new UTraceSphereElement();
		((UTraceBaseElement)WaterSphereTrace).bIsSingle = false;
		((UTraceBaseElement)WaterSphereTrace).bTraceComplex = false;
		((UTraceBaseElement)WaterSphereTrace).bIgnoreSelf = true;
		((UTraceBaseElement)WaterSphereTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Water);
		if (Character != null)
		{
			((UTraceBaseElement)WaterSphereTrace).ActorsToIgnore.Add((AActor)(object)Character);
		}
		SetDrawDebugEnable(DrawDebugEnabled);
	}

	public void SetDrawDebugEnable(bool isEnable)
	{
		DrawDebugEnabled = isEnable;
		if (WaterSphereTrace != null)
		{
			((UTraceBaseElement)WaterSphereTrace).SetDrawDebugTrace((EDrawDebugTrace)(isEnable ? 1 : 0));
			((UTraceBaseElement)WaterSphereTrace).DrawTime = (isEnable ? 5 : 0);
		}
	}

	public void AdjustCollisionStart(double minimumStartZn, Vector result)
	{
		if (!IsEnteringWater && HasSurfaceContext && TryGetSurfaceHeightInGravity(result, out var height))
		{
			FightCameraLogicComponent camera = Camera;
			GravityUtils instance = GravityUtils.Instance;
			double znInGravityForDirect = instance.GetZnInGravityForDirect(GravityDirect, result);
			if (TargetSide < 0)
			{
				double num = 0.0 - SurfaceNormal.DotProduct(GravityDirect);
				double val = Math.Min(znInGravityForDirect, znInGravityForDirect - height - WaterCollisionDistance / num);
				val = Math.Min(znInGravityForDirect, Math.Max(minimumStartZn, val));
				instance.AddZnInGravityForDirect(GravityDirect, result, (float)(val - znInGravityForDirect));
			}
			else if (IsSwimming)
			{
				double val2 = znInGravityForDirect - height + (double)camera.CollisionAdditionalHeightInWater;
				double num2 = Math.Max(minimumStartZn, val2);
				instance.AddZnInGravityForDirect(GravityDirect, result, (float)Math.Max(0.0, num2 - znInGravityForDirect));
			}
		}
	}

	public bool ShouldIgnoreHit(UKuroHitResult hits, int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		TWeakObjectPtr<UPrimitiveComponent> val = hits.Components.Get(index);
		int num = ((index < hits.ItemArray.Num()) ? hits.ItemArray.Get(index) : 0);
		if (val.IsValid(false, false))
		{
			return UKuroCollisionLibrary.GetCollisionResponseToChannel(TWeakObjectPtr<UPrimitiveComponent>.op_Implicit(val), KuroCollisionChannel.Water, num) == TEnumAsByte<ECollisionResponse>.op_Implicit((ECollisionResponse)2);
		}
		return false;
	}

	private void ResolveSurfaceTarget(Vector desired, Vector result)
	{
		TargetInput.DeepCopy(desired);
		result.DeepCopy(TargetInput);
		if (!IsEnteringWater && !InAir && HasSurfaceContext && !TryApplyPhysicalWaterTarget(ArmOrigin, TargetInput, (float)WaterCollisionDistance, result))
		{
			ConstrainToSurface(ArmOrigin, TargetInput, WaterCollisionDistance, result);
		}
	}

	public void ApplyNewWaterFallback(Vector origin, Vector desired, Vector result)
	{
		if (IsSwimming && HasSurfaceContext && !InAir && !HasLegacyWaterSurface())
		{
			if (!TryApplyPhysicalWaterTarget(origin, desired, CollisionRadius, result))
			{
				ConstrainToSurface(origin, desired, CollisionRadius, result);
			}
			ApplySurfaceCrossing(TargetSide, result);
		}
	}

	private void ConstrainToSurface(Vector origin, Vector desired, double distance, Vector result)
	{
		result.DeepCopy(desired);
		double surfaceDistance = GetSurfaceDistance(desired);
		if (!((double)TargetSide * surfaceDistance >= distance))
		{
			double surfaceDistance2 = GetSurfaceDistance(origin);
			double num = surfaceDistance - surfaceDistance2;
			if (!(Math.Abs(num) <= 0.001))
			{
				double num2 = Math.Clamp(((double)TargetSide * distance - surfaceDistance2) / num, 0.0, 1.0);
				result.Set(origin.X + (desired.X - origin.X) * num2, origin.Y + (desired.Y - origin.Y) * num2, origin.Z + (desired.Z - origin.Z) * num2);
			}
		}
	}

	private double GetSurfaceDistance(Vector location)
	{
		return (location.X - SurfacePoint.X) * SurfaceNormal.X + (location.Y - SurfacePoint.Y) * SurfaceNormal.Y + (location.Z - SurfacePoint.Z) * SurfaceNormal.Z;
	}

	private bool TryGetSurfaceHeightInGravity(Vector location, out double height)
	{
		double num = 0.0 - SurfaceNormal.DotProduct(GravityDirect);
		height = 0.0;
		if (num <= 0.001)
		{
			return false;
		}
		height = GetSurfaceDistance(location) / num;
		return true;
	}

	private bool TryApplyPhysicalWaterTarget(Vector origin, Vector desired, float radius, Vector result)
	{
		bool flag = false;
		if (!TryTraceWaterSurface(origin, desired, radius, reversed: false, out var nearestIndex))
		{
			flag = true;
			if (!TryTraceWaterSurface(origin, desired, radius, reversed: true, out nearestIndex))
			{
				return false;
			}
		}
		UKuroHitResult hitResult = ((UTraceBaseElement)WaterSphereTrace).HitResult;
		if ((double)TargetSide * GetSurfaceDistance(desired) >= (double)radius)
		{
			return true;
		}
		if (!flag && hitResult.TimeArray.Get(nearestIndex) > 0f)
		{
			TraceElementCommon.Instance.GetHitLocation(hitResult, nearestIndex, (IVector)(object)TmpVector);
			if ((double)TargetSide * GetSurfaceDistance(TmpVector) >= (double)radius - 0.1)
			{
				result.DeepCopy(TmpVector);
				return true;
			}
		}
		ConstrainToSurface(origin, desired, radius, result);
		return true;
	}

	private bool TryTraceWaterSurface(Vector origin, Vector desired, float radius, bool reversed, out int nearestIndex)
	{
		nearestIndex = -1;
		if (WaterSphereTrace == null)
		{
			return false;
		}
		Vector val = (reversed ? desired : origin);
		Vector val2 = (reversed ? origin : desired);
		((UTraceBaseElement)WaterSphereTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		WaterSphereTrace.Radius = radius;
		UKuroHitResult hitResult = ((UTraceBaseElement)WaterSphereTrace).HitResult;
		if (hitResult != null)
		{
			hitResult.Clear();
		}
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)WaterSphereTrace, (IVector)(object)val);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)WaterSphereTrace, (IVector)(object)val2);
		if (!TraceElementCommon.Instance.SphereTrace(WaterSphereTrace, "FightCameraLogicComponent_CheckCollision_Camera"))
		{
			return false;
		}
		UKuroHitResult hitResult2 = ((UTraceBaseElement)WaterSphereTrace).HitResult;
		float num = float.MaxValue;
		for (int i = 0; i < hitResult2.GetHitCount(); i++)
		{
			if (TryGetWaterHitPlane(hitResult2, i, val, radius))
			{
				float num2 = hitResult2.TimeArray.Get(i);
				float num3 = (reversed ? (1f - num2) : num2);
				if (num3 < num)
				{
					nearestIndex = i;
					SurfacePoint.DeepCopy(HitSurfacePoint);
					SurfaceNormal.DeepCopy(HitSurfaceNormal);
					num = num3;
				}
			}
		}
		return nearestIndex >= 0;
	}

	private bool TryGetWaterHitPlane(UKuroHitResult hits, int index, Vector start, float radius)
	{
		if (!ShouldIgnoreHit(hits, index))
		{
			return false;
		}
		float num = hits.TimeArray.Get(index);
		if (!float.IsFinite(num) || num < 0f || num > 1f)
		{
			return false;
		}
		if (num > 0f)
		{
			TraceElementCommon.Instance.GetImpactPoint(hits, index, (IVector)(object)HitSurfacePoint);
			TraceElementCommon.Instance.GetImpactNormal(hits, index, (IVector)(object)HitSurfaceNormal);
			if (HitSurfaceNormal.ContainsNaN() || !HitSurfaceNormal.Normalize(9.99999993922529E-09))
			{
				return false;
			}
		}
		else
		{
			HitSurfaceNormal.Set((double)hits.NormalX_Array.Get(index), (double)hits.NormalY_Array.Get(index), (double)hits.NormalZ_Array.Get(index));
			float num2 = hits.PenetrationDepthArray.Get(index);
			if (HitSurfaceNormal.ContainsNaN() || !HitSurfaceNormal.Normalize(9.99999993922529E-09) || !float.IsFinite(num2) || num2 <= 0f || !float.IsFinite(radius) || radius <= 0f)
			{
				return false;
			}
			HitSurfaceNormal.Multiply((double)(radius - num2), HitSurfacePoint);
			start.Subtraction(HitSurfacePoint, HitSurfacePoint);
		}
		if (HitSurfaceNormal.DotProduct(GravityDirect) > 0.0)
		{
			HitSurfaceNormal.MultiplyEqual(-1.0);
		}
		return !HitSurfacePoint.ContainsNaN();
	}

	public void UpdateRotation(float deltaTime)
	{
		if (!IsExitingWater)
		{
			return;
		}
		if (Camera.IsModifiedArmRotationPitch)
		{
			StopWaterExit();
			return;
		}
		double num = ((ActiveWaterExitDuration > 0f) ? Math.Clamp((double)WaterExitElapsedTime / (double)ActiveWaterExitDuration, 0.0, 1.0) : 0.0);
		double num2 = num * num * (3.0 - 2.0 * num);
		WaterExitElapsedTime += Math.Max(0f, deltaTime);
		double num3 = ((ActiveWaterExitDuration > 0f) ? Math.Clamp((double)WaterExitElapsedTime / (double)ActiveWaterExitDuration, 0.0, 1.0) : 1.0);
		double num4 = num3 * num3 * (3.0 - 2.0 * num3);
		double pitch = WaterExitBeginPitchInGravity + (WaterExitGoalPitchInGravity - WaterExitBeginPitchInGravity) * num4;
		CameraUtility.SetPitchInGravity(Camera.DesiredCamera.ArmRotation, pitch, Camera.DesiredCamera.ArmRotation);
		Camera.IsModifiedArmRotationPitch = true;
		double waterExitPositionAlpha = ((num4 >= 1.0) ? 1.0 : ((num4 - num2) / (1.0 - num2)));
		if (num3 >= 1.0)
		{
			StopWaterExit();
		}
		WaterExitPositionAlpha = waterExitPositionAlpha;
	}

	private void BeginWaterExit()
	{
		FightCameraLogicComponent camera = Camera;
		CameraUtility.SetPitchInGravity(camera.CurrentCamera.ArmRotation, 0.0, WaterExitRotation);
		WaterExitRotation.Vector(TmpVector);
		double num = Math.Atan2(0.0 - SurfaceNormal.DotProduct(TmpVector), 0.0 - SurfaceNormal.DotProduct(GravityDirect)) / 0.01745329238474369;
		WaterExitBeginPitchInGravity = MathUtils.Instance.StandardizingPitch((double)CameraUtility.GetPitchInGravity(camera.CurrentCamera.ArmRotation));
		WaterExitGoalPitchInGravity = Math.Min(WaterExitBeginPitchInGravity, Math.Clamp(num + (double)camera.WaterExitPitch, -89.9, 89.9));
		ActiveWaterExitDuration = Math.Max(0f, camera.WaterExitDuration);
		WaterExitElapsedTime = 0f;
		IsExitingWater = true;
	}

	private void StopWaterExit()
	{
		IsExitingWater = false;
		WaterExitElapsedTime = 0f;
		WaterExitPositionAlpha = 0.0;
	}

	private void AvoidEntryRenderBand(Vector result)
	{
		if (!HasSurfaceContext || !TryGetSurfaceHeightInGravity(result, out var height) || height <= -30.0 || height >= 5.0)
		{
			EntryBandTargetSide = 0;
			return;
		}
		if (EntryBandTargetSide == 0)
		{
			int num = Math.Sign(GetSurfaceDistance(ActualLocation));
			EntryBandTargetSide = ((num == 0) ? TargetSide : (-num));
		}
		ApplySurfaceCrossing(EntryBandTargetSide, result);
	}

	public void UpdateLocation(Vector baseline, float deltaTime, bool hasLegacyWaterCollision, Vector result)
	{
		if (hasLegacyWaterCollision)
		{
			result.DeepCopy(baseline);
			WaterArmLengthOffset = 0.0;
			IsSurfaceTransitioning = false;
			IsStartingTransition = false;
			return;
		}
		ResolveSurfaceTarget(baseline, SurfaceTarget);
		double num = Math.Sqrt(Vector.DistSquared(ArmOrigin, baseline));
		if (IsStartingTransition)
		{
			WaterArmLengthOffset = Math.Sqrt(Vector.DistSquared(ArmOrigin, ActualLocation)) - num;
			IsStartingTransition = false;
		}
		double num2 = 1.0 - Math.Exp(-8f * Math.Max(0f, deltaTime));
		if (IsEnteringWater)
		{
			FollowArmOffset(baseline, num, 0.0, num2, result);
		}
		else
		{
			if (!HasSurfaceContext)
			{
				if (IsSurfaceTransitioning)
				{
					FollowArmOffset(baseline, num, 0.0, num2, result);
					IsSurfaceTransitioning = Math.Abs(WaterArmLengthOffset) > 0.5;
				}
				else
				{
					result.DeepCopy(SurfaceTarget);
					WaterArmLengthOffset = 0.0;
				}
				return;
			}
			if (!IsSurfaceTransitioning)
			{
				result.DeepCopy(SurfaceTarget);
			}
			else
			{
				double targetOffset = Math.Sqrt(Vector.DistSquared(ArmOrigin, SurfaceTarget)) - num;
				double alpha = ((IsExitingWater || WaterExitPositionAlpha > 0.0) ? WaterExitPositionAlpha : num2);
				FollowArmOffset(baseline, num, targetOffset, alpha, result);
			}
		}
		WaterArmLengthOffset = Math.Sqrt(Vector.DistSquared(ArmOrigin, result)) - num;
		bool flag = Vector.DistSquared(result, SurfaceTarget) <= 0.25;
		if (IsEnteringWater)
		{
			AvoidEntryRenderBand(result);
		}
		else
		{
			ApplySurfaceCrossing(TargetSide, result);
		}
		if ((!IsEnteringWater && HasSurfaceContext && IsSurfaceTransitioning && (double)TargetSide * GetSurfaceDistance(result) >= 0.0) & flag)
		{
			IsSurfaceTransitioning = false;
		}
	}

	private void FollowArmOffset(Vector baseline, double baselineLength, double targetOffset, double alpha, Vector result)
	{
		WaterArmLengthOffset += (targetOffset - WaterArmLengthOffset) * alpha;
		if (baselineLength <= 0.001)
		{
			result.DeepCopy(baseline);
			return;
		}
		double num = Math.Clamp(baselineLength + WaterArmLengthOffset, 0.0, baselineLength) / baselineLength;
		result.Set(ArmOrigin.X + (baseline.X - ArmOrigin.X) * num, ArmOrigin.Y + (baseline.Y - ArmOrigin.Y) * num, ArmOrigin.Z + (baseline.Z - ArmOrigin.Z) * num);
	}

	private void ApplySurfaceCrossing(int side, Vector result)
	{
		if (HasSurfaceContext && TryGetSurfaceHeightInGravity(result, out var height) && !(height <= -30.0) && !(height >= 5.0))
		{
			double num = (double)((side > 0) ? 5f : (-30f)) - height;
			result.Set(result.X - GravityDirect.X * num, result.Y - GravityDirect.Y * num, result.Z - GravityDirect.Z * num);
		}
	}
}
