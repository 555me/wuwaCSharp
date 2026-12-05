using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;

public class BulletLogicFreezeController : BulletLogicController<LogicDataFreeze, object>
{
	private readonly LogicDataFreeze Parameter;

	private readonly BulletInfo BulletInfo;

	public BulletLogicFreezeController(LogicDataFreeze bulletLogicBase, Entity bullet)
		: base(bulletLogicBase, bullet)
	{
		BulletInfo = Bullet.GetBulletInfo();
		Parameter = bulletLogicBase;
	}

	public override void BulletLogicAction(object? param = null)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		Entity victim = null;
		if (param is BulletHitActorData bulletHitActorData)
		{
			victim = bulletHitActorData.Entity;
		}
		Entity bulletCharacterEntity = GetBulletCharacterEntity(Parameter.Target, victim);
		int num = Parameter.Tags.GameplayTags.Num();
		if (bulletCharacterEntity == null && num > 0)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			if (!bulletCharacterEntity.GetComponent<BaseTagComponent>().HasTag(GameplayTagExtensions.TagId(Parameter.Tags.GameplayTags.Get(i))))
			{
				return;
			}
		}
		BulletUtil.FrozenBulletTime(BulletInfo, Parameter.FreezeTime);
	}

	private Entity GetBulletCharacterEntity(EBulletObject? bulletObject, Entity victim)
	{
		return bulletObject switch
		{
			EBulletObject.攻击者 => BulletInfo.Attacker, 
			EBulletObject.受击者 => victim, 
			_ => BulletInfo.Attacker, 
		};
	}
}
