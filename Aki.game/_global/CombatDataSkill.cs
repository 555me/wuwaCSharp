public class CombatDataSkill : CombatDataBase
{
	public readonly int SkillId;

	public CombatDataSkill(int attackerId, int skillId, int targetId = 0)
		: base(attackerId, targetId)
	{
		SkillId = skillId;
	}

	public override string ParseToString()
	{
		string entityConfigName = CombatDataBase.GetEntityConfigName(AttackerId);
		string skillConfigName = CombatDataBase.GetSkillConfigName(AttackerId, SkillId);
		return StringUtils.Format("<Date>[{0}]</><Atk>{1}</>施放了技能<Skill>{2}</>。", new string[3]
		{
			DateCreate,
			entityConfigName ?? "",
			skillConfigName ?? ""
		});
	}
}
