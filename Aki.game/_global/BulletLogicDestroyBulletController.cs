using System.Collections.Generic;
using AkiClient.Game.Aki.Core.Fight;

public class BulletLogicDestroyBulletController : BulletLogicController<LogicDataDestroyBullet, object>
{
	private const string NONE_STRING = "None";

	private readonly LogicDataDestroyBullet Parameter;

	public BulletLogicDestroyBulletController(LogicDataDestroyBullet bulletLogicBase, Entity bullet)
		: base(bulletLogicBase, bullet)
	{
		Parameter = bulletLogicBase;
	}

	public override void BulletLogicAction(object? param = null)
	{
		if (Parameter.DestroyBulletRowName == "None")
		{
			return;
		}
		Entity victim = null;
		if (param is BulletHitActorData bulletHitActorData)
		{
			victim = bulletHitActorData.Entity;
		}
		IReadOnlyCollection<BulletEntity> bulletSetByAttacker = BulletModel.Instance.GetBulletSetByAttacker(((ObjectBase)GetBulletCharacterEntity(Parameter.BulletOwner, victim)).Id);
		if (bulletSetByAttacker == null)
		{
			return;
		}
		foreach (BulletEntity item in bulletSetByAttacker)
		{
			BulletInfo bulletInfo = item.GetBulletInfo();
			if (bulletInfo.BulletRowName == Parameter.DestroyBulletRowName)
			{
				BulletController.Instance.DestroyBullet(bulletInfo.BulletEntityId, Parameter.SummonChildBullet);
			}
		}
	}

	private Entity GetBulletCharacterEntity(EBulletObject? bulletObject, Entity victim)
	{
		return bulletObject switch
		{
			EBulletObject.攻击者 => Bullet.GetBulletInfo().Attacker, 
			EBulletObject.受击者 => victim, 
			_ => Bullet.GetBulletInfo().Attacker, 
		};
	}
}
