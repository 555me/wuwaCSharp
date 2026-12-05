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
		BaseFrozenComponent obj = ((attacker != null) ? attacker.GetComponent<BaseFrozenComponent>() : null);
		if (obj != null && obj.IsFrozen())
		{
			BulletController.Instance.DestroyBullet(bulletInfo.BulletEntityId, summonChild: false);
		}
	}
}
