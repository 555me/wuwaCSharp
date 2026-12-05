public class BulletLogicDestroyOtherBullet : BulletLogicController<LogicDataDestroyOtherBullet, Entity>
{
	public BulletLogicDestroyOtherBullet(LogicDataDestroyOtherBullet data, Entity bullet)
		: base(data, bullet)
	{
	}

	public override void OnInit()
	{
		Bullet.GetBulletInfo().BulletDataMain.Execution.SupportCamp.Add(LogicController.Camp);
	}

	public override void BulletLogicAction(Entity? otherBullet)
	{
		BulletInfo bulletInfo = (otherBullet as BulletEntity).GetBulletInfo();
		string bulletId = LogicController.BulletId;
		if (StringUtils.IsEmpty(bulletId) || !(bulletId != bulletInfo.BulletRowName))
		{
			BulletController.Instance.DestroyBullet(((ObjectBase)otherBullet).Id, LogicController.SummonChildBullet);
		}
	}
}
