public class FormationLockLowerBound(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	protected EFormationAttributeId AttributeId = (EFormationAttributeId)(-1);

	protected float Offset;

	protected float Percent;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ != null && extraEffectParameters_.Length != 0)
		{
			AttributeId = (EFormationAttributeId)int.Parse(extraEffectParameters_[0]);
			Percent = AbilityUtils.GetLevelValue(parameters.ExtraEffectGrowParameters1, Level, 0f);
			Offset = AbilityUtils.GetLevelValue(parameters.ExtraEffectGrowParameters2, Level, 0f);
			if (extraEffectParameters_.Length > 2 && !string.IsNullOrEmpty(extraEffectParameters_[2]))
			{
				Percent = float.Parse(extraEffectParameters_[2]);
			}
		}
	}

	public override void OnCreated()
	{
		if (AttributeId != (EFormationAttributeId)(-1))
		{
			IBuffComponent? ownerBuffComponent = OwnerBuffComponent;
			if (ownerBuffComponent != null && ownerBuffComponent.HasBuffAuthority())
			{
				FormationAttributeController.Instance.AddBoundsLocker(AttributeId, new BoundsLocker
				{
					LockUpperBounds = false,
					LockLowerBounds = true,
					UpperPercent = 0f,
					UpperOffset = 0f,
					LowerPercent = Percent,
					LowerOffset = Offset
				}, ActiveHandleId);
			}
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnRemoved(bool bPremature)
	{
		if (AttributeId != (EFormationAttributeId)(-1))
		{
			IBuffComponent? ownerBuffComponent = OwnerBuffComponent;
			if (ownerBuffComponent != null && ownerBuffComponent.HasBuffAuthority())
			{
				FormationAttributeController.Instance.RemoveBoundsLocker(AttributeId, ActiveHandleId);
			}
		}
	}
}
