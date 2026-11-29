public class CombatDataBuffAdded : CombatDataBase
{
	public readonly long BuffId;

	public CombatDataBuffAdded(int attackerId, long buffId, int targetId = 0)
		: base(attackerId, targetId)
	{
		BuffId = buffId;
	}

	public override string ParseToString()
	{
		string entityConfigName = CombatDataBase.GetEntityConfigName(AttackerId);
		string entityConfigName2 = CombatDataBase.GetEntityConfigName(TargetId);
		return StringUtils.Format("<Date>{0}</><Victim>{1}</>获得了<Atk>{2}</>添加的Buff<NumDmg>{3}</>", new string[4]
		{
			DateCreate,
			entityConfigName2 ?? "",
			entityConfigName ?? "",
			BuffId.ToString()
		});
	}
}
