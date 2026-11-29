using Aki.Protocol;

public class CombatDataHeal : CombatDataBase
{
	public readonly long HealId;

	public readonly int HealValue;

	public readonly int SkillId;

	public CombatDataHeal(int attackerId, long healId, int healValue, int skillId, int targetId = 0)
		: base(attackerId, targetId)
	{
		HealId = healId;
		HealValue = healValue;
		SkillId = skillId;
	}

	public override string ParseToString()
	{
		string[] entityConfigNameAndSkillName = CombatDataBase.GetEntityConfigNameAndSkillName(AttackerId, HealId, SkillId);
		string entityConfigName = CombatDataBase.GetEntityConfigName(TargetId);
		BaseAttributeComponent component = EntitySystem.Instance.Get(TargetId).GetComponent<BaseAttributeComponent>();
		float currentValue = component.GetCurrentValue((EAttributeType)3);
		float currentValue2 = component.GetCurrentValue((EAttributeType)2);
		return StringUtils.Format("<Date>[{0}]</><Atk>{1}</>施放了<Skill>{2}</>使<Victim>{3}</>恢复<NumDmg>{4}</>点生命<Change>{5}</>", new string[6]
		{
			DateCreate,
			entityConfigNameAndSkillName[0] ?? "",
			entityConfigNameAndSkillName[1] ?? "",
			entityConfigName ?? "",
			HealValue.ToString(),
			(currentValue == currentValue2) ? "(满血)" : StringUtils.Format("({0}->{1})", new string[2]
			{
				((int)currentValue).ToString(),
				((int)currentValue - HealValue).ToString()
			})
		});
	}
}
