public abstract class PassiveEffects : BuffEffect, IBuffTrigger
{
	public EBuffTriggerType EventType;

	public EPassiveEffectTargetType TargetType;

	public new int ActiveHandleId => base.ActiveHandleId;

	public new BaseBuffComponent? InstigatorBuffComponent => base.InstigatorBuffComponent;

	public override void OnCreated()
	{
		(OwnerBuffComponent as BaseBuffComponent)?.AddTrigger(ActiveHandleId, EventType, this);
	}

	public override void OnRemoved(bool bPremature)
	{
		OwnerBuffComponent?.RemoveTrigger(ActiveHandleId, EventType);
	}

	protected override bool CheckExecutable()
	{
		return OwnerBuffComponent?.HasBuffAuthority() ?? false;
	}

	protected IBuffComponent? GetEffectTarget()
	{
		return GetTargetByType(TargetType);
	}

	protected IBuffComponent? GetTargetByType(EPassiveEffectTargetType targetType)
	{
		return targetType switch
		{
			EPassiveEffectTargetType.ForSelf => OwnerBuffComponent, 
			EPassiveEffectTargetType.ForTarget => OpponentBuffComponent, 
			EPassiveEffectTargetType.ForBuffInstigator => InstigatorBuffComponent, 
			EPassiveEffectTargetType.ForBuffHolderTarget => GetBuffHolderSkillTarget(), 
			_ => null, 
		};
	}

	protected IBuffComponent? GetBuffHolderSkillTarget()
	{
		IBuffComponent? ownerBuffComponent = OwnerBuffComponent;
		object obj;
		if (ownerBuffComponent == null)
		{
			obj = null;
		}
		else
		{
			Entity? entity = ownerBuffComponent.GetEntity();
			obj = ((entity == null) ? null : entity.CheckGetComponent<CharacterSkillComponent>()?.SkillTarget);
		}
		EntityHandle entityHandle = (EntityHandle)obj;
		if (entityHandle == null)
		{
			return OwnerBuffComponent;
		}
		WorldEntity? entity2 = entityHandle.Entity;
		if (entity2 == null)
		{
			return null;
		}
		return ((Entity)entity2).CheckGetComponent<BaseBuffComponent>();
	}

	protected string GetDebugTriggerString()
	{
		return string.Empty;
	}

	protected PassiveEffects(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}

	public bool TryExecute(Partial_RequirementPayload payload, IBuffComponent opponentBuffComp)
	{
		return base.TryExecute(payload, opponentBuffComp);
	}
}
