using System;
using Aki.Config;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Effect;
using UnrealEngine;

public class GameplayCueFollow : GameplayCueEffect
{
	private const float MAGIC_NUMBER = 0.1f;

	private readonly Vector ActorLocation = Vector.Create();

	private readonly Vector Direction = Vector.Create();

	private readonly Vector BorderLocation = Vector.Create();

	private readonly Rotator BorderRotation = Rotator.Create();

	private readonly Vector CurrentLocation = Vector.Create();

	private readonly Rotator CurrentRotation = Rotator.Create();

	private Vector TargetLocation = Vector.Create();

	private Rotator TargetRotation = Rotator.Create();

	private bool IsLockRevolution;

	private bool IsLockRotation;

	private bool IsLockCamera;

	private readonly Rotator LockRotation = Rotator.Create();

	private readonly Rotator CameraRotation = Rotator.Create();

	private float InterpSpeed;

	private Vector? FaultTolerance;

	private float FarthestDistance;

	private double ClosestDistance;

	private bool IsMoving;

	private BaseMoveComponent? MoveComp;

	private Vector? TempLocationInGravity;

	private Rotator? TempRotationInGravity;

	private Rotator? LockRotationInGravity;

	protected override void OnInit()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		base.OnInit();
		IsLockRevolution = CueConfig.BLockRevolution;
		InterpSpeed = CueConfig.InterpSpeed;
		Vector value = CueConfig.FaultTolerance.Value;
		FaultTolerance = Vector.Create((double)Math.Abs(value.X), (double)Math.Abs(value.Y), (double)Math.Abs(value.Z));
		FarthestDistance = CueConfig.FarthestDistance;
		Vector value2 = CueConfig.LockRotation.Value;
		Vector val = Vector.Create((double)value2.X, (double)value2.Y, (double)value2.Z);
		IsLockRotation = !val.IsZero();
		val.Rotation((IRotator)(object)LockRotation);
		IsLockCamera = CueConfig.LockCamera;
		WorldEntity? entity = EntityHandle.Entity;
		MoveComp = ((entity != null) ? ((Entity)entity).GetComponent<BaseMoveComponent>() : null);
	}

	protected override void OnTick(float delta)
	{
		base.OnTick(delta);
		RefreshEffectLocationAndRotation(delta);
	}

	protected override void AttachEffect(bool _ = false)
	{
		RefreshEffectLocationAndRotation();
	}

	protected override void SetTargetMeshAndSocket()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		base.SetTargetMeshAndSocket();
		Transform socketTransform = SocketTransform;
		FTransformDouble val = ((USceneComponent)TargetMesh).D_GetSocketTransform(TargetSocket, (ERelativeTransformSpace)0);
		socketTransform.FromUeTransform(ref val);
		RelativeTransform.ComposeTransforms(SocketTransform, TargetTransform);
		Vector actorLocation = ActorLocation;
		FVectorDouble val2 = ((AActor)ActorInternal).D_K2_GetActorLocation();
		actorLocation.FromUeVector(ref val2);
		ClosestDistance = Vector.Dist2D(TargetTransform.GetLocation(), ActorLocation);
	}

	private void RefreshEffectLocationAndRotation(float? delta = null)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected Obj, but got Unknown
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		if (!EffectSystem.Instance.IsValid(EffectViewHandle))
		{
			return;
		}
		OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(EffectViewHandle);
		Vector currentLocation = CurrentLocation;
		FVectorDouble val = effectActor.D_K2_GetActorLocation();
		currentLocation.FromUeVector(ref val);
		Rotator currentRotation = CurrentRotation;
		FRotator val2 = effectActor.K2_GetActorRotation();
		currentRotation.FromUeRotator(ref val2);
		if (IsLockRevolution)
		{
			if (IsStandardGravity())
			{
				Vector targetLocation = TargetLocation;
				val = ((USceneComponent)TargetMesh).D_GetSocketLocation(TargetSocket);
				targetLocation.FromUeVector(ref val);
				TargetLocation.AdditionEqual(RelativeTransform.GetLocation());
				Rotator targetRotation = TargetRotation;
				val2 = ((USceneComponent)TargetMesh).GetSocketRotation(TargetSocket);
				targetRotation.FromUeRotator(ref val2);
			}
			else
			{
				Vector targetLocation2 = TargetLocation;
				val = ((USceneComponent)TargetMesh).D_GetSocketLocation(TargetSocket);
				targetLocation2.FromUeVector(ref val);
				if (TempLocationInGravity == null)
				{
					TempLocationInGravity = new Vector();
				}
				Vector location = RelativeTransform.GetLocation();
				Quat val3 = CameraModel.Instance.MainModel.FightCamera?.LogicComponent?.GravityQuat;
				if (val3 != null)
				{
					val3.RotateVector(location, TempLocationInGravity);
				}
				else
				{
					TempLocationInGravity.FromUeVector(location);
				}
				TargetLocation.AdditionEqual(TempLocationInGravity);
				Rotator targetRotation2 = TargetRotation;
				val2 = ((USceneComponent)TargetMesh).GetSocketRotation(TargetSocket);
				targetRotation2.FromUeRotator(ref val2);
			}
		}
		else
		{
			Transform socketTransform = SocketTransform;
			FTransformDouble val4 = ((USceneComponent)TargetMesh).D_GetSocketTransform(TargetSocket, (ERelativeTransformSpace)0);
			socketTransform.FromUeTransform(ref val4);
			if (IsLockCamera)
			{
				if (IsStandardGravity())
				{
					CameraRotation.Pitch = 0f;
					CameraRotation.Yaw = CameraController.Instance.MainModel.CameraRotator.Yaw;
					CameraRotation.Roll = 0f;
				}
				else
				{
					float? num = CameraModel.Instance.MainModel.FightCamera?.LogicComponent?.CameraRotationInGravity.Yaw;
					if (num.HasValue)
					{
						if (TempRotationInGravity == null)
						{
							TempRotationInGravity = Rotator.Create(0f, 0f, 0f);
						}
						TempRotationInGravity.Yaw = num.Value;
						CameraUtility.GetRotatorInNormal(TempRotationInGravity, CameraRotation);
					}
				}
				SocketTransform.SetRotation((IQuat)(object)CameraRotation.Quaternion((Quat)null));
			}
			RelativeTransform.ComposeTransforms(SocketTransform, TargetTransform);
			TargetLocation = TargetTransform.GetLocation();
			TargetRotation = TargetTransform.GetRotation().Rotator((Rotator)null);
		}
		if (delta.HasValue)
		{
			double num2 = Vector.Distance(CurrentLocation, TargetLocation);
			if (num2 < 0.10000000149011612)
			{
				IsMoving = false;
				return;
			}
			CorrectTargetByTolerance(CurrentLocation, TargetLocation);
			CorrectTargetByFarthestDistance(CurrentLocation, TargetLocation, CurrentRotation, TargetRotation, num2);
			MathUtils.Instance.VectorInterpTo(CurrentLocation, TargetLocation, (double)delta.Value, (double)InterpSpeed, TargetLocation);
			MathUtils.Instance.RotatorInterpTo(CurrentRotation, TargetRotation, (double)delta.Value, (double)InterpSpeed, TargetRotation);
		}
		Vector actorLocation = ActorLocation;
		val = ((AActor)ActorInternal).D_K2_GetActorLocation();
		actorLocation.FromUeVector(ref val);
		if (!CurrentRotation.Equals(TargetRotation, 0.1f) && Vector.Dist2D(TargetLocation, ActorLocation) < ClosestDistance && IsStandardGravity())
		{
			ActorLocation.Z = TargetLocation.Z;
			TargetLocation.Subtraction(ActorLocation, Direction);
			Direction.Normalize(9.99999993922529E-09);
			Direction.MultiplyEqual(ClosestDistance);
			ActorLocation.Addition(Direction, TargetLocation);
		}
		effectActor.D_K2_SetActorLocationAndRotation(TargetLocation.ToUeVector(false), IsLockRotation ? GetLockRotation().ToUeRotator() : TargetRotation.ToUeRotator(), bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: true);
	}

	private void CorrectTargetByTolerance(Vector currentLocation, Vector targetLocation)
	{
		if (!IsMoving)
		{
			targetLocation.X = MathUtils.Instance.Clamp(currentLocation.X, targetLocation.X - FaultTolerance.X, targetLocation.X + FaultTolerance.X);
			bool flag = targetLocation.X != currentLocation.X;
			targetLocation.Y = MathUtils.Instance.Clamp(currentLocation.Y, targetLocation.Y - FaultTolerance.Y, targetLocation.Y + FaultTolerance.Y);
			bool flag2 = targetLocation.Y != currentLocation.Y;
			targetLocation.Z = MathUtils.Instance.Clamp(currentLocation.Z, targetLocation.Z - FaultTolerance.Z, targetLocation.Z + FaultTolerance.Z);
			bool flag3 = targetLocation.Z != currentLocation.Z;
			if (flag | flag2 | flag3)
			{
				IsMoving = true;
			}
		}
	}

	private void CorrectTargetByFarthestDistance(Vector currentLocation, Vector targetLocation, Rotator currentRotation, Rotator targetRotation, double distance)
	{
		double num = (double)FarthestDistance / Math.Max(distance, 0.10000000149011612);
		if (num < 1.0)
		{
			Vector.Lerp(targetLocation, currentLocation, num, BorderLocation);
			Rotator.Lerp(targetRotation, currentRotation, (float)num, BorderRotation);
			currentLocation.DeepCopy(BorderLocation);
			currentRotation.DeepCopy(BorderRotation);
		}
	}

	private bool IsStandardGravity()
	{
		if (MoveComp == null)
		{
			return true;
		}
		return MoveComp.IsStandardGravity;
	}

	private Rotator GetLockRotation()
	{
		if (IsStandardGravity())
		{
			return LockRotation;
		}
		Quat val = CameraModel.Instance.MainModel.FightCamera?.LogicComponent?.GravityQuat;
		if (val != null)
		{
			if (LockRotationInGravity == null)
			{
				LockRotationInGravity = Rotator.Create();
			}
			val.Rotator(LockRotationInGravity);
			LockRotationInGravity.AdditionEqual((IRotator)(object)LockRotation);
			return LockRotationInGravity;
		}
		return LockRotation;
	}
}
