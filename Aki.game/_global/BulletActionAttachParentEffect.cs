using CSharpScript.Game.Effect;
using UnrealEngine;

public class BulletActionAttachParentEffect : BulletActionBase
{
	public BulletActionAttachParentEffect(EBulletAction type)
		: base(type)
	{
	}

	protected override void OnTick(float delta)
	{
		BulletInfo bulletInfo = BulletInfo;
		if (!bulletInfo.NeedDestroy)
		{
			AActor sureEffectActor = EffectSystem.Instance.GetSureEffectActor(bulletInfo.ParentEffect);
			if (sureEffectActor != null)
			{
				BulletUtil.AttachParentEffectSkeleton(bulletInfo, sureEffectActor, bulletInfo.ParentEffect);
				IsFinish = true;
			}
		}
	}
}
