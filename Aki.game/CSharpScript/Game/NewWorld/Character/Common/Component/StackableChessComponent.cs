using System;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component;

public class StackableChessComponent : EntityComponent, IStackableChessAgent, IChessAgent
{
	protected BaseActorComponent? ActorComp;

	private Vector? TargetVector;

	private Rotator? TargetRotator;

	public override bool NeedStartInternal => true;

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<BaseActorComponent>();
		return true;
	}

	public virtual Vector? GetStackableLocation()
	{
		return ActorComp?.ActorLocationProxy;
	}

	public virtual Rotator? GetStackableRotator(bool isSameDirection)
	{
		if (ActorComp == null)
		{
			return null;
		}
		if (isSameDirection)
		{
			return ActorComp.ActorRotationProxy;
		}
		if (TargetVector == null)
		{
			TargetVector = Vector.Create();
		}
		if (TargetRotator == null)
		{
			TargetRotator = Rotator.Create();
		}
		Vector actorForwardProxy = ActorComp.ActorForwardProxy;
		Vector actorUpProxy = ActorComp.ActorUpProxy;
		actorForwardProxy.RotateAngleAxis(180.0, actorUpProxy, TargetVector);
		TargetVector.Rotation((IRotator)(object)TargetRotator);
		return TargetRotator;
	}

	public void AttachToTarget(IStackableChessAgent target)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		BaseActorComponent actorComp = ((StackableChessComponent)target).ActorComp;
		BaseActorComponent? actorComp2 = ActorComp;
		if (actorComp2 == null || !((EntityComponent)actorComp2).Valid || actorComp == null || !((EntityComponent)actorComp).Valid)
		{
			return;
		}
		Nullable attachSocketName = GetAttachSocketName();
		if (attachSocketName.HasValue)
		{
			AActor? owner = ActorComp.Owner;
			if (owner != null)
			{
				owner.K2_AttachToComponent((USceneComponent)(object)actorComp.SkeletalMesh, attachSocketName.Value, (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, false, true);
			}
		}
	}

	public void DetachFromTarget(IStackableChessAgent target)
	{
		BaseActorComponent? actorComp = ActorComp;
		if (actorComp != null && ((EntityComponent)actorComp).Valid)
		{
			AActor? owner = ActorComp.Owner;
			if (owner != null)
			{
				owner.K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
			}
		}
	}

	public virtual void Move(Vector location, Rotator rotator, bool performIsForward, Action finishCallback)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		ActorComp?.SetActorLocationAndRotation(location.ToUeVector(false), rotator.ToUeRotator(), "ChessMove");
		finishCallback();
	}

	public virtual void Teleport(Vector location, Rotator rotator)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		ActorComp?.SetActorLocationAndRotation(location.ToUeVector(false), rotator.ToUeRotator(), "ChessTeleport");
	}

	public virtual void OnPreviousMoveStateChange(IStackableChessAgent agent, bool isMoving, bool previousIsForward, bool isSameDirection)
	{
	}

	public virtual bool IsPerformRecursion(int type)
	{
		return false;
	}

	public virtual void Perform(int type, Vector? pointLocation, Action finishCallback)
	{
		finishCallback();
	}

	public virtual void OnPreviousPerformStateChange(IStackableChessAgent agent, int type, bool isPerforming)
	{
	}

	public Vector? GetLocation()
	{
		return ActorComp?.ActorLocationProxy;
	}

	protected virtual Nullable GetAttachSocketName()
	{
		return null;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		StackableChessComponent stackableChessComponent = (StackableChessComponent)(object)componentTemplate;
		if (stackableChessComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (stackableChessComponent.TargetVector == null)
		{
			TargetVector = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TargetVector), "TargetVector"))
		{
			return false;
		}
		if (stackableChessComponent.TargetRotator == null)
		{
			TargetRotator = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TargetRotator), "TargetRotator"))
		{
			return false;
		}
		return true;
	}
}
