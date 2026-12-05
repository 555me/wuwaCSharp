public class CombatDataKilled : CombatDataBase
{
	public CombatDataKilled(int attackerId, int targetId)
		: base(attackerId, targetId)
	{
	}

	public override string ParseToString()
	{
		string entityConfigName = CombatDataBase.GetEntityConfigName(AttackerId);
		string entityConfigName2 = CombatDataBase.GetEntityConfigName(TargetId);
		return StringUtils.Format("<Date>{0}</><Atk>{1}</>消灭了<Victim>{2}</>!", new string[3]
		{
			DateCreate,
			entityConfigName ?? "",
			entityConfigName2 ?? ""
		});
	}
}
