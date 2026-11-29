using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;

public class HitInformation
{
	public readonly Vector HitPosition = Vector.Create();

	public readonly Rotator HitEffectRotation = Rotator.Create();

	public Entity? Target;

	public Nullable HitPart;

	public long BulletId;

	public string BulletRowName;

	public int SkillLevel;

	public Entity Attacker;

	public bool IsShaking;

	public SHitEffect? HitEffect;

	public BulletDataMain ReBulletData;

	public BulletLogicType_C? BulletDataPreset;

	public int BulletEntityId;

	public int CalculateType = -1;

	public long DamageId;

	public Entity? DirectTarget;

	public bool ShouldOptimize;

	public bool IsAddEnergy;

	public HitInformation(Entity attacker, Entity? target, SHitEffect? hitEffect, long bulletId, Nullable hitEffectRotation, bool isShaking, Nullable hitPart, IVector? hitPosition, int skillLevel, BulletDataMain reBulletData, string bulletRowName, long damageId, BulletLogicType_C? bulletDataPreset, int bulletEntityId, int calculateType, bool ShouldOptimize)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (hitPosition != null)
		{
			HitPosition.FromUeVector(hitPosition);
		}
		else
		{
			HitPosition.Reset();
		}
		if (hitEffectRotation.HasValue)
		{
			Rotator hitEffectRotation2 = HitEffectRotation;
			FRotator value = hitEffectRotation.Value;
			hitEffectRotation2.FromUeRotator(ref value);
		}
		else
		{
			HitEffectRotation.Reset();
		}
		Target = target;
		HitPart = hitPart;
		BulletId = bulletId;
		SkillLevel = skillLevel;
		Attacker = attacker;
		IsShaking = isShaking;
		HitEffect = hitEffect;
		ReBulletData = reBulletData;
		BulletDataPreset = bulletDataPreset;
		BulletEntityId = bulletEntityId;
		BulletRowName = bulletRowName;
		CalculateType = calculateType;
		DamageId = damageId;
		DirectTarget = target;
		this.ShouldOptimize = ShouldOptimize;
		IsAddEnergy = false;
	}

	public static HitInformation FromUeHitInformation(SHitInformation hitInfo)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		return new HitInformation(CharacterController.Instance.GetEntityByUeTsBaseCharacter(hitInfo.攻击者), CharacterController.Instance.GetEntityByUeTsBaseCharacter(hitInfo.受击者), hitInfo.被击效果, hitInfo.子弹ID, hitInfo.受击特效旋转, hitInfo.是否震动, hitInfo.受击部位, (IVector?)(object)hitInfo.受击位置, hitInfo.技能等级, new BulletDataMain(hitInfo.重构子弹数据, ""), hitInfo.子弹表ID, hitInfo.伤害ID, hitInfo.子弹逻辑预设, hitInfo.子弹ID, hitInfo.伤害类型, ShouldOptimize: false);
	}

	public SHitInformation ToUeHitInformation()
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		SHitEffect 被击效果 = HitEffect ?? new SHitEffect();
		int 子弹ID = (int)((BulletId >= int.MinValue && BulletId <= int.MaxValue) ? BulletId : int.MinValue);
		return new SHitInformation
		{
			攻击者 = CharacterController.Instance.GetUeTsBaseCharacterByEntity(Attacker),
			受击者 = CharacterController.Instance.GetUeTsBaseCharacterByEntity(Target),
			被击效果 = 被击效果,
			子弹ID = 子弹ID,
			受击特效位置 = HitPosition.ToUeVectorOld(),
			受击特效旋转 = HitEffectRotation.ToUeRotator(),
			是否震动 = IsShaking,
			受击部位 = HitPart.Value,
			受击位置 = HitPosition.ToUeVectorOld(),
			技能等级 = SkillLevel,
			重构子弹数据 = ReBulletData.Data,
			子弹逻辑预设 = BulletDataPreset,
			子弹表ID = BulletRowName,
			伤害类型 = CalculateType,
			伤害ID = DamageId
		};
	}
}
