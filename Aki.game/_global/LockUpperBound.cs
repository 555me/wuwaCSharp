using Aki.Protocol;

public class LockUpperBound : BuffEffect
{
	protected EAttributeType AttributeId;

	protected float Offset;

	protected float Percent;

	public LockUpperBound(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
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
			Percent = AbilityUtils.GetLevelValue(parameters.ExtraEffectGrowParameters1, Level, 0f);
			Offset = AbilityUtils.GetLevelValue(parameters.ExtraEffectGrowParameters2, Level, 0f);
			if (extraEffectParameters_.Length > 2)
			{
				Percent = float.Parse(extraEffectParameters_[2]);
			}
		}
	}

	public override void OnCreated()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Entity? ownerEntity = OwnerEntity;
		if (ownerEntity != null)
		{
			ownerEntity.CheckGetComponent<BaseAttributeComponent>()?.AddIntervalLock(EAttributeIntervalLockType.UpperBoundLock, ActiveHandleId, AttributeId, Percent, Offset);
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnRemoved(bool bPremature)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Entity? ownerEntity = OwnerEntity;
		if (ownerEntity != null)
		{
			ownerEntity.CheckGetComponent<BaseAttributeComponent>()?.RemoveIntervalLock(EAttributeIntervalLockType.UpperBoundLock, ActiveHandleId, AttributeId);
		}
	}

	public override string GetDebugEffectString()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		return $"锁定属性{AttributeId}的上限为{Percent / 100f:F1}% + {Offset}";
	}
}
