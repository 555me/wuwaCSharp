public class ModifyFormationAttributeMax(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	protected EFormationAttributeId AttributeId = (EFormationAttributeId)(-1);

	protected float Offset;

	protected float Percent;

	protected string? ModifierKey;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ != null && extraEffectParameters_.Length != 0)
		{
			AttributeId = (EFormationAttributeId)int.Parse(extraEffectParameters_[0]);
			Percent = AbilityUtils.GetLevelValue(parameters.ExtraEffectGrowParameters1, Level, 0f);
			Offset = AbilityUtils.GetLevelValue(parameters.ExtraEffectGrowParameters2, Level, 0f);
			ModifierKey = $"buff{ActiveHandleId}";
		}
	}

	public override void OnCreated()
	{
		if (AttributeId != (EFormationAttributeId)(-1))
		{
			IBuffComponent? ownerBuffComponent = OwnerBuffComponent;
			if (ownerBuffComponent != null && ownerBuffComponent.HasBuffAuthority())
			{
				FormationAttributeController.Instance.AddMaxModifier(ModifierKey, AttributeId, Percent, Offset);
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
				FormationAttributeController.Instance.RemoveMaxModifier(ModifierKey, AttributeId);
			}
		}
	}
}
