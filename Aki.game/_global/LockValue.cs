using Aki.Protocol;

public class LockValue : BuffEffect
{
	protected EAttributeType AttributeId;

	protected float Offset;

	protected float Percent;

	public LockValue(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ != null)
		{
			if (extraEffectParameters_.Length != 0)
			{
				AttributeId = (EAttributeType)int.Parse(extraEffectParameters_[0]);
			}
			if (extraEffectParameters_.Length > 1)
			{
				Offset = float.Parse(extraEffectParameters_[1]);
			}
			Percent = 0f;
			if (extraEffectParameters_.Length > 2)
			{
				Percent = float.Parse(extraEffectParameters_[2]);
			}
		}
	}

	public override void OnCreated()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Entity? ownerEntity = OwnerEntity;
		((ownerEntity != null) ? ownerEntity.CheckGetComponent<BaseAttributeComponent>() : null)?.AddAttributeValueLock(ActiveHandleId, AttributeId, Percent, Offset);
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnRemoved(bool bPremature)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Entity? ownerEntity = OwnerEntity;
		((ownerEntity != null) ? ownerEntity.CheckGetComponent<BaseAttributeComponent>() : null)?.RemoveAttributeValueLock(ActiveHandleId, AttributeId);
	}

	public override string GetDebugEffectString()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (!CharacterAttributeTypes.stateAttributeIds.Contains(AttributeId))
		{
			return $"锁定非状态属性{AttributeId}为固定值{Offset}";
		}
		return $"锁定状态属性{AttributeId}为{Percent / 100f}% + {Offset}";
	}
}
