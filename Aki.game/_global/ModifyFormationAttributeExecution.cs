public class ModifyFormationAttributeExecution : PeriodExecution
{
	public int AttributeId;

	public float Rate;

	public float Value;

	public bool Overlay;

	public ModifyFormationAttributeExecution(RequireAndLimits requireAndLimits)
		: base(requireAndLimits)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		AttributeId = ((extraEffectParameters_ != null && extraEffectParameters_.Length != 0) ? int.Parse(extraEffectParameters_[0]) : 0);
		Rate = AbilityUtils.GetLevelValue(parameters.ExtraEffectGrowParameters1, Level, 0f) * 0.0001f;
		Value = AbilityUtils.GetLevelValue(parameters.ExtraEffectGrowParameters2, Level, 0f);
		Overlay = extraEffectParameters_ != null && extraEffectParameters_.Length > 1 && int.Parse(extraEffectParameters_[1]) == 1;
	}

	public override object? OnExecute(params object[] args)
	{
		EFormationAttributeId attributeId = (EFormationAttributeId)AttributeId;
		float max = FormationAttributeController.Instance.GetMax(attributeId);
		if (Overlay)
		{
			FormationAttributeController.Instance.SetValue(attributeId, max * Rate + Value);
		}
		else
		{
			FormationAttributeController.Instance.AddValue(attributeId, max * Rate + Value);
		}
		return null;
	}
}
