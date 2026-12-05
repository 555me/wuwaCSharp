using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Module.CombatMessage;
using Google.Protobuf;
using UnrealEngine;

public class BaseHitComponent : EntityComponent
{
	protected void HitRequest(BulletEntity bulletEntity, long attackerCreatureDataId, HitInformation hitData, int beHitAnim = 0, bool enterFk = false, bool isHitWeakness = false, ECounterAttackType counterAttackType = ECounterAttackType.None, Nullable victimRotation = null, bool isChangeVictimRotation = false, int? fightState = null, Action<HitResponse>? callback = null)
	{
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		HitInformation val = HitInformation.Create();
		long creatureDataId = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetCreatureDataId();
		val.Id = attackerCreatureDataId;
		val.TargetId = MathUtils.Instance.NumberToLong(creatureDataId);
		val.BulletId = MathUtils.Instance.NumberToLong(hitData.BulletId);
		Vector hitPosition = hitData.HitPosition;
		val.HitEffectPos = Vector.Create();
		val.HitEffectPos.X = (float)hitPosition.X;
		val.HitEffectPos.Y = (float)hitPosition.Y;
		val.HitEffectPos.Z = (float)hitPosition.Z;
		val.HitEffectRotate = Rotator.Create();
		val.HitEffectRotate.Pitch = hitData.HitEffectRotation.Pitch;
		val.HitEffectRotate.Yaw = hitData.HitEffectRotation.Yaw;
		val.HitEffectRotate.Roll = hitData.HitEffectRotation.Roll;
		val.HitPos = Vector.Create();
		val.HitPos.X = (float)hitPosition.X;
		val.HitPos.Y = (float)hitPosition.Y;
		val.HitPos.Z = (float)hitPosition.Z;
		val.BeHitAnim = beHitAnim;
		val.EnterFk = enterFk;
		val.IsHitWeakness = isHitWeakness;
		val.IsTriggerCounterattack = counterAttackType == ECounterAttackType.Normal;
		val.IsTriggerVisionCounterAttack = counterAttackType == ECounterAttackType.Vision;
		val.VictimRotation = Rotator.Create();
		val.VictimRotation.Pitch = victimRotation?.Pitch ?? 0f;
		val.VictimRotation.Roll = victimRotation?.Roll ?? 0f;
		val.VictimRotation.Yaw = victimRotation?.Yaw ?? 0f;
		bool hasBeHitData = (UnrealScriptStructProxy)(object)hitData.HitEffect != (UnrealScriptStructProxy)null;
		val.HasBeHitData = hasBeHitData;
		ref Nullable hitPart = ref hitData.HitPart;
		val.HitPart = (hitPart.HasValue ? ((object)hitPart.GetValueOrDefault()/*cast due to constrained. prefix*/).ToString() : null) ?? "";
		val.IsChangeVictimRotation = isChangeVictimRotation;
		BulletInfo bulletInfo = bulletEntity.GetBulletInfo();
		val.SkillId = bulletInfo.BulletInitParams.SkillId;
		val.Source = bulletInfo.BulletInitParams.Source;
		val.PhantomSkillIdentify = bulletInfo.BulletInitParams.BattleContext?.VisionId ?? 0;
		if (fightState.HasValue)
		{
			val.FightState = fightState.Value;
		}
		HitRequest val2 = HitRequest.Create();
		val2.HitInfo = val;
		if (bulletInfo.BulletInitParams.SkillContextId.HasValue)
		{
			val2.SkillMessageId = bulletInfo.BulletInitParams.SkillContextId.Value;
		}
		CompressData(val2);
		CombatNet.Instance.Call((ERequestMessageId)17489, ((EntityComponent)this).Entity, (IMessage)(object)val2, (IMessage? msg) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			HitResponse obj = (HitResponse)msg;
			callback?.Invoke(obj);
		}, bulletEntity?.GetBulletInfo().ContextId);
	}

	private void CompressData(HitRequest data)
	{
		if (!GameModeModel.Instance.IsMulti)
		{
			data.HitInfo.Originator = 0L;
			data.HitInfo.TargetId = 0L;
			data.HitInfo.HasBeHitData = false;
			data.HitInfo.HitEffectPos = null;
			data.HitInfo.HitEffectRotate = null;
			data.HitInfo.IsShake = false;
			data.HitInfo.EnterFk = false;
			data.HitInfo.IsHitWeakness = false;
			data.HitInfo.VictimRotation = null;
			data.HitInfo.IsChangeVictimRotation = false;
			data.HitInfo.HitPart = "";
			data.HitInfo.BeHitAnim = 0;
		}
	}

	public static void HitEndRequest(Entity entity)
	{
		HitEndPush message = HitEndPush.Create();
		CombatNet.Instance.Send((EPushMessageId)15924, entity, (IMessage)(object)message);
	}

	[CombatPreprocess(/*Could not decode attribute arguments.*/)]
	public static bool PreHitNotify(Entity? entity, HitNotify notify, CombatCommon? combatCommon = null)
	{
		HitInformation hitInfo = notify.HitInfo;
		if (hitInfo != null && hitInfo.HasBeHitData && !notify.HitInfo.EnterFk)
		{
			CharacterFightStateComponent component = entity.GetComponent<CharacterFightStateComponent>();
			if (component != null && !component.PreSwitchRemoteFightState(notify.HitInfo.FightState))
			{
				notify.HitInfo.EnterFk = true;
				notify.HitInfo.FightState = 0;
			}
		}
		return true;
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void HitNotify(Entity? entity, HitNotify notify, CombatCommon? combatCommon = null)
	{
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		long id = notify.HitInfo.Id;
		EntityHandle entity2 = CreatureModel.Instance.GetEntity(id);
		if (entity2 == null || !entity2.Valid)
		{
			Log.Instance.Warn((ELogModule)81, (ELogAuthor)14, $"[ControllerHolder.CreatureController.HitNotify] 攻击者为空，不存在动态实体:{id}", default(ReadOnlySpan<(string, object)>));
			return;
		}
		WorldEntity entity3 = entity2.Entity;
		string text = notify.HitInfo.BulletId.ToString();
		BulletDataMain bulletData = BulletConfig.Instance.GetBulletData((Entity)(object)entity3, text);
		if (bulletData == null)
		{
			Log.Instance.Error((ELogModule)81, (ELogAuthor)14, "[ControllerHolder.CreatureController.HitNotify] 子弹数据不存在;" + text + "。", default(ReadOnlySpan<(string, object)>));
			return;
		}
		HitInformation hitInformation = new HitInformation((Entity)(object)entity3, entity, null, 0L, null, notify.HitInfo.IsShake, null, null, 0, bulletData, text, bulletData.Base.DamageId, null, 0, 0, ShouldOptimize: false);
		if (notify.HitInfo.HitEffectRotate != null)
		{
			hitInformation.HitEffectRotation.Set(notify.HitInfo.HitEffectRotate.Pitch, notify.HitInfo.HitEffectRotate.Yaw, notify.HitInfo.HitEffectRotate.Roll);
		}
		if (notify.HitInfo.HitPos != null)
		{
			hitInformation.HitPosition.Set((double)notify.HitInfo.HitPos.X, (double)notify.HitInfo.HitPos.Y, (double)notify.HitInfo.HitPos.Z);
		}
		if (!string.IsNullOrEmpty(notify.HitInfo.HitPart))
		{
			hitInformation.HitPart = FNameUtil.GetDynamicFName(notify.HitInfo.HitPart);
		}
		FRotator victimRotation = WorldGlobal.ToUeRotator(notify.HitInfo.VictimRotation);
		BaseHitComponent obj = ((entity != null) ? entity.GetComponent<BaseHitComponent>() : null);
		obj?.ReceiveOnHit(hitInformation, (Entity)(object)entity3, notify.HitInfo.HasBeHitData, notify.HitInfo.IsChangeVictimRotation, notify.HitInfo.EnterFk, notify.HitInfo.IsHitWeakness, notify.HitInfo.IsTriggerCounterattack, notify.HitInfo.IsTriggerVisionCounterAttack, victimRotation, notify.HitInfo.FightState, (EHitAnim)notify.HitInfo.BeHitAnim);
		obj?.BroadcastRemoteEvent((Entity?)(object)entity3, notify.HitInfo);
	}

	protected virtual void ReceiveOnHit(HitInformation hitData, Entity attackEntity, bool hasBeHitData, bool isChangeVictimRotation, bool enterFk, bool isHitWeakness, bool isTriggerCounterattack, bool isTriggerVisionCounterAttack, FRotator victimRotation, int fightState, EHitAnim beHitAnim)
	{
	}

	protected virtual void BroadcastEvent(HitInformation hitData)
	{
		Entity val = EntitySystem.Instance.Get<Entity>(((ObjectBase)hitData.Attacker).Id);
		BulletInfo bulletInfo = EntitySystem.Instance.Get<BulletEntity>(hitData.BulletEntityId).GetBulletInfo();
		int skillId = bulletInfo.BulletInitParams.SkillId;
		long? skillContextId = bulletInfo.BulletInitParams.SkillContextId;
		BaseSkillComponent baseSkillComponent = ((val != null) ? val.GetComponent<BaseSkillComponent>() : null);
		List<string> list = (baseSkillComponent?.GetSkill(skillId))?.BattleContext?.BattleFlags;
		HitContext p = new HitContext
		{
			Attacker = val,
			Target = ((EntityComponent)this).Entity,
			BulletId = hitData.BulletId,
			HasBeHitAnim = false,
			BeHitAnim = EHitAnim.轻左,
			VisionCounterAttackId = 0,
			CounterAttackType = ECounterAttackType.None,
			SkillId = skillId,
			SkillHitCount = CombatMessageModel.Instance.AddSkillHitCount(skillContextId),
			SkillHitCountByVictim = CombatMessageModel.Instance.AddSkillHitCountByVictim(skillContextId, ((ObjectBase)((EntityComponent)this).Entity).Id),
			BulletHitCount = bulletInfo.HitNumberAll,
			BulletHitCountByVictim = BulletHitCountUtil.GetHitCountByVictim(bulletInfo, ((ObjectBase)((EntityComponent)this).Entity).Id),
			SkillGenres = (baseSkillComponent?.GetSkillGenres(skillId) ?? Array.Empty<ESkillGenre>()),
			BattleFlags = ((list != null) ? list.ToArray() : Array.Empty<string>())
		};
		if (val != null)
		{
			SceneTeamController.Instance.EmitEvent(val, EEventName.CharHitLocal, hitData, p);
		}
		SceneTeamController.Instance.EmitEvent(((EntityComponent)this).Entity, EEventName.CharBeHitLocal, hitData, p);
	}

	protected void BroadcastRemoteEvent(Entity? attackEntity, HitInformation? hitInfo)
	{
		if (attackEntity != null && hitInfo != null && attackEntity != null)
		{
			int skillId = (int)hitInfo.SkillId;
			BaseSkillComponent component = attackEntity.GetComponent<BaseSkillComponent>();
			List<string> list = (component?.GetSkill(skillId))?.BattleContext?.BattleFlags;
			HitContext p = new HitContext
			{
				Attacker = attackEntity,
				Target = ((EntityComponent)this).Entity,
				BulletId = hitInfo.BulletId,
				HasBeHitAnim = false,
				BeHitAnim = (EHitAnim)hitInfo.BeHitAnim,
				VisionCounterAttackId = 0,
				CounterAttackType = (hitInfo.IsTriggerVisionCounterAttack ? ECounterAttackType.Vision : (hitInfo.IsTriggerCounterattack ? ECounterAttackType.Normal : ECounterAttackType.None)),
				SkillId = skillId,
				SkillHitCount = null,
				SkillHitCountByVictim = null,
				BulletHitCount = null,
				BulletHitCountByVictim = null,
				SkillGenres = (component?.GetSkillGenres(skillId) ?? Array.Empty<ESkillGenre>()),
				BattleFlags = ((list != null) ? list.ToArray() : Array.Empty<string>())
			};
			SceneTeamController.Instance.EmitEvent(attackEntity, EEventName.CharHitRemote, p);
			SceneTeamController.Instance.EmitEvent(((EntityComponent)this).Entity, EEventName.CharBeHitRemote, p);
		}
	}
}
