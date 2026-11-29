using System.Collections.Generic;
using AkiClient.Game.Aki.Core.Fight;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

public class BulletActionDestroyBullet : BulletActionBase
{
	[StaticVariableRuleIgnore]
	private static readonly Stat ChildOnDestroyStat = Stat.Create("BulletDataComp.ChildOnDestroy", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat EffectOnDestroyStat = Stat.Create("BulletDataComp.EffectOnDestroy", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat SpawnHitEffectStat = Stat.Create("SpawnHitEffect", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat ActionDestroyStat = Stat.Create("ActionDestroy", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat ActionBreakEffect = Stat.Create("ActionBreakEffect", "", "");

	public BulletActionDestroyBullet(EBulletAction type)
		: base(type)
	{
	}

	protected override void OnExecute()
	{
		BulletActionInfoDestroyBullet bulletActionInfoDestroyBullet = (BulletActionInfoDestroyBullet)ActionInfo;
		if (bulletActionInfoDestroyBullet.SummonChild)
		{
			BulletInfo.ChildInfo?.SetIsActiveSummonChildBullet(value: true);
		}
		if (bulletActionInfoDestroyBullet.DestroyReason == EBulletDestroyReason.ParentDestroy)
		{
			OnParentDestroy();
		}
		EntityHandle? attackerHandle = BulletInfo.AttackerHandle;
		if (attackerHandle != null && attackerHandle.Valid && BulletInfo.AttackerActorComp?.Owner != null)
		{
			SummonChildBulletOnDestroy();
			SendBulletDataEndEvent();
		}
		BulletEffectOnDestroy();
		DestroySummon();
		if (BulletInfo.NeedNotifyChildrenWhenDestroy && BulletInfo.ChildEntityIds != null)
		{
			foreach (int childEntityId in BulletInfo.ChildEntityIds)
			{
				BulletController.Instance.DestroyBullet(childEntityId, summonChild: false, EBulletDestroyReason.ParentDestroy);
			}
		}
		BulletCollisionInfo collisionInfo = BulletInfo.CollisionInfo;
		foreach (KeyValuePair<int, int> item in collisionInfo.HitTimeScaleEntityMap)
		{
			int key = item.Key;
			int value = item.Value;
			EntityHandle handle = CharacterModel.Instance.GetHandle(key);
			if (handle != null && handle.Valid)
			{
				((Entity)handle.Entity).GetComponent<PawnTimeScaleComponent>()?.RemoveTimeScale(value);
			}
		}
		collisionInfo.HitTimeScaleEntityMap.Clear();
		foreach (BulletHitActorData lastArrayHitActorDatum in collisionInfo.LastArrayHitActorData)
		{
			if (lastArrayHitActorDatum.IsValidHit)
			{
				BulletCollisionUtil.EntityLeave(BulletInfo, lastArrayHitActorDatum);
			}
		}
	}

	private void OnParentDestroy()
	{
		if (BulletHitCountUtil.CheckHitCountTotal(BulletInfo))
		{
			BulletStaticFunction.SpawnHitEffect(BulletInfo, EBulletHitEffect.次数不足时触发, "[BulletActionDestroyBullet.OnParentDestroy]");
			BulletInfo.ChildInfo?.SetIsNumberNotEnough(value: true);
		}
	}

	private void SendBulletDataEndEvent()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		BaseActorComponent? attackerActorComp = BulletInfo.AttackerActorComp;
		if (attackerActorComp == null)
		{
			return;
		}
		AActor? owner = attackerActorComp.Owner;
		if (((owner != null) ? new bool?(((UnrealObject)owner).IsValid()) : ((bool?)null)) == true)
		{
			FGameplayTag sendGameplayEventTagToAttackerOnEnd = BulletInfo.BulletDataMain.Execution.SendGameplayEventTagToAttackerOnEnd;
			EventSystem.Instance.EmitWithTarget(BulletInfo.Attacker, EEventName.BulletDestroy, BulletInfo);
			if (!sendGameplayEventTagToAttackerOnEnd.TagName.IsNone())
			{
				FGameplayEventData val = new FGameplayEventData();
				val.OptionalObject = (UObject)(object)BulletInfo.Actor;
				UAbilitySystemBlueprintLibrary.SendGameplayEventToActor(BulletInfo.AttackerActorComp.Owner, sendGameplayEventTagToAttackerOnEnd, val);
			}
		}
	}

	private void DestroySummon()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		BulletDataMain bulletDataMain = BulletInfo.BulletDataMain;
		if (BulletInfo.SummonServerEntityId != 0L && bulletDataMain.Summon.EntityId > 0 && bulletDataMain.Summon.DestroyEntityOnBulletEnd)
		{
			CreatureController.Instance.RemoveSummonEntityByServerIdRequest(BulletInfo.BulletInitParams.SkillId, BulletInfo.SummonAttackerId, BulletInfo.SummonServerEntityId);
		}
	}

	private void SummonChildBulletOnDestroy()
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		BulletChildInfo childInfo = BulletInfo.ChildInfo;
		BulletDataChild[] children = BulletInfo.BulletDataMain.Children;
		int num = children.Length;
		for (int i = 0; i < num; i++)
		{
			BulletDataChild bulletDataChild = children[i];
			if (((bulletDataChild.Condition == EBulletChildrenType.OnTimeEnd && BulletInfo.IsTimeNotEnough) || (bulletDataChild.Condition == EBulletChildrenType.OnCountEnd && childInfo.IsNumberNotEnough) || (bulletDataChild.Condition == EBulletChildrenType.Normal && childInfo.IsActiveSummonChildBullet)) && long.TryParse(bulletDataChild.RowName.ToString(), out var result) && result != 0L && bulletDataChild.Num >= 1)
			{
				HashSet<string> parentIds = BulletUtil.CollectParentsId(BulletInfo);
				BulletEntity bulletEntity = BulletController.Instance.CreateBulletCustomTarget(BulletInfo.Attacker, bulletDataChild.RowName.ToString(), BulletInfo.ActorComponent.ActorTransform, new BulletController.BulletCreateParams
				{
					SkillId = BulletInfo.BulletInitParams.SkillId,
					SkillContextId = BulletInfo.BulletInitParams.SkillContextId,
					ParentTargetId = ((ObjectBase)(BulletInfo.Target?)).Id,
					ParentId = ((ObjectBase)BulletInfo.Entity).Id,
					BattleContext = BulletInfo.BulletInitParams.BattleContext,
					ParentIds = parentIds
				}, BulletInfo.ContextId);
				if (bulletEntity != null)
				{
					BulletUtil.ProcessHandOverEffectToSon(BulletInfo, (Entity?)(object)bulletEntity);
				}
			}
		}
	}

	private void BulletEffectOnDestroy()
	{
		if (BulletInfo.IsDestroyByCharSkillEnd)
		{
			BulletStaticFunction.SpawnHitEffect(BulletInfo, EBulletHitEffect.子弹打断销毁触发, "[BulletActionDestroyBullet.BulletEffectOnDestroy] 1");
		}
		if (BulletInfo.IsTimeNotEnough)
		{
			BulletStaticFunction.SpawnHitEffect(BulletInfo, EBulletHitEffect.时间销毁触发, "[BulletActionDestroyBullet.BulletEffectOnDestroy] 2");
		}
		BulletInfo.ActionLogicComponent.ActionDestroy();
		if ((ActionInfo as BulletActionInfoDestroyBullet).DestroyEffectImmediately)
		{
			BulletInfo.EffectInfo.IsFinishAuto = false;
		}
		BulletStaticFunction.DestroyEffect(BulletInfo);
	}
}
