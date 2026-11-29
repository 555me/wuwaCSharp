public class BulletActionUpdateAttackerFrozen : BulletActionBase
{
	public BulletActionUpdateAttackerFrozen(EBulletAction type)
		: base(type)
	{
	}

	protected override void OnTick(float delta)
	{
		BulletInfo bulletInfo = BulletInfo;
		Entity? attacker = bulletInfo.Attacker;
		if (((attacker != null) ? attacker.GetComponent<BaseFrozenComponent>() : null).IsFrozen())
		{
			BulletController.Instance.DestroyBullet(bulletInfo.BulletEntityId, summonChild: false);
		}
	}
}
