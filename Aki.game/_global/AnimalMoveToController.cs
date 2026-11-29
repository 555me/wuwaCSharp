using System.Collections.Generic;
using AkiClient.Game.Aki.Character.NPC.Animal;
using UnrealEngine;
using UnrealEngine.Extension;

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

	public void Init(ECharMoveState moveState, bool rootMotion)
	{
		MoveState = moveState;
		StateComp.SetMoveState(moveState);
		RootMotion = rootMotion;
		IsInited = true;
	}

	public void Start(Vector targetLocation, bool isNavigation, float turnSpeed, double distanceErrorThreshold = 100.0)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInited)
		{
			return;
		}
		NavigationOn = isNavigation;
		RobustTurnSpeed = turnSpeed;
		DistanceErrorThreshold = distanceErrorThreshold;
		ForceStop = false;
		if (MoveState == ECharMoveState.NormalSwim && !RootMotion)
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
			if (!AiControllerLibrary.NavigationFindPath((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)ActorComp.Owner), ActorComp.ActorLocation, targetLocation.ToUeVector(false), MovePath))
			{
				Vector val = Vector.Create();
				val.DeepCopy(targetLocation);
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
			val2.DeepCopy(targetLocation);
			MovePath.Add(val2);
			CurrentMoveIndex = 0;
		}
	}

	public EAnimalMoveToState Update(float delta)
	{
		if (ForceStop)
		{
			return EAnimalMoveToState.Failure;
		}
		Vector val = MovePath[CurrentMoveIndex];
		if (val.ContainsNaN())
		{
			return EAnimalMoveToState.Failure;
		}
		val.Subtraction(ActorComp.ActorLocationProxy, CacheVector);
		GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, CacheVector);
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
		if (val.ContainsNaN())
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
		if (MoveState == ECharMoveState.NormalSwim && !RootMotion)
		{
			ActorComp?.ClearInput();
			MoveComp.CharacterMovement.MaxAcceleration = MaxAccelerationConfigCache;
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
		AiControllerLibrary.TurnToDirect(ActorComp, direction, turnSpeed);
	}
}
