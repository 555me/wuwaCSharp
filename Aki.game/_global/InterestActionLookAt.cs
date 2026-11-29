using System;
using UnrealEngine;

public class InterestActionLookAt : InterestActionBase
{
	public override EInterestActionType Type => EInterestActionType.LookAt;

	public override bool IsExclusive => true;

	public override void OnEnter(Entity entity, InterestItemBase item)
	{
		CommonNpcPerformComponent component = entity.GetComponent<CommonNpcPerformComponent>();
		if (component != null)
		{
			Nullable lookAtTarget = GetLookAtTarget(item);
			if (lookAtTarget.HasValue)
			{
				component.SightTarget(lookAtTarget, EStareActionType.InterestEvent);
			}
		}
	}

	public override void OnLeave(Entity entity, InterestItemBase item)
	{
		entity.GetComponent<CommonNpcPerformComponent>()?.SightTarget(null, EStareActionType.InterestEvent);
	}

	public override int GetPriority(Entity entity, InterestItemBase item)
	{
		BaseActorComponent component = entity.GetComponent<BaseActorComponent>();
		if (component == null)
		{
			return int.MaxValue;
		}
		if (!item.GetLocation(InterestActionBase.TmpVector1))
		{
			return int.MaxValue;
		}
		return (int)Vector.DistSquared(component.ActorLocationProxy, InterestActionBase.TmpVector1);
	}

	private Nullable GetLookAtTarget(InterestItemBase item)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		switch (item.Type)
		{
		case EInterestItemType.Position:
			return OneOf<BaseActorComponent, Vector, AActor>.op_Implicit(((InterestItemPosition)item).Position);
		case EInterestItemType.Entity:
		{
			Entity? entity = ((InterestItemEntity)item).GetEntity();
			return OneOf<BaseActorComponent, Vector, AActor>.op_Implicit((entity != null) ? entity.GetComponent<BaseActorComponent>() : null);
		}
		default:
			return null;
		}
	}
}
