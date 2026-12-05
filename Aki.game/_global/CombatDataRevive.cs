public class CombatDataRevive : CombatDataBase
{
	public CombatDataRevive(int attackerId)
		: base(attackerId)
	{
	}

	public override string ParseToString()
	{
		string entityConfigName = CombatDataBase.GetEntityConfigName(AttackerId);
		return StringUtils.Format("<Date>{0}</><Atk>{1}</>复活", new string[2]
		{
			DateCreate,
			entityConfigName ?? ""
		});
	}
}
