using System;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using CSharpScript.Game.NewWorld.Vehicle.Motorcycle;

namespace CSharpScript.Game.NewWorld.SceneItem.Util;

public class SceneItemHitUtils
{
	private const int DROP_ATTACK_VALID_RANGE = 28900;

	private const int GUNDAM_BOSS_TEMPLATE_ID = 672000001;

	public static bool CheckHitDataMatchBulletType(IHitBulletType matchedBullet, HitInformation hitData, Entity victim)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected I4, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		EHitBulletType type = matchedBullet.Type;
		return (int)type switch
		{
			0 => CheckHitDataMatchOnlyDropAttack(hitData, victim), 
			1 => CheckHitDataMatchCrystalAttack(hitData), 
			2 => CheckHitDataMatchPlayerAttack(hitData), 
			3 => CheckHitDataMatchFixedBulletId((IHitBulletTypeFixedBulletId)matchedBullet, hitData), 
			6 => CheckHitDataMatchMechaAttack(hitData), 
			_ => true, 
		};
	}

	public static bool CheckHitDataMatchOnlyDropAttack(HitInformation hitData, Entity victim)
	{
		if (Array.IndexOf(hitData.ReBulletData.Logic.PresentTagIds, GameplayTagDefine.EGameplayTagId["子弹.机关触发.下落攻击触发"]) < 0)
		{
			return false;
		}
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		BaseActorComponent component = victim.GetComponent<BaseActorComponent>();
		if (characterActorComponent == null || component == null)
		{
			return false;
		}
		if (Vector.DistSquared2D(component.ActorLocationProxy, characterActorComponent.ActorLocationProxy) > 28900.0)
		{
			return false;
		}
		return true;
	}

	public static bool CheckHitDataMatchCrystalAttack(HitInformation hitData)
	{
		if (Array.IndexOf(hitData.ReBulletData.Logic.PresentTagIds, GameplayTagDefine.EGameplayTagId["子弹.机关触发.鸣晶爆炸触发"]) < 0)
		{
			return false;
		}
		return true;
	}

	public static bool CheckHitDataMatchGundamBossOrPlayerAttack(HitInformation hitData)
	{
		Entity attacker = hitData.Attacker;
		if (attacker == null || !((ObjectBase)attacker).Valid)
		{
			return false;
		}
		CreatureDataComponent component = hitData.Attacker.GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return false;
		}
		if (component.GetTemplateId() != 672000001)
		{
			return CheckHitDataMatchPlayerAttack(hitData);
		}
		return true;
	}

	public static bool CheckHitDataMatchMechaAttack(HitInformation hitData)
	{
		Entity attacker = hitData.Attacker;
		if (attacker == null || !((ObjectBase)attacker).Valid)
		{
			return false;
		}
		return hitData.Attacker.GetComponent<CreatureDataComponent>()?.IsMecha() ?? false;
	}

	public static bool CheckHitDataMatchPlayerAttack(HitInformation hitData)
	{
		if (hitData.Attacker == null || !((ObjectBase)hitData.Attacker).Valid)
		{
			return false;
		}
		CreatureDataComponent component = hitData.Attacker.GetComponent<CreatureDataComponent>();
		if ((component != null && component.IsRole()) || (component != null && component.IsVision()))
		{
			return true;
		}
		WorldEntity? worldEntity = CreatureModel.Instance.GetEntity(component.GetSummonerId())?.Entity;
		CreatureDataComponent obj = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CreatureDataComponent>() : null);
		if (obj != null && obj.IsRole())
		{
			return true;
		}
		VehiclePerformComponent component2 = hitData.Attacker.GetComponent<VehiclePerformComponent>();
		if (component2 != null)
		{
			Entity? driver = component2.Driver;
			if (((driver == null) ? ((bool?)null) : driver.GetComponent<CreatureDataComponent>()?.IsRole()) == true)
			{
				return true;
			}
		}
		if (hitData.Attacker.GetComponent<MotorcycleConfigComponent>() != null)
		{
			return true;
		}
		FollowShooterComponent component3 = hitData.Attacker.GetComponent<FollowShooterComponent>();
		if (component3 != null && ((EntityComponent)component3).Valid)
		{
			return true;
		}
		return false;
	}

	public static bool CheckHitDataMatchFixedBulletId(IHitBulletTypeFixedBulletId matchedBullet, HitInformation hitData)
	{
		if (hitData.Attacker == null || !((ObjectBase)hitData.Attacker).Valid)
		{
			return false;
		}
		if (matchedBullet.BulletId == null || matchedBullet.BulletId.Count == 0 || matchedBullet.BulletId.Contains(hitData.BulletId))
		{
			return true;
		}
		if (matchedBullet.PlayerAttack == true && CheckHitDataMatchPlayerAttack(hitData))
		{
			return true;
		}
		return false;
	}
}
