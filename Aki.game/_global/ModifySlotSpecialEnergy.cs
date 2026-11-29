using System;

public class ModifySlotSpecialEnergy(RequireAndLimits requireAndLimits) : PeriodExecution(requireAndLimits)
{
	private int[] NumberParams = Array.Empty<int>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null)
		{
			NumberParams = Array.Empty<int>();
			return;
		}
		NumberParams = new int[extraEffectParameters_.Length];
		for (int i = 0; i < extraEffectParameters_.Length; i++)
		{
			NumberParams[i] = int.Parse(extraEffectParameters_[i]);
		}
	}

	public override object? OnExecute(params object[] args)
	{
		if (OwnerEntity != null)
		{
			int num = ((NumberParams.Length != 0) ? NumberParams[0] : (-1));
			if (num <= -1 || num >= 1)
			{
				return null;
			}
			if (OwnerEntity.GetComponent<CharacterSpecialSkillComponent>()?.SpecialSkill is SpecialSkillBuling specialSkillBuling)
			{
				specialSkillBuling.ModifySlotSpecialEnergy(NumberParams);
			}
		}
		return null;
	}

	public override string GetDebugEffectString()
	{
		return $"buff{BuffId} 修改槽位型特殊能量 {string.Join(",", NumberParams)}";
	}
}
