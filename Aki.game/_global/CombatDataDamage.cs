using Aki.Protocol;

public class CombatDataDamage : CombatDataBase
{
	public readonly long DamageId;

	public readonly int DamageValue;

	public readonly int SkillId;

	public CombatDataDamage(int attackerId, long damageId, int damageValue, int skillId, int targetId = 0)
		: base(attackerId, targetId)
	{
		DamageId = damageId;
		DamageValue = damageValue;
		SkillId = skillId;
	}

	public override string ParseToString()
	{
		string[] entityConfigNameAndSkillName = CombatDataBase.GetEntityConfigNameAndSkillName(AttackerId, DamageId, SkillId);
		string entityConfigName = CombatDataBase.GetEntityConfigName(TargetId);
		float currentValue = EntitySystem.Instance.Get(TargetId).GetComponent<BaseAttributeComponent>().GetCurrentValue((EAttributeType)3);
		return StringUtils.Format("<Date>[{0}]</><Atk>{1}</>施放了<Skill>{2}</>对<Victim>{3}</>造成<NumDmg>{4}</>点伤害<Change>{5}</>", new string[6]
		{
			DateCreate,
			entityConfigNameAndSkillName[0] ?? "",
			entityConfigNameAndSkillName[1] ?? "",
			entityConfigName ?? "",
			DamageValue.ToString(),
			(currentValue <= 0f) ? "(死亡)" : StringUtils.Format("({0}->{1})", new string[2]
			{
				((int)currentValue + DamageValue).ToString(),
				((int)currentValue).ToString()
			})
		});
	}
}
