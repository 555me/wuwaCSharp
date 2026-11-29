public class BulletActionUpdateKfc : BulletActionBase
{
	public BulletActionUpdateKfc(EBulletAction type)
		: base(type)
	{
	}

	protected override void OnExecute()
	{
		BulletInfo.KuroFastCollisionInfo?.SetWorldBulletComponentEnable(CheckBulletNeedHitCurFrame());
	}

	protected override void OnTick(float delta)
	{
		BulletInfo?.KuroFastCollisionInfo?.SetWorldBulletComponentEnable(CheckBulletNeedHitCurFrame());
	}

	private bool CheckBulletNeedHitCurFrame()
	{
		BulletInfo bulletInfo = BulletInfo;
		BulletCollisionInfo collisionInfo = bulletInfo.CollisionInfo;
		if (!collisionInfo.IsProcessOpen)
		{
			return false;
		}
		if (collisionInfo.ActiveLengthMs > 0f && bulletInfo.LiveTime - collisionInfo.ActiveDelayMs > collisionInfo.ActiveLengthMs)
		{
			return false;
		}
		return true;
	}
}
