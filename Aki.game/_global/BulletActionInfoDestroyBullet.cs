public class BulletActionInfoDestroyBullet : BulletActionInfoBase
{
	public bool SummonChild;

	public bool DestroyEffectImmediately;

	public EBulletDestroyReason? DestroyReason;

	public BulletActionInfoDestroyBullet(EBulletAction type)
		: base(type)
	{
	}

	public override void Clear()
	{
		SummonChild = false;
		DestroyEffectImmediately = false;
		DestroyReason = null;
	}
}
