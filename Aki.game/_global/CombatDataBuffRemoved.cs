public class CombatDataBuffRemoved : CombatDataBase
{
	public readonly long BuffId;

	public CombatDataBuffRemoved(int attackerId, long buffId, int targetId = 0)
		: base(attackerId, targetId)
	{
		BuffId = buffId;
	}

	public override string ParseToString()
	{
		string entityConfigName = CombatDataBase.GetEntityConfigName(TargetId);
		return StringUtils.Format("<Date>{0}</><Victim>{1}</>失去了Buff<NumDmg>{2}</>", new string[3]
		{
			DateCreate,
			entityConfigName ?? "",
			BuffId.ToString()
		});
	}
}
