using System;
using System.Collections.Generic;

public class CdReduceExecution : PeriodExecution
{
	private long[]? SkillIds;

	private ESkillCdReduceType CdResetType;

	private float[]? DecreaseRatio;

	private float[]? DecreaseMagnitude;

	public CdReduceExecution(RequireAndLimits requireAndLimits)
		: base(requireAndLimits)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null || extraEffectParameters_.Length == 0)
		{
			SkillIds = Array.Empty<long>();
			CdResetType = ESkillCdReduceType.SpecifiedSkillId;
			DecreaseRatio = parameters.ExtraEffectGrowParameters1;
			DecreaseMagnitude = parameters.ExtraEffectGrowParameters2;
			return;
		}
		if (!string.IsNullOrEmpty(extraEffectParameters_[0]))
		{
			string[] array = extraEffectParameters_[0].Split('#');
			SkillIds = new long[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				SkillIds[i] = long.Parse(array[i]);
			}
		}
		else
		{
			SkillIds = Array.Empty<long>();
		}
		string s = ((extraEffectParameters_.Length > 1 && !string.IsNullOrEmpty(extraEffectParameters_[1])) ? extraEffectParameters_[1] : 0.ToString());
		CdResetType = (ESkillCdReduceType)int.Parse(s);
		DecreaseRatio = parameters.ExtraEffectGrowParameters1;
		DecreaseMagnitude = parameters.ExtraEffectGrowParameters2;
	}

	public override object? OnExecute(params object[] args)
	{
		List<CharacterSkillCdComponent> obj = ExactOwnerEntity.GetComponent<BaseBuffComponent>()?.GetTargetComponents<CharacterSkillCdComponent>(EComponent.CharacterSkillCdComponent) ?? new List<CharacterSkillCdComponent>();
		float num = AbilityUtils.GetLevelValue(DecreaseRatio, Level, 0f) * 0.0001f;
		float levelValue = AbilityUtils.GetLevelValue(DecreaseMagnitude, Level, 0f);
		foreach (CharacterSkillCdComponent item in obj)
		{
			if (item == null)
			{
				continue;
			}
			switch (CdResetType)
			{
			case ESkillCdReduceType.SpecifiedSkillId:
				item.ModifyCdTime(SkillIds ?? Array.Empty<long>(), 0f - levelValue, 0f - num);
				break;
			case ESkillCdReduceType.SpecifiedSkillGenre:
				item.ModifyCdTimeBySkillGenres(Array.ConvertAll(SkillIds ?? Array.Empty<long>(), (long id) => (int)id), 0f - levelValue, 0f - num);
				break;
			}
		}
		return null;
	}
}
