public class ModifyPassiveSkillProbability(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	public int PassiveSkillId;

	public EPassiveProbabilityModifyType ModifyType = EPassiveProbabilityModifyType.Add;

	public float Probability;

	private float[]? ProbabilityValues;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		PassiveSkillId = int.Parse(extraEffectParameters_[0]);
		ModifyType = (EPassiveProbabilityModifyType)int.Parse(extraEffectParameters_[1]);
		ProbabilityValues = parameters.ExtraEffectGrowParameters1;
	}

	public override void OnCreated()
	{
		Probability = AbilityUtils.GetLevelValue(ProbabilityValues, Level, 0f);
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnRemoved(bool bPremature)
	{
	}

	public override string GetDebugEffectString()
	{
		string value = ((PassiveSkillId == 0) ? "(全部)" : $"{PassiveSkillId}");
		string value2 = ((ModifyType == EPassiveProbabilityModifyType.Add) ? "+" : "*");
		return $"修改被动技能{value}概率：{value2}{Probability}/10000";
	}

	public static float CalculateFinalProbability(float baseProbability, long skillId, ExtraEffectManager? buffEffectManager)
	{
		if (buffEffectManager == null)
		{
			return baseProbability;
		}
		float num = 0f;
		float num2 = 0f;
		foreach (ModifyPassiveSkillProbability item in buffEffectManager.FilterById<ModifyPassiveSkillProbability>(EExtraEffectId.ModifyPassiveSkillProbability))
		{
			if (item.PassiveSkillId == 0 || item.PassiveSkillId == skillId)
			{
				if (item.ModifyType == EPassiveProbabilityModifyType.Add)
				{
					num += item.Probability;
				}
				else if (item.ModifyType == EPassiveProbabilityModifyType.Mul)
				{
					num2 += item.Probability;
				}
			}
		}
		return (baseProbability * (10000f + num2) + num) * 0.0001f;
	}
}
