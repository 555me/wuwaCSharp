using System;

public class FreeFollowingRuntime
{
	private readonly Vector TempVector = Vector.Create();

	private readonly Vector TempVector2 = Vector.Create();

	private readonly Vector TempVector3 = Vector.Create();

	private readonly Vector TempVector4 = Vector.Create();

	private bool Initialized;

	private int LeaderEntityId;

	public double FollowerRadius;

	public double ActiveFollowRadius;

	public double ActiveStartFollowingRadius;

	public bool IsStopRadiusAccepted;

	public bool UseWalkFollowingRules;

	public double StopAngleError = double.NaN;

	public bool IsStopAngleAccepted;

	public double TargetDistance = double.NaN;

	public bool IsTargetDistanceAccepted;

	public double StopConfirmTime;

	private double LastDeltaSeconds;

	private bool HadValidTargetLastFrame;

	private readonly Vector WalkArrivalTarget = Vector.Create();

	private bool WalkArrivalTargetValid;

	private double WalkArrivalHoldRemaining;

	public double WalkBehindTargetPauseRemaining;

	public bool WalkBehindTargetPauseConsumed;

	public readonly Vector ReferenceForward = Vector.Create();

	private readonly Vector LastLeaderLocation = Vector.Create();

	private readonly Vector LeaderMoveDirection = Vector.Create();

	private readonly Vector PredictionCenter = Vector.Create();

	public double FilteredLeaderSpeed;

	private double FilteredLeaderAcceleration;

	public double ForwardOffset;

	public bool LeaderIsMoving;

	public bool LeaderIsStand;

	private readonly Vector FilteredMovementIntentVelocity = Vector.Create();

	public double MovementIntentRate = 1.0;

	public bool LocalMovementActive;

	public bool HoldForLocalMovement;

	private double LocalMovementConfirmTime;

	private double FilteredMovementPathSpeed;

	private double TimeSinceLastReversal = 1.5;

	private bool LeaderCleanReversalThisFrame;

	public EFreeFollowingState State;

	private double RadialLag;

	public bool IsDistanceFollowingActive;

	public bool OuterRingGateArmed;

	private double RejoinDuration;

	private double RecoverRate;

	private readonly Vector FormationTarget = Vector.Create();

	private readonly Vector RejoinTarget = Vector.Create();

	public EFreeFollowingSide CurrentSide = EFreeFollowingSide.Right;

	public double FollowerSideRate;

	public void Reset(CharacterActorComponent leader, bool followOnRight)
	{
		Initialized = true;
		LeaderEntityId = ((ObjectBase)((EntityComponent)leader).Entity).Id;
		CurrentSide = (followOnRight ? EFreeFollowingSide.Right : EFreeFollowingSide.Left);
		ResetRuntimeState();
		ReferenceForward.DeepCopy(leader.ActorForwardProxy);
		Vector.VectorPlaneProject(ReferenceForward, leader.ActorGravityDirectProxy, TempVector);
		if (TempVector.Normalize(9.99999993922529E-09))
		{
			ReferenceForward.DeepCopy(TempVector);
		}
		else
		{
			ReferenceForward.DeepCopy(leader.ActorForwardProxy);
		}
		PredictionCenter.DeepCopy(leader.ActorLocationProxy);
		LastLeaderLocation.DeepCopy(leader.ActorLocationProxy);
	}

	public void Clear()
	{
		Initialized = false;
		LeaderEntityId = 0;
		ResetRuntimeState();
	}

	private void ResetRuntimeState()
	{
		State = EFreeFollowingState.Stable;
		FilteredLeaderSpeed = 0.0;
		FilteredLeaderAcceleration = 0.0;
		ForwardOffset = 0.0;
		FollowerRadius = 0.0;
		ActiveFollowRadius = 0.0;
		ActiveStartFollowingRadius = 0.0;
		RadialLag = 0.0;
		IsDistanceFollowingActive = false;
		IsStopRadiusAccepted = false;
		StopAngleError = double.NaN;
		IsStopAngleAccepted = false;
		UseWalkFollowingRules = false;
		MovementIntentRate = 1.0;
		LocalMovementActive = false;
		HoldForLocalMovement = false;
		OuterRingGateArmed = false;
		WalkBehindTargetPauseRemaining = 0.0;
		WalkBehindTargetPauseConsumed = false;
		TargetDistance = double.NaN;
		IsTargetDistanceAccepted = false;
		StopConfirmTime = 0.0;
		ReferenceForward.Reset();
		LastLeaderLocation.Reset();
		LeaderMoveDirection.Reset();
		WalkArrivalTarget.Reset();
		FilteredMovementIntentVelocity.Reset();
		PredictionCenter.Reset();
		RejoinDuration = 0.0;
		RecoverRate = 0.0;
		LastDeltaSeconds = 0.0;
		HadValidTargetLastFrame = false;
		WalkArrivalTargetValid = false;
		WalkArrivalHoldRemaining = 0.0;
		LeaderIsMoving = false;
		LeaderIsStand = false;
		FollowerSideRate = 0.0;
		LocalMovementConfirmTime = 0.0;
		FilteredMovementPathSpeed = 0.0;
		TimeSinceLastReversal = 1.5;
		LeaderCleanReversalThisFrame = false;
	}

	public void Update(double deltaSeconds, CharacterActorComponent leader, CharacterActorComponent follower, ECharMoveState? leaderMoveState, bool useWalkFollowingRules, double rejoinEnterDistance, double rejoinExitDistance, double illegalDistance, FreeFollowingParams parameters)
	{
		if (!Initialized || LeaderEntityId != ((ObjectBase)((EntityComponent)leader).Entity).Id)
		{
			Reset(leader, parameters.FollowOnRight);
		}
		double num = (LastDeltaSeconds = Math.Max(deltaSeconds, 0.0001));
		if (useWalkFollowingRules != UseWalkFollowingRules)
		{
			StopConfirmTime = 0.0;
		}
		UseWalkFollowingRules = useWalkFollowingRules;
		ActiveFollowRadius = (useWalkFollowingRules ? parameters.WalkFollowRadius : parameters.FollowRadius);
		ActiveStartFollowingRadius = (useWalkFollowingRules ? parameters.WalkStartFollowingRadius : parameters.StartFollowingRadius);
		if (!UseWalkFollowingRules)
		{
			WalkBehindTargetPauseRemaining = 0.0;
			WalkBehindTargetPauseConsumed = false;
			ResetWalkArrivalHold();
		}
		else
		{
			WalkBehindTargetPauseRemaining = Math.Max(0.0, WalkBehindTargetPauseRemaining - num);
			WalkArrivalHoldRemaining = Math.Max(0.0, WalkArrivalHoldRemaining - num);
		}
		TargetDistance = double.NaN;
		IsTargetDistanceAccepted = false;
		if (IsDistanceFollowingActive && !HadValidTargetLastFrame)
		{
			StopConfirmTime = 0.0;
		}
		HadValidTargetLastFrame = false;
		FollowerRadius = Math.Sqrt(GravityUtils.Instance.GetDistSquared2dForActor(follower, follower.ActorLocationProxy, leader.ActorLocationProxy));
		RadialLag = Math.Max(0.0, FollowerRadius - ActiveFollowRadius);
		IsStopRadiusAccepted = FollowerRadius <= ActiveFollowRadius + 1.0;
		if (UseWalkFollowingRules && !IsStopRadiusAccepted && WalkBehindTargetPauseRemaining <= 0.0)
		{
			WalkBehindTargetPauseConsumed = false;
		}
		if (!UseWalkFollowingRules && !IsStopRadiusAccepted)
		{
			StopConfirmTime = 0.0;
		}
		if (!IsStopRadiusAccepted || IsDistanceFollowingActive)
		{
			StopAngleError = double.NaN;
			IsStopAngleAccepted = false;
		}
		UpdateLeaderMotion(num, leader, leaderMoveState, illegalDistance, parameters);
		HoldForLocalMovement = LocalMovementActive && IsStopRadiusAccepted;
		ReferenceForward.Multiply(ForwardOffset, PredictionCenter);
		PredictionCenter.AdditionEqual(leader.ActorLocationProxy);
		UpdateDistanceFollowingState();
		bool flag = WalkArrivalTargetValid && WalkArrivalHoldRemaining > 0.0;
		bool flag2 = IsWalkTemporaryPauseActive();
		if (!HoldForLocalMovement && !flag && !flag2)
		{
			UpdatePhysicalSide(leader, follower);
		}
		UpdateFollowState(num, RadialLag, rejoinEnterDistance, rejoinExitDistance);
	}

	public void CalculateTarget(Vector output, CharacterActorComponent leader, CharacterActorComponent follower, double angleOffset, FreeFollowingParams parameters)
	{
		switch (State)
		{
		case EFreeFollowingState.Rejoin:
			CalculateRejoinTarget(output, leader, follower, angleOffset, parameters);
			break;
		case EFreeFollowingState.Recover:
			CalculateRejoinTarget(RejoinTarget, leader, follower, angleOffset, parameters);
			CalculateFormationTarget(FormationTarget, leader, angleOffset, parameters);
			RejoinTarget.Multiply(1.0 - RecoverRate, output);
			FormationTarget.Multiply(RecoverRate, TempVector);
			output.AdditionEqual(TempVector);
			break;
		default:
			CalculateFormationTarget(output, leader, angleOffset, parameters);
			break;
		}
	}

	public double GetCandidateSideScore(Vector candidate, CharacterActorComponent leader)
	{
		candidate.Subtraction(PredictionCenter, TempVector2);
		Vector.VectorPlaneProject(TempVector2, leader.ActorGravityDirectProxy, TempVector3);
		GetReferenceRight(leader, TempVector);
		return TempVector3.DotProduct(TempVector) * (double)CurrentSide;
	}

	public void CopyPredictionCenter(Vector output)
	{
		output.DeepCopy(PredictionCenter);
	}

	public bool IsWalkTemporaryPauseActive()
	{
		return WalkBehindTargetPauseRemaining > 0.0;
	}

	public bool ShouldHoldPosition()
	{
		if (IsDistanceFollowingActive)
		{
			return IsWalkTemporaryPauseActive();
		}
		return true;
	}

	public bool TryStopAtTarget(CharacterActorComponent leader, CharacterActorComponent follower, Vector selectedTarget, double targetTolerance, FreeFollowingParams parameters)
	{
		HadValidTargetLastFrame = true;
		TargetDistance = Math.Sqrt(GravityUtils.Instance.GetDistSquared2dForActor(follower, follower.ActorLocationProxy, selectedTarget));
		double num = Math.Max(0.0, targetTolerance);
		IsTargetDistanceAccepted = TargetDistance <= num;
		if (!IsDistanceFollowingActive)
		{
			StopConfirmTime = 0.0;
			return false;
		}
		if (UseWalkFollowingRules)
		{
			StopAngleError = double.NaN;
			IsStopAngleAccepted = false;
			if (TryHoldAfterWalkArrival(follower, selectedTarget, num * 2.0))
			{
				return true;
			}
			if (TryPauseForWalkBehindTarget(leader, follower, selectedTarget, parameters))
			{
				return true;
			}
			if (!IsTargetDistanceAccepted)
			{
				StopConfirmTime = 0.0;
				return false;
			}
			if (!UpdateStopConfirmation(parameters))
			{
				return false;
			}
			StartWalkArrivalHold(selectedTarget);
			return true;
		}
		if (LeaderIsMoving)
		{
			StopConfirmTime = 0.0;
			return false;
		}
		if (!IsStopRadiusAccepted)
		{
			StopConfirmTime = 0.0;
			return false;
		}
		selectedTarget.Subtraction(PredictionCenter, TempVector);
		Vector.VectorPlaneProject(TempVector, leader.ActorGravityDirectProxy, TempVector2);
		follower.ActorLocationProxy.Subtraction(leader.ActorLocationProxy, TempVector3);
		Vector.VectorPlaneProject(TempVector3, leader.ActorGravityDirectProxy, TempVector4);
		if (!TempVector2.Normalize(9.99999993922529E-09) || !TempVector4.Normalize(9.99999993922529E-09))
		{
			StopAngleError = double.NaN;
			IsStopAngleAccepted = false;
			StopConfirmTime = 0.0;
			return false;
		}
		double d = MathUtils.Instance.Clamp(TempVector2.DotProduct(TempVector4), -1.0, 1.0);
		StopAngleError = Math.Acos(d) * 57.295780181884766;
		IsStopAngleAccepted = StopAngleError <= parameters.SideAngleTolerance;
		if (!IsStopAngleAccepted)
		{
			StopConfirmTime = 0.0;
			return false;
		}
		if (!UpdateStopConfirmation(parameters))
		{
			return false;
		}
		AcceptCurrentPositionAsReached();
		return true;
	}

	public void AcceptCurrentPositionAsReached()
	{
		IsDistanceFollowingActive = false;
		OuterRingGateArmed = true;
		State = EFreeFollowingState.Stable;
		RejoinDuration = 0.0;
		RecoverRate = 0.0;
	}

	private bool UpdateStopConfirmation(FreeFollowingParams parameters)
	{
		StopConfirmTime = Math.Min(parameters.StopConfirmTime, StopConfirmTime + LastDeltaSeconds);
		return StopConfirmTime >= parameters.StopConfirmTime;
	}

	private void StartWalkArrivalHold(Vector selectedTarget)
	{
		WalkArrivalTarget.DeepCopy(selectedTarget);
		WalkArrivalTargetValid = true;
		WalkArrivalHoldRemaining = 0.3;
		StopConfirmTime = 0.0;
	}

	private bool TryHoldAfterWalkArrival(CharacterActorComponent follower, Vector selectedTarget, double targetMoveTolerance)
	{
		if (!WalkArrivalTargetValid)
		{
			return false;
		}
		if (GravityUtils.Instance.GetDistSquared2dForActor(follower, selectedTarget, WalkArrivalTarget) > targetMoveTolerance * targetMoveTolerance)
		{
			ResetWalkArrivalHold();
			return false;
		}
		StopConfirmTime = 0.0;
		if (WalkArrivalHoldRemaining > 0.0)
		{
			return true;
		}
		if (LeaderIsMoving)
		{
			ResetWalkArrivalHold();
			return false;
		}
		ResetWalkArrivalHold();
		IsDistanceFollowingActive = false;
		OuterRingGateArmed = true;
		State = EFreeFollowingState.Stable;
		RejoinDuration = 0.0;
		RecoverRate = 0.0;
		return true;
	}

	private void ResetWalkArrivalHold()
	{
		WalkArrivalTargetValid = false;
		WalkArrivalHoldRemaining = 0.0;
	}

	private bool TryPauseForWalkBehindTarget(CharacterActorComponent leader, CharacterActorComponent follower, Vector selectedTarget, FreeFollowingParams parameters)
	{
		selectedTarget.Subtraction(follower.ActorLocationProxy, TempVector);
		Vector.VectorPlaneProject(TempVector, leader.ActorGravityDirectProxy, TempVector2);
		Vector.VectorPlaneProject(follower.ActorForwardProxy, leader.ActorGravityDirectProxy, TempVector3);
		if (!TempVector2.Normalize(9.99999993922529E-09) || !TempVector3.Normalize(9.99999993922529E-09))
		{
			return false;
		}
		double num = Math.Acos(MathUtils.Instance.Clamp(TempVector2.DotProduct(TempVector3), -1.0, 1.0)) * 57.295780181884766;
		if (!IsStopRadiusAccepted)
		{
			WalkBehindTargetPauseConsumed = false;
			return false;
		}
		if (num <= 80.0)
		{
			WalkBehindTargetPauseConsumed = false;
		}
		if (IsTargetDistanceAccepted || num < 100.0 || WalkBehindTargetPauseConsumed)
		{
			return false;
		}
		WalkBehindTargetPauseRemaining = parameters.WalkBehindTargetPauseTime;
		WalkBehindTargetPauseConsumed = true;
		StopConfirmTime = 0.0;
		return true;
	}

	private void UpdateLeaderMotion(double deltaSeconds, CharacterActorComponent leader, ECharMoveState? leaderMoveState, double illegalDistance, FreeFollowingParams parameters)
	{
		double num = CalculateLeaderMoveDirection(leader);
		double num2 = Math.Max(0.0, Math.Max(illegalDistance, ActiveStartFollowingRadius * 2.0));
		bool leaderMoveDiscontinuity = num > num2;
		double num3 = num / deltaSeconds;
		UpdateLeaderSpeedAndAcceleration(deltaSeconds, num3, leaderMoveDiscontinuity);
		UpdateMovementIntent(deltaSeconds, num3, leaderMoveDiscontinuity, parameters);
		UpdateForwardOffset(deltaSeconds, parameters);
		UpdateReferenceForward(deltaSeconds, leader, leaderMoveState, num3, leaderMoveDiscontinuity, parameters);
		LastLeaderLocation.DeepCopy(leader.ActorLocationProxy);
	}

	private void UpdateLeaderSpeedAndAcceleration(double deltaSeconds, double actualLeaderSpeed, bool leaderMoveDiscontinuity)
	{
		double num = ((!leaderMoveDiscontinuity && actualLeaderSpeed >= 30.0) ? actualLeaderSpeed : 0.0);
		LeaderIsMoving = num > 0.0;
		LeaderIsStand = !LeaderIsMoving;
		double filteredLeaderSpeed = FilteredLeaderSpeed;
		double exponentialAlpha = GetExponentialAlpha(deltaSeconds, 0.2);
		FilteredLeaderSpeed += (num - FilteredLeaderSpeed) * exponentialAlpha;
		double num2 = (FilteredLeaderSpeed - filteredLeaderSpeed) / deltaSeconds;
		double exponentialAlpha2 = GetExponentialAlpha(deltaSeconds, 0.12);
		FilteredLeaderAcceleration += (num2 - FilteredLeaderAcceleration) * exponentialAlpha2;
		FilteredLeaderAcceleration = MathUtils.Instance.Clamp(FilteredLeaderAcceleration, -1200.0, 1200.0);
	}

	private double CalculateLeaderMoveDirection(CharacterActorComponent leader)
	{
		leader.ActorLocationProxy.Subtraction(LastLeaderLocation, TempVector);
		Vector.VectorPlaneProject(TempVector, leader.ActorGravityDirectProxy, LeaderMoveDirection);
		double num = LeaderMoveDirection.Size();
		if (num > 0.0)
		{
			LeaderMoveDirection.MultiplyEqual(1.0 / num);
		}
		return num;
	}

	private void UpdateForwardOffset(double deltaSeconds, FreeFollowingParams parameters)
	{
		double num = (LocalMovementActive ? 0.0 : Math.Max(0.0, FilteredLeaderSpeed + FilteredLeaderAcceleration * 0.18));
		double num2 = MathUtils.Instance.Clamp(num / parameters.FullForwardOffsetSpeed, 0.0, 1.0);
		double num3 = num2 * num2 * (3.0 - 2.0 * num2);
		double num4 = parameters.MaxForwardOffset * num3;
		double exponentialAlpha = GetExponentialAlpha(deltaSeconds, 0.25);
		ForwardOffset += (num4 - ForwardOffset) * exponentialAlpha;
	}

	private void UpdateReferenceForward(double deltaSeconds, CharacterActorComponent leader, ECharMoveState? leaderMoveState, double directionUpdateSpeed, bool leaderMoveDiscontinuity, FreeFollowingParams parameters)
	{
		if (LeaderCleanReversalThisFrame && !LocalMovementActive)
		{
			ReferenceForward.DeepCopy(LeaderMoveDirection);
			StopConfirmTime = 0.0;
			return;
		}
		Vector val = LeaderMoveDirection;
		double num = directionUpdateSpeed;
		if (UseWalkFollowingRules)
		{
			num = FilteredMovementIntentVelocity.Size();
			if (num >= 30.0)
			{
				FilteredMovementIntentVelocity.Multiply(1.0 / num, TempVector3);
				val = TempVector3;
			}
		}
		if (!LeaderIsMoving || LocalMovementActive || leaderMoveDiscontinuity || !(num >= 30.0))
		{
			return;
		}
		double num2 = GravityUtils.Instance.GetAngleOffsetInGravityForActor(leader, ReferenceForward, val);
		if (Math.Abs(num2) >= 135.0)
		{
			ReferenceForward.DeepCopy(val);
			StopConfirmTime = 0.0;
		}
		else if (UseWalkFollowingRules)
		{
			double num3 = 180.0 * deltaSeconds;
			double num4 = MathUtils.Instance.Clamp(num2, 0.0 - num3, num3);
			ReferenceForward.RotateAngleAxis(num4, leader.ActorUpProxy, TempVector2);
			if (TempVector2.Normalize(9.99999993922529E-09))
			{
				ReferenceForward.DeepCopy(TempVector2);
			}
		}
		else if (Math.Abs(num2) > 3.0)
		{
			double smoothingTimeSeconds = ((leaderMoveState == ECharMoveState.Sprint) ? parameters.SprintReferenceDirectionSmoothingTime : parameters.RunReferenceDirectionSmoothingTime);
			double exponentialAlpha = GetExponentialAlpha(deltaSeconds, smoothingTimeSeconds);
			Vector.Lerp(ReferenceForward, val, exponentialAlpha, TempVector2);
			if (TempVector2.Normalize(9.99999993922529E-09))
			{
				ReferenceForward.DeepCopy(TempVector2);
			}
			else
			{
				ReferenceForward.DeepCopy(val);
			}
		}
	}

	private void UpdateMovementIntent(double deltaSeconds, double directionUpdateSpeed, bool leaderMoveDiscontinuity, FreeFollowingParams parameters)
	{
		LeaderCleanReversalThisFrame = false;
		if (!LeaderIsMoving | leaderMoveDiscontinuity)
		{
			ResetMovementIntent();
			return;
		}
		TimeSinceLastReversal = Math.Min(1.5, TimeSinceLastReversal + deltaSeconds);
		double num = FilteredMovementIntentVelocity.Size();
		if (directionUpdateSpeed >= 60.0 && num >= 60.0 && FilteredMovementIntentVelocity.DotProduct(LeaderMoveDirection) / num <= -0.7071067811865476)
		{
			if (TimeSinceLastReversal >= 1.5)
			{
				LeaderCleanReversalThisFrame = true;
				LeaderMoveDirection.Multiply(directionUpdateSpeed, FilteredMovementIntentVelocity);
				FilteredMovementPathSpeed = directionUpdateSpeed;
				MovementIntentRate = 1.0;
				LocalMovementConfirmTime = 0.0;
			}
			TimeSinceLastReversal = 0.0;
		}
		double exponentialAlpha = GetExponentialAlpha(deltaSeconds, parameters.MovementIntentSmoothingTime);
		LeaderMoveDirection.Multiply(directionUpdateSpeed, TempVector3);
		FilteredMovementIntentVelocity.MultiplyEqual(1.0 - exponentialAlpha);
		TempVector3.MultiplyEqual(exponentialAlpha);
		FilteredMovementIntentVelocity.AdditionEqual(TempVector3);
		FilteredMovementPathSpeed += (directionUpdateSpeed - FilteredMovementPathSpeed) * exponentialAlpha;
		if (FilteredMovementPathSpeed < 30.0)
		{
			MovementIntentRate = 1.0;
			LocalMovementActive = false;
			HoldForLocalMovement = false;
			LocalMovementConfirmTime = 0.0;
			return;
		}
		MovementIntentRate = MathUtils.Instance.Clamp(FilteredMovementIntentVelocity.Size() / FilteredMovementPathSpeed, 0.0, 1.0);
		if (!parameters.EnableLocalMovementHold)
		{
			LocalMovementActive = false;
			HoldForLocalMovement = false;
			LocalMovementConfirmTime = 0.0;
			return;
		}
		if (!(LocalMovementActive ? (MovementIntentRate >= 0.7) : (MovementIntentRate <= parameters.LocalMovementEnterRate)))
		{
			LocalMovementConfirmTime = 0.0;
			return;
		}
		double num2 = (LocalMovementActive ? 0.2 : parameters.LocalMovementEnterConfirmTime);
		LocalMovementConfirmTime = Math.Min(num2, LocalMovementConfirmTime + deltaSeconds);
		if (LocalMovementConfirmTime >= num2)
		{
			LocalMovementActive = !LocalMovementActive;
			LocalMovementConfirmTime = 0.0;
			StopConfirmTime = 0.0;
		}
	}

	private void ResetMovementIntent()
	{
		FilteredMovementIntentVelocity.Reset();
		FilteredMovementPathSpeed = 0.0;
		MovementIntentRate = 1.0;
		LocalMovementActive = false;
		HoldForLocalMovement = false;
		LocalMovementConfirmTime = 0.0;
		TimeSinceLastReversal = 1.5;
	}

	private void UpdateDistanceFollowingState()
	{
		if (HoldForLocalMovement)
		{
			ResetWalkArrivalHold();
			OuterRingGateArmed = true;
			IsDistanceFollowingActive = false;
			StopConfirmTime = 0.0;
			State = EFreeFollowingState.Stable;
			return;
		}
		if (LeaderIsStand)
		{
			OuterRingGateArmed = true;
		}
		if (!IsDistanceFollowingActive)
		{
			if (FollowerRadius > ActiveStartFollowingRadius + 1.0)
			{
				OuterRingGateArmed = false;
			}
			else if (OuterRingGateArmed)
			{
				State = EFreeFollowingState.Stable;
				return;
			}
			IsDistanceFollowingActive = true;
			StopConfirmTime = 0.0;
			State = EFreeFollowingState.FormationFollow;
		}
	}

	private void UpdateFollowState(double deltaSeconds, double radialLag, double rejoinEnterDistance, double rejoinExitDistance)
	{
		if (!IsDistanceFollowingActive)
		{
			State = EFreeFollowingState.Stable;
			return;
		}
		if (UseWalkFollowingRules)
		{
			State = EFreeFollowingState.FormationFollow;
			RejoinDuration = 0.0;
			RecoverRate = 0.0;
			return;
		}
		double num = Math.Max(rejoinEnterDistance, rejoinExitDistance);
		double num2 = Math.Min(rejoinEnterDistance, rejoinExitDistance);
		if (radialLag > num)
		{
			if (State != EFreeFollowingState.Rejoin)
			{
				State = EFreeFollowingState.Rejoin;
				RejoinDuration = 0.0;
				RecoverRate = 0.0;
			}
			RejoinDuration += deltaSeconds;
		}
		else if (State == EFreeFollowingState.Rejoin)
		{
			RejoinDuration += deltaSeconds;
			if (radialLag <= num2 && RejoinDuration >= 0.3)
			{
				State = EFreeFollowingState.Recover;
				RecoverRate = 0.0;
			}
		}
		else if (State == EFreeFollowingState.Recover)
		{
			RecoverRate = Math.Min(1.0, RecoverRate + deltaSeconds / 0.4);
			if (RecoverRate >= 1.0)
			{
				State = EFreeFollowingState.FormationFollow;
			}
		}
		else if (State == EFreeFollowingState.Stable)
		{
			State = EFreeFollowingState.FormationFollow;
		}
	}

	private void CalculateFormationTarget(Vector output, CharacterActorComponent leader, double angleOffset, FreeFollowingParams parameters)
	{
		CalculateFormationDirection(TempVector2, leader, angleOffset, parameters);
		BuildTargetFromDirection(output, leader, TempVector2);
	}

	private void CalculateFormationDirection(Vector output, CharacterActorComponent leader, double angleOffset, FreeFollowingParams parameters)
	{
		ReferenceForward.RotateAngleAxis(angleOffset, leader.ActorUpProxy, output);
		if (!output.Normalize(9.99999993922529E-09))
		{
			output.DeepCopy(ReferenceForward);
		}
		leader.ActorUpProxy.CrossProduct(output, TempVector4);
		if (!TempVector4.Normalize(9.99999993922529E-09))
		{
			TempVector4.DeepCopy(leader.ActorRightProxy);
		}
		double num = parameters.OffsetAngle * 0.01745329238474369;
		output.MultiplyEqual(Math.Sin(num));
		TempVector4.MultiplyEqual(Math.Cos(num) * (double)CurrentSide);
		output.AdditionEqual(TempVector4);
		output.Normalize(9.99999993922529E-09);
	}

	private void CalculateRejoinTarget(Vector output, CharacterActorComponent leader, CharacterActorComponent follower, double angleOffset, FreeFollowingParams parameters)
	{
		follower.ActorLocationProxy.Subtraction(PredictionCenter, TempVector2);
		Vector.VectorPlaneProject(TempVector2, leader.ActorGravityDirectProxy, TempVector);
		TempVector2.DeepCopy(TempVector);
		GetReferenceRight(leader, TempVector3);
		if (!TempVector2.Normalize(9.99999993922529E-09) || TempVector2.DotProduct(TempVector3) * (double)CurrentSide <= 0.01)
		{
			CalculateFormationTarget(output, leader, angleOffset, parameters);
			return;
		}
		if (TempVector2.DotProduct(ReferenceForward) < 0.0)
		{
			TempVector3.Multiply((double)CurrentSide, TempVector2);
		}
		TempVector2.RotateAngleAxis(angleOffset, leader.ActorUpProxy, TempVector4);
		BuildTargetFromDirection(output, leader, TempVector4);
	}

	private void BuildTargetFromDirection(Vector output, CharacterActorComponent leader, Vector direction)
	{
		direction.Multiply(ActiveFollowRadius, output);
		output.AdditionEqual(PredictionCenter);
		GravityUtils.Instance.AddZnInGravityForActor(leader, output, 0f - leader.ScaledHalfHeight);
	}

	private void UpdatePhysicalSide(CharacterActorComponent leader, CharacterActorComponent follower)
	{
		follower.ActorLocationProxy.Subtraction(PredictionCenter, TempVector2);
		Vector.VectorPlaneProject(TempVector2, leader.ActorGravityDirectProxy, TempVector3);
		if (!TempVector3.Normalize(9.99999993922529E-09))
		{
			FollowerSideRate = 0.0;
			return;
		}
		GetReferenceRight(leader, TempVector);
		FollowerSideRate = MathUtils.Instance.Clamp(TempVector3.DotProduct(TempVector), -1.0, 1.0);
		EFreeFollowingSide eFreeFollowingSide = ((FollowerSideRate > 0.0) ? EFreeFollowingSide.Right : EFreeFollowingSide.Left);
		double num = (UseWalkFollowingRules ? 0.052335956242943835 : 0.25881904510252074);
		if (eFreeFollowingSide != CurrentSide && !(Math.Abs(FollowerSideRate) < num))
		{
			CurrentSide = eFreeFollowingSide;
			StopConfirmTime = 0.0;
		}
	}

	private void GetReferenceRight(CharacterActorComponent leader, Vector output)
	{
		leader.ActorUpProxy.CrossProduct(ReferenceForward, output);
		if (!output.Normalize(9.99999993922529E-09))
		{
			output.DeepCopy(leader.ActorRightProxy);
		}
	}

	private double GetExponentialAlpha(double deltaSeconds, double smoothingTimeSeconds)
	{
		if (!(smoothingTimeSeconds <= 0.0))
		{
			return 1.0 - Math.Exp((0.0 - deltaSeconds) / smoothingTimeSeconds);
		}
		return 1.0;
	}
}
