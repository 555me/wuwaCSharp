using System.Runtime.CompilerServices;
using UnrealEngine;

public class CodeSkill_Feixue_Burst02Alter : CodeSkillBase
{
	private const long STACK_BUFF_ID = 1108101301L;

	private const long CLEAR_STACK_BUFF_ID = 1108101302L;

	private const long FULL_STACK_DAMAGE_BUFF_ID = 1108101304L;

	private const int BURST_MONTAGE_INDEX = 0;

	private const int FULL_STACK_COUNT = 3;

	public CodeSkill_Feixue_Burst02Alter(SpecialSkillBase specialSkill)
		: base(specialSkill)
	{
	}

	public override void OnBegin(Skill skill)
	{
		if ((Entity.GetComponent<BaseBuffComponent>()?.GetBuffTotalStackById(1108101301L) ?? 0) >= 3)
		{
			AddBuff(skill, 1108101302L);
			AddBuff(skill, 1108101304L, 3);
		}
		PlayBurstMontage(skill);
	}

	private void AddBuff(Skill skill, long buffId, int stackCount = 1)
	{
		CharacterBuffComponent component = Entity.GetComponent<CharacterBuffComponent>();
		long? num = Entity.GetComponent<CreatureDataComponent>()?.GetCreatureDataId();
		if (component != null && num.HasValue && num != 0)
		{
			AddBuffParam addBuffParam = new AddBuffParam
			{
				InstigatorId = num.Value,
				OuterStackCount = stackCount,
				PreMessageId = skill.CombatMessageId
			};
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 2);
			defaultInterpolatedStringHandler.AppendLiteral("技能");
			defaultInterpolatedStringHandler.AppendFormatted(skill.SkillId);
			defaultInterpolatedStringHandler.AppendLiteral("GA");
			UClass? abilityClass = skill.AbilityClass;
			defaultInterpolatedStringHandler.AppendFormatted((abilityClass != null) ? ((UnrealUObject)abilityClass).GetName() : null);
			defaultInterpolatedStringHandler.AppendLiteral("的buff添加");
			addBuffParam.Reason = defaultInterpolatedStringHandler.ToStringAndClear();
			component.AddBuff(buffId, addBuffParam);
		}
	}

	private void PlayBurstMontage(Skill skill)
	{
		if (!SkillComp.PlaySkillMontage(0, "", 0f, (bool isInterrupted) =>
		{
			EndSelf(skill);
		}, (bool isInterrupted) =>
		{
			EndSelf(skill);
		}))
		{
			EndSelf(skill);
		}
	}
}
