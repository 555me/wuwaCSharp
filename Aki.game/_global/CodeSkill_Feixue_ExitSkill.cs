using System.Runtime.CompilerServices;
using UnrealEngine;

public class CodeSkill_Feixue_ExitSkill : CodeSkillBase
{
	private const long EXIT_SKILL_BUFF_ID = 2002204701L;

	public CodeSkill_Feixue_ExitSkill(SpecialSkillBase specialSkill)
		: base(specialSkill)
	{
	}

	public override void OnBegin(Skill skill)
	{
		AddExitSkillBuff(skill);
		EndSelf(skill);
	}

	private void AddExitSkillBuff(Skill skill)
	{
		Entity? obj = (Entity.GetComponent<RoleQteComponent>()?.GoBattleActor)?.GetEntityNoBlueprint();
		CharacterBuffComponent characterBuffComponent = ((obj != null) ? obj.GetComponent<CharacterBuffComponent>() : null);
		if (characterBuffComponent != null)
		{
			long? num = Entity.GetComponent<CreatureDataComponent>()?.GetCreatureDataId();
			if (num.HasValue)
			{
				string value = skill.SkillId.ToString();
				long buffId = 2002204701L;
				AddBuffParam addBuffParam = new AddBuffParam
				{
					InstigatorId = num.Value
				};
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 2);
				defaultInterpolatedStringHandler.AppendLiteral("技能");
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendLiteral("GA");
				UClass? abilityClass = skill.AbilityClass;
				defaultInterpolatedStringHandler.AppendFormatted((abilityClass != null) ? ((UnrealUObject)abilityClass).GetName() : null);
				defaultInterpolatedStringHandler.AppendLiteral("的buff添加");
				addBuffParam.Reason = defaultInterpolatedStringHandler.ToStringAndClear();
				addBuffParam.PreMessageId = skill.CombatMessageId;
				addBuffParam.OuterStackCount = 1;
				characterBuffComponent.AddBuff(buffId, addBuffParam);
			}
		}
	}
}
