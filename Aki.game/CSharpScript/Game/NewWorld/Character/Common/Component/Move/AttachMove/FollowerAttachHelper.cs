using System;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move.AttachMove;

public class FollowerAttachHelper
{
	private CharacterActorComponent? ActorComp;

	private BaseMoveComponent? MoveComp;

	private CharacterAnimationComponent? AnimComp;

	private UeMovementTickManageComponent? UeMovementComp;

	private CharacterActorComponent? Leader;

	private int UeMovementCompDisableHandle;

	private bool Attached;

	private Nullable MovementModeBeforeAttach;

	private byte CustomMovementModeBeforeAttach;

	public void Init(Entity entity)
	{
		ActorComp = entity.GetComponent<CharacterActorComponent>();
		MoveComp = entity.GetComponent<BaseMoveComponent>();
		AnimComp = entity.GetComponent<CharacterAnimationComponent>();
		UeMovementComp = entity.GetComponent<UeMovementTickManageComponent>();
	}

	public bool IsAttached()
	{
		return Attached;
	}

	public CharacterActorComponent? GetLeader()
	{
		return Leader;
	}

	public bool AttachToLeader(CharacterActorComponent leader, string attachSocket, Transform attachTransform)
	{
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null)
		{
			TsBaseCharacter actor = actorComp.Actor;
			if (((actor != null) ? new bool?(((UnrealObject)actor).IsValid()) : ((bool?)null)) == true && leader != null)
			{
				USkeletalMeshComponent mesh = ((ACharacter)leader.Actor).Mesh;
				if (((mesh != null) ? new bool?(((UnrealObject)mesh).IsValid()) : ((bool?)null)) == true && attachSocket.Length >= 1)
				{
					Leader = leader;
					EnableUeMovement(enable: false, "[AttachMove] AttachToLeader");
					MoveComp?.SetLockedRotation(@lock: true);
					if (!DoSocketAttach(leader, attachSocket, attachTransform))
					{
						RestoreMovementMode("[AttachMove] AttachToLeader rollback");
						MoveComp?.SetLockedRotation(@lock: false);
						EnableUeMovement(enable: true, "[AttachMove] AttachToLeader rollback");
						Leader = null;
						return false;
					}
					Attached = true;
					return true;
				}
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
		buffer[1] = ("AttachSocket", attachSocket);
		instance.Error((ELogModule)85, (ELogAuthor)43, "[AttachMove] AttachToLeader 失败：参数无效", (ReadOnlySpan<(string, object)>)buffer);
		return false;
	}

	public void DetachFromLeader()
	{
		if (Attached)
		{
			DoDetach();
			RestoreMovementMode("[AttachMove] DetachFromLeader");
			EnableUeMovement(enable: true, "[AttachMove] DetachFromLeader");
			MoveComp?.SetLockedRotation(@lock: false);
			Attached = false;
			Leader = null;
		}
	}

	public void Dispose()
	{
		if (Attached)
		{
			DetachFromLeader();
		}
		ActorComp = null;
		MoveComp = null;
		AnimComp = null;
		UeMovementComp = null;
	}

	private bool DoSocketAttach(CharacterActorComponent leader, string attachSocket, Transform attachTransform)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (((ACharacter)leader.Actor).Mesh == null || !((UnrealObject)((ACharacter)leader.Actor).Mesh).IsValid())
		{
			return false;
		}
		FName val = new FName(attachSocket);
		FTransformDouble val2 = ((USceneComponent)((ACharacter)leader.Actor).Mesh).D_GetSocketTransform(val, (ERelativeTransformSpace)1);
		FTransformDouble actorTransform = leader.ActorTransform;
		FTransformDouble val3 = UKismetMathLibrary.D_ComposeTransforms(ref val2, ref actorTransform);
		FTransformDouble val4 = attachTransform.ToUeTransform();
		FTransformDouble val5 = UKismetMathLibrary.D_ComposeTransforms(ref val4, ref val3);
		FTransformDouble actorTransform2 = ActorComp.ActorTransform;
		actorTransform2.GetTranslation();
		UCharacterMovementComponent characterMovement = ((ACharacter)ActorComp.Actor).CharacterMovement;
		if (characterMovement != null && ((UnrealObject)characterMovement).IsValid())
		{
			MovementModeBeforeAttach = TEnumAsByte<EMovementMode>.op_Implicit(characterMovement.MovementMode);
			CustomMovementModeBeforeAttach = characterMovement.CustomMovementMode;
			characterMovement.SetMovementMode((EMovementMode)0, (byte)0);
		}
		((AActor)ActorComp.Actor).D_K2_SetActorTransformForce(ref val5, false, ref WorldGlobal.SweepHitResult, true);
		if (!AttachToActorController.Instance.AttachToComponent((AActor?)(object)ActorComp.Actor, (USceneComponent?)(object)((ACharacter)leader.Actor).Mesh, EDetachType.DestroyExternal, "FollowerAttachHelper.DoSocketAttach", val, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, bWeldSimulatedBodies: false))
		{
			return false;
		}
		USceneComponent rootComponent = ((AActor)ActorComp.Actor).RootComponent;
		if (rootComponent != null && ((UnrealObject)rootComponent).IsValid())
		{
			rootComponent.D_K2_SetRelativeTransform(ref val4, false, ref WorldGlobal.SweepHitResult, true);
		}
		return true;
	}

	private void DoDetach()
	{
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null)
		{
			TsBaseCharacter actor = actorComp.Actor;
			if (((actor != null) ? new bool?(((UnrealObject)actor).IsValid()) : ((bool?)null)) == true)
			{
				AttachToActorController.Instance.DetachActor((AActor?)(object)ActorComp.Actor, destroy: false, "FollowerAttachHelper.DoDetach", (EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
			}
		}
	}

	private void RestoreMovementMode(string context)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Nullable movementModeBeforeAttach = MovementModeBeforeAttach;
		if (movementModeBeforeAttach.HasValue)
		{
			ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = movementModeBeforeAttach.Value,
				CustomMode = CustomMovementModeBeforeAttach,
				Context = context
			});
			MovementModeBeforeAttach = null;
			CustomMovementModeBeforeAttach = 0;
		}
	}

	private void EnableUeMovement(bool enable, string reason)
	{
		if (UeMovementComp != null && ((EntityComponent)UeMovementComp).Valid)
		{
			if (enable && UeMovementCompDisableHandle != 0)
			{
				((EntityComponent)UeMovementComp).Enable((int?)UeMovementCompDisableHandle, reason);
				UeMovementCompDisableHandle = 0;
				AnimComp?.ConsumeRootMotion();
			}
			else if (!enable && UeMovementCompDisableHandle == 0)
			{
				UeMovementCompDisableHandle = ((EntityComponent)UeMovementComp).Disable(reason);
			}
		}
	}
}
