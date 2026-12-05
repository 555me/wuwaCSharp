using System.Collections.Generic;
using UnrealEngine;

public class BulletLogicSuiGuang : BulletLogicController<LogicDataSuiGuang, object>
{
	private readonly LogicDataSuiGuang Parameter;

	private readonly BulletInfo BulletInfo;

	public BulletLogicSuiGuang(LogicDataSuiGuang bulletLogicBase, Entity bullet)
		: base(bulletLogicBase, bullet)
	{
		BulletInfo = Bullet.GetBulletInfo();
		Parameter = bulletLogicBase;
	}

	public override void BulletLogicAction(object? param = null)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		if (!(param is BulletHitActorData bulletHitActorData))
		{
			return;
		}
		if (Parameter.IncludeBullet)
		{
			if (bulletHitActorData.Entity is BulletEntity bulletEntity && bulletEntity.GetBulletInfo().HasTag(Parameter.NeedTag))
			{
				BuildBullet(Parameter.NewBulletId, ((ObjectBase)bulletEntity).Id);
			}
			return;
		}
		Entity? entity = bulletHitActorData.Entity;
		if (entity != null && entity.GetComponent<CreatureDataComponent>()?.IsRole() == true)
		{
			BaseTagComponent component = bulletHitActorData.Entity.GetComponent<BaseTagComponent>();
			if (component != null && component.HasTag(GameplayTagExtensions.TagId(Parameter.NeedTag)))
			{
				BuildBullet(Parameter.NewBulletId, ((ObjectBase)bulletHitActorData.Entity).Id);
			}
		}
	}

	private void BuildBullet(string bulletId, int victimId)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble actorTransform = ((Entity)Bullet).GetComponent<BulletActorComponent>().ActorTransform;
		HashSet<string> parentIds = BulletUtil.CollectParentsId(BulletInfo);
		BulletController.Instance.CreateBulletCustomTarget(Bullet.GetBulletInfo().BulletInitParams.Owner, bulletId, actorTransform, new BulletController.BulletCreateParams
		{
			SkillId = BulletInfo.BulletInitParams.SkillId,
			SkillContextId = BulletInfo.BulletInitParams.SkillContextId,
			ParentVictimId = victimId,
			ParentTargetId = ((ObjectBase)(BulletInfo.Target?)).Id,
			ParentId = ((ObjectBase)Bullet).Id,
			BattleContext = BulletInfo.BulletInitParams.BattleContext,
			ParentIds = parentIds
		}, BulletInfo.ContextId);
		BulletController.Instance.DestroyBullet(((ObjectBase)Bullet).Id, summonChild: false);
	}
}
