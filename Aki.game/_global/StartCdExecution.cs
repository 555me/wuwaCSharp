using System;
using System.Collections.Generic;

public class StartCdExecution : PeriodExecution
{
	private int[]? SkillIds;

	private float[]? SkillCds;

	public StartCdExecution(RequireAndLimits requireAndLimits)
		: base(requireAndLimits)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ != null && extraEffectParameters_.Length >= 2 && !string.IsNullOrEmpty(extraEffectParameters_[0]) && !string.IsNullOrEmpty(extraEffectParameters_[1]))
		{
			string[] array = extraEffectParameters_[0].Split('#');
			string[] array2 = extraEffectParameters_[1].Split('#');
			if (array.Length != array2.Length)
			{
				CombatLog.Instance.Error(CombatLog.EDebugModule.Buff, null, "Buff额外效果122指定技能进入CD 技能Id数量和CD数量不匹配", ("buffId", (object)BuffId));
			}
			int num = Math.Min(array.Length, array2.Length);
			SkillIds = new int[num];
			SkillCds = new float[num];
			for (int i = 0; i < num; i++)
			{
				SkillIds[i] = int.Parse(array[i]);
				SkillCds[i] = float.Parse(array2[i]);
			}
		}
		else
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Buff, null, "Buff额外效果122指定技能进入CD参数不足", ("buffId", (object)BuffId));
			SkillIds = Array.Empty<int>();
			SkillCds = Array.Empty<float>();
		}
	}

	public override object? OnExecute(params object[] args)
	{
		foreach (CharacterSkillCdComponent item in ExactOwnerEntity.GetComponent<BaseBuffComponent>()?.GetTargetComponents<CharacterSkillCdComponent>(EComponent.CharacterSkillCdComponent) ?? new List<CharacterSkillCdComponent>())
		{
			if (item != null)
			{
				int num = SkillIds.Length;
				for (int i = 0; i < num; i++)
				{
					item.StartTargetCd(SkillIds[i], SkillCds[i]);
				}
			}
		}
		return null;
	}
}
