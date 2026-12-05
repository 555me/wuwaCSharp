public class BulletLogicAddBuff : BulletLogicController<LogicDataAddBuff, object>
{
	private readonly LogicDataAddBuff? Config;

	public BulletLogicAddBuff(LogicDataAddBuff logicData, Entity bulletEntity)
		: base(logicData, bulletEntity)
	{
		Config = logicData;
	}

	public override void BulletLogicAction(object? param = null)
	{
		if (Config != null)
		{
			BulletInfo bulletInfo = Bullet.GetBulletInfo();
			BaseBuffComponent attackerBuffComp = bulletInfo.AttackerBuffComp;
			attackerBuffComp?.AddBuff(Config.BuffId, new AddBuffParam
			{
				InstigatorId = attackerBuffComp.CreatureDataId,
				Level = bulletInfo.SkillLevel,
				PreMessageId = bulletInfo.ContextId,
				Reason = "子弹" + bulletInfo.BulletDataMain?.BulletRowName + "GB添加buff",
				BulletMessageId = bulletInfo.ContextId
			});
		}
	}
}
