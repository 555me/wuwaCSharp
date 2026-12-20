using System;
using UnrealEngine;

public class BulletActionDestroyOnReachDest : BulletActionBase
{
	private const float REACH_RADIUS = 50f;

	private const float REACH_RADIUS_SQUARED = 2500f;

	public BulletActionDestroyOnReachDest(EBulletAction type)
		: base(type)
	{
	}

	protected override void OnTick(float delta)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		BulletInfo bulletInfo = BulletInfo;
		if (bulletInfo.NeedDestroy)
		{
			return;
		}
		Vector bulletSpeedDir = bulletInfo.MoveInfo.BulletSpeedDir;
		double num = bulletSpeedDir.SizeSquared();
		if (num <= 9.999999747378752E-05)
		{
			return;
		}
		Entity? target = bulletInfo.Target;
		Nullable targetLocation = BulletUtil.GetTargetLocation((target != null && ((ObjectBase)target).Valid) ? bulletInfo.TargetActorComp : null, bulletInfo.SkillBoneName.Value, bulletInfo);
		if (targetLocation.HasValue)
		{
			FVectorDouble value = targetLocation.Value;
			Vector actorLocation = bulletInfo.GetActorLocation();
			double num2 = value.X - actorLocation.X;
			double num3 = value.Y - actorLocation.Y;
			double num4 = value.Z - actorLocation.Z;
			double num5 = num2 * bulletSpeedDir.X + num3 * bulletSpeedDir.Y + num4 * bulletSpeedDir.Z;
			if (!(num5 <= 0.0) && !(num5 > num) && !(num2 * num2 + num3 * num3 + num4 * num4 - num5 * num5 / num > 2500.0))
			{
				bulletInfo.IsTimeNotEnough = true;
				Vector val = BulletPool.CreateVector();
				val.FromUeVector(ref value);
				bulletInfo.SetActorLocation(val);
				BulletPool.RecycleVector(val);
				BulletController.Instance.DestroyBullet(bulletInfo.BulletEntityId, summonChild: false);
			}
		}
	}
}
