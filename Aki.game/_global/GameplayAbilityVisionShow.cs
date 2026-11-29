using System;
using Aki.Protocol.Summon;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Vision;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class GameplayAbilityVisionShow : GameplayAbilityVisionBase
{
	private EntityHandle? VisionEntity;

	private CharacterActorComponent? VisionActorComponent;

	private CharacterSkillComponent? VisionSkillComponent;

	public GameplayAbilityVisionShow(CharacterVisionComponent visionComponent)
		: base(visionComponent)
	{
	}

	protected override void OnCreate()
	{
		EventSystem.Instance.AddWithTarget((object)Entity, EEventName.BulletDestroy, (Delegate)new Action<BulletInfo>(OnBulletDestroy));
	}

	protected override void OnDestroy()
	{
		EventSystem.Instance.RemoveWithTarget((object)Entity, EEventName.BulletDestroy, (Delegate)new Action<BulletInfo>(OnBulletDestroy));
	}

	protected override bool OnActivateAbility()
	{
		if (!PreSummon())
		{
			return false;
		}
		SkillComponent.PlaySkillMontage(0, "", 0f, (bool _) =>
		{
			SkillComponent.EndSkill(SkillComponent.CurrentSkill?.SkillId ?? 0, "GameplayAbilityVisionShow.OnActivateAbility");
		});
		return true;
	}

	private bool PreSummon()
	{
		VisionEntity = PhantomUtil.GetSummonedEntity(((EntityComponent)VisionComponent).Entity, (ESummonType)1);
		if (((Entity)VisionEntity.Entity).Active)
		{
			return false;
		}
		VisionActorComponent = ((Entity)VisionEntity.Entity).GetComponent<CharacterActorComponent>();
		VisionSkillComponent = ((Entity)VisionEntity.Entity).GetComponent<CharacterSkillComponent>();
		return true;
	}

	private void OnBulletDestroy(BulletInfo bulletInfo)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (VisionEntity != null && GameplayTagExtensions.TagId(bulletInfo.BulletDataMain.Execution.SendGameplayEventTagToAttackerOnEnd) == GameplayTagDefine.EGameplayTagId["幻象.展示.葫芦落地"] && !GameplayTagComponent.HasTag(GameplayAbilityVisionMisc.morphTag))
		{
			Summon(bulletInfo.MoveInfo.LastFramePosition.ToUeVector(false));
		}
	}

	private void Summon(FVectorDouble location)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		float num = 1f;
		if (VisionActorComponent.Actor is BP_BaseVision_C bP_BaseVision_C)
		{
			num = bP_BaseVision_C.显像放大比例.Z;
		}
		FVectorDouble val = new FVectorDouble(0.0, 0.0, (double)(VisionActorComponent.ScaledHalfHeight * num));
		VisionActorComponent.SetActorLocationAndRotation((ref location) + (ref val), ActorComponent.ActorRotation, "召唤展示生成位置");
		CreatureController.Instance.SetEntityEnable((Entity?)(object)VisionEntity.Entity, enable: true, "GameplayAbilityVisionShow.SetVisionEnable", sync: true);
		SetCollision(enable: false);
		VisionSkillComponent.BeginSkillAsync(1200000, new SkillParam
		{
			Reason = "GameplayAbilityVisionShow.PostSummon"
		});
	}

	private void SetCollision(bool enable)
	{
		CollisionUtils.Instance.SetCollisionResponseToPawn(((ACharacter)VisionActorComponent.Actor).CapsuleComponent, EPawnChannel.PawnPlayer, (ECollisionResponse)(enable ? 2 : 0));
		((UPrimitiveComponent)((ACharacter)VisionActorComponent.Actor).CapsuleComponent).IgnoreActorWhenMoving((AActor)(object)ActorComponent.Actor, !enable);
		((UPrimitiveComponent)((ACharacter)ActorComponent.Actor).CapsuleComponent).IgnoreActorWhenMoving((AActor)(object)VisionActorComponent.Actor, !enable);
	}
}
