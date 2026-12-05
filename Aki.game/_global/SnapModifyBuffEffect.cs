using System;
using System.Collections.Generic;
using Aki.Protocol;

public abstract class SnapModifyBuffEffect : BuffEffect
{
	public ESnapTargetType? TargetType;

	public bool NeedCheckCritical;

	protected SnapModifyBuffEffect(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}

	protected override bool CheckAuthority()
	{
		return false;
	}

	public bool TryExecuteSnap(Partial_RequirementPayload context, IBuffComponent opponent, Dictionary<EAttributeType, float> resultMap, SnapshotPayload snapshots)
	{
		if (!Check(context, opponent))
		{
			return false;
		}
		ExecuteContext = context;
		LoopLock = Time.Instance.Frame;
		OnExecuteSnap(resultMap, snapshots);
		PostExecuted();
		LoopLock = -1;
		ExecuteContext = null;
		return true;
	}

	protected virtual void OnExecuteSnap(Dictionary<EAttributeType, float> resultMap, SnapshotPayload snapshots)
	{
		OnExecute(resultMap, snapshots);
	}

	protected float GetAttrValue(SnapshotPayload snapshots, EAttributeType attrId, EAttributeRefType attributeType, ESnapAttributeSourceType targetType)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		IAttributeSet attrSet = GetAttrSet(snapshots, targetType);
		if (attrSet == null)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)62, "[SnapModifier] Get attributeSet failed.", default(ReadOnlySpan<(string, object)>));
			return 0f;
		}
		if (attributeType == EAttributeRefType.BaseValue)
		{
			return attrSet.GetBaseValue(attrId);
		}
		return attrSet.GetCurrentValue(attrId);
	}

	private IAttributeSet? GetAttrSet(SnapshotPayload snapshots, ESnapAttributeSourceType targetType)
	{
		switch (targetType)
		{
		case ESnapAttributeSourceType.BuffHolder:
		{
			Entity? ownerEntity = OwnerEntity;
			return (ownerEntity != null) ? ownerEntity.GetComponent<BaseAttributeComponent>() : null;
		}
		case ESnapAttributeSourceType.BuffMaker:
		{
			EntityHandle? instigatorEntity = InstigatorEntity;
			object result;
			if (instigatorEntity == null)
			{
				result = null;
			}
			else
			{
				WorldEntity? entity = instigatorEntity.Entity;
				result = ((entity != null) ? ((Entity)entity).GetComponent<BaseAttributeComponent>() : null);
			}
			return (IAttributeSet?)result;
		}
		case ESnapAttributeSourceType.Attacker:
			return snapshots.AttackerSnapshot;
		case ESnapAttributeSourceType.Target:
			return snapshots.TargetSnapshot;
		default:
			return null;
		}
	}
}
