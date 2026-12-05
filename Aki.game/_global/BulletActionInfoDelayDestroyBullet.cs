public class BulletActionInfoDelayDestroyBullet : BulletActionInfoBase
{
	public float DelayTime;

	public bool SummonChild;

	public bool IgnoreBulletActorTimeScale;

	public BulletActionInfoDelayDestroyBullet(EBulletAction type)
		: base(type)
	{
	}

	public override void Clear()
	{
		DelayTime = 0f;
		SummonChild = false;
		IgnoreBulletActorTimeScale = false;
	}
}
