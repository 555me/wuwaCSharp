using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.NPC.Animal;
using UnrealEngine;

public class AnimalMoveToController
{
	private const int DISTANCE_ERROR_THRESHOLD = 100;

	private const float MAX_TURN_SPEED = 360f;

	private readonly CharacterActorComponent ActorComp;

	private readonly BaseUnifiedStateComponent StateComp;

	private readonly CharacterMoveComponent MoveComp;

	private readonly UCurveFloat? AngularVelocityCurve;

	private ECharMoveState MoveState;

	private bool RootMotion;

	private bool IsFly;

	private bool EnablePitchRotation;

	private Nullable OriginalMovementMode;

	private byte OriginalCustomMovementMode;

	private bool NavigationOn;

	private List<Vector>? MovePath;

	private int CurrentMoveIndex;

	private float RobustTurnSpeed;

	private bool IsInited;

	private bool ForceStop;

	private readonly Vector CacheVector = Vector.Create();

	private double DistanceErrorThreshold;

	private readonly float MaxAccelerationConfigCache;

	public AnimalMoveToController(Entity entity)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		ActorComp = entity.GetComponent<CharacterActorComponent>();
		if (UKuroStaticLibrary.IsObjectClassByName((UObject)(object)ActorComp.Owner, CharacterNameDefines.Instance.BP_BASEANIMAL))
		{
			AngularVelocityCurve = (ActorComp.Owner as BP_BaseAnimal_C)?.TurnSpeedCurve;
		}
		else
		{
			AngularVelocityCurve = null;
		}
		StateComp = entity.GetComponent<BaseUnifiedStateComponent>();
		MoveComp = entity.GetComponent<CharacterMoveComponent>();
		MaxAccelerationConfigCache = MoveComp.CharacterMovement.MaxAcceleration;
	}

	public void Init(ECharMoveState moveState, bool rootMotion, bool isFly = false, bool enablePitchRotation = false)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		MoveState = moveState;
		IsFly = isFly;
		EnablePitchRotation = enablePitchRotation;
		if (IsFly)
		{
			UCharacterMovementComponent characterMovement = MoveComp.CharacterMovement;
			if (characterMovement != null && !OriginalMovementMode.HasValue)
			{
				OriginalMovementMode = TEnumAsByte<EMovementMode>.op_Implicit(characterMovement.MovementMode);
				OriginalCustomMovementMode = characterMovement.CustomMovementMode;
			}
			ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)5,
				Context = "[AnimalMoveToController.Init]"
			});
		}
		StateComp.SetMoveState(moveState);
		MoveComp.ResetMaxSpeed(moveState);
		RootMotion = rootMotion;
		IsInited = true;
	}

	public void Start(FVectorDouble targetLocation, bool isNavigation, float turnSpeed, double distanceErrorThreshold = 100.0)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInited)
		{
			return;
		}
		NavigationOn = isNavigation && !IsFly;
		RobustTurnSpeed = turnSpeed;
		DistanceErrorThreshold = distanceErrorThreshold;
		ForceStop = false;
		if (IsFly)
		{
			ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)5,
				Context = "[AnimalMoveToController.Start]"
			});
			MoveComp.ResetMaxSpeed(MoveState);
		}
		if ((MoveState == ECharMoveState.NormalSwim || IsFly) && !RootMotion)
		{
			MoveComp.CharacterMovement.MaxAcceleration = MaxAccelerationConfigCache;
		}
		if (MovePath != null)
		{
			MovePath.Clear();
		}
		else
		{
			MovePath = new List<Vector>();
		}
		if (NavigationOn)
		{
			if (!AiControllerLibrary.NavigationFindPath((UObject)(object)UObjectGlobals.GetWorld((UObject)(object)ActorComp.Owner), ActorComp.ActorLocation, targetLocation, MovePath))
			{
				Vector val = Vector.Create();
				val.DeepCopy(ref targetLocation);
				MovePath.Add(val);
				CurrentMoveIndex = 0;
			}
			else
			{
				CurrentMoveIndex = 1;
			}
		}
		else
		{
			Vector val2 = Vector.Create();
			val2.DeepCopy(ref targetLocation);
			MovePath.Add(val2);
			CurrentMoveIndex = 0;
		}
	}

	public EAnimalMoveToState Update(float delta)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (ForceStop)
		{
			return EAnimalMoveToState.Failure;
		}
		Vector val = MovePath[CurrentMoveIndex];
		if (val.ContainsNaN())
		{
			return EAnimalMoveToState.Failure;
		}
		if (IsFly)
		{
			UCharacterMovementComponent? characterMovement = MoveComp.CharacterMovement;
			Nullable val2 = ((characterMovement != null) ? new Nullable(characterMovement.MovementMode) : ((Nullable)null));
			TEnumAsByte<EMovementMode> val3 = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)5);
			if (!val2.HasValue || val2.GetValueOrDefault() != val3)
			{
				ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)5,
					Context = "[AnimalMoveToController.Update]"
				});
				MoveComp.ResetMaxSpeed(MoveState);
			}
		}
		val.Subtraction(ActorComp.ActorLocationProxy, CacheVector);
		if (!IsFly)
		{
			GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, CacheVector);
		}
		if (CacheVector.Size() < DistanceErrorThreshold)
		{
			if (CurrentMoveIndex == MovePath.Count - 1)
			{
				return EAnimalMoveToState.Success;
			}
			CurrentMoveIndex++;
			return EAnimalMoveToState.Running;
		}
		CacheVector.Normalize(9.99999993922529E-09);
		if (CacheVector.ContainsNaN())
		{
			return EAnimalMoveToState.Failure;
		}
		ExecuteInputMoveLogic(CacheVector);
		return EAnimalMoveToState.Running;
	}

	public void Stop()
	{
		ForceStop = true;
	}

	public void Finish()
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		if ((MoveState == ECharMoveState.NormalSwim || IsFly) && !RootMotion)
		{
			ActorComp?.ClearInput();
			MoveComp.CharacterMovement.MaxAcceleration = MaxAccelerationConfigCache;
		}
		Nullable originalMovementMode = OriginalMovementMode;
		byte originalCustomMovementMode = OriginalCustomMovementMode;
		OriginalMovementMode = null;
		OriginalCustomMovementMode = 0;
		if (originalMovementMode.HasValue && ((UnrealObject)ActorComp.Actor).IsValid())
		{
			UCharacterMovementComponent? characterMovement = MoveComp.CharacterMovement;
			Nullable val = ((characterMovement != null) ? new Nullable(characterMovement.MovementMode) : ((Nullable)null));
			TEnumAsByte<EMovementMode> val2 = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)5);
			if (val.HasValue && val.GetValueOrDefault() == val2)
			{
				ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = originalMovementMode.Value,
					CustomMode = originalCustomMovementMode,
					Context = "[AnimalMoveToController.Finish]"
				});
			}
		}
		IsInited = false;
	}

	private void ExecuteInputMoveLogic(Vector direction)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		ActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(direction));
		float turnSpeed = RobustTurnSpeed;
		if (AngularVelocityCurve != null)
		{
			double num = MathUtils.Instance.GetAngleByVectorDot(Vector.op_Implicit(ActorComp.ActorForwardProxy), Vector.op_Implicit(direction)) * 0.01745329238474369;
			float floatValue = AngularVelocityCurve.GetFloatValue((float)num);
			turnSpeed = MathUtils.Instance.Lerp(RobustTurnSpeed, 360f, floatValue);
		}
		AiControllerLibrary.TurnToDirect(ActorComp, direction, turnSpeed, IsFly && EnablePitchRotation);
	}
}
