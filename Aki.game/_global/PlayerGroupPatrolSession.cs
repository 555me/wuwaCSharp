using System;
using System.Collections.Generic;

internal class PlayerGroupPatrolSession
{
	public int GroupEntityId;

	public int GroupOwnerPbDataId;

	public int PlayerEntityId;

	public CharacterActorComponent ActorComp;

	public BaseMoveComponent MoveComp;

	public CharacterCustomActionComponent CustomActionComp;

	public CharacterAnimationComponent? AnimComp;

	public BaseTagComponent? TagComp;

	public CharacterUnifiedStateComponent? UnifiedComp;

	public Nullable EcologyGameplayType;

	public bool InitialPlacementPending;

	public bool InitialPlacementCompleted;

	public bool InitialTurnStarted;

	public CustomSetActorRotation? InitialTurnAction;

	public bool EcologyTagApplied;

	public bool GroupSyncTagListenerActive;

	public readonly HashSet<int> GroupSyncedTagIds = new HashSet<int>();

	public bool PreciseFollowActive;

	public EPlayerPatrolRootMotionScaleMode RootMotionScaleMode;

	public float SavedRootMotionScale = -1f;

	public readonly Vector TargetLocation = Vector.Create();

	public readonly Vector MovePosition = Vector.Create();

	public readonly Vector PreciseMoveOffset = Vector.Create();

	public readonly Vector LastPlayerLocation = Vector.Create();

	public readonly Vector LastTargetLocation = Vector.Create();

	public float StationaryTimeSeconds;

	public float OriginalMaxSpeed;

	public bool OriginalIsWalkMode;

	public int MoveFailureCount;

	public EPlayerGroupPatrolState State;
}
