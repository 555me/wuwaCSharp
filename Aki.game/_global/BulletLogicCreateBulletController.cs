using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;

public class BulletLogicCreateBulletController : BulletLogicController<LogicDataCreateBullet, object>
{
	private readonly LogicDataCreateBullet? Parameter;

	public BulletLogicCreateBulletController(LogicDataCreateBullet bulletLogicBase, Entity bullet)
		: base(bulletLogicBase, bullet)
	{
		Parameter = bulletLogicBase;
	}

	public override void BulletLogicAction(object? param = null)
	{
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		LogicDataCreateBullet parameter = Parameter;
		string createBulletRowName = parameter.CreateBulletRowName;
		if (createBulletRowName == "None")
		{
			return;
		}
		BulletInfo bulletInfo = Bullet.GetBulletInfo();
		Entity val = null;
		if (param is BulletHitActorData bulletHitActorData)
		{
			val = bulletHitActorData.Entity;
		}
		string flashBulletRowName = parameter.FlashBulletRowName;
		if (flashBulletRowName != "None")
		{
			IReadOnlyCollection<BulletEntity> bulletSetByAttacker = BulletModel.Instance.GetBulletSetByAttacker(((ObjectBase)bulletInfo.Attacker).Id);
			bool flag = false;
			BaseActorComponent component = val.GetComponent<BaseActorComponent>();
			if (bulletSetByAttacker != null && component is CharacterActorComponent)
			{
				TsBaseCharacter actor = (component as CharacterActorComponent).Actor;
				if (actor != null)
				{
					foreach (BulletEntity item in bulletSetByAttacker)
					{
						BulletInfo bulletInfo2 = item.GetBulletInfo();
						BaseActorComponent component2 = ((Entity)item).GetComponent<BaseActorComponent>();
						object obj;
						if (component2 == null)
						{
							obj = null;
						}
						else
						{
							AActor? owner = component2.Owner;
							obj = ((owner != null) ? owner.GetAttachParentActor() : null);
						}
						AActor val2 = (AActor)obj;
						if (bulletInfo2.BulletRowName == flashBulletRowName && (object)val2 == actor)
						{
							bulletInfo2.GenerateTime = (float)Time.Instance.WorldTime;
							flag = true;
						}
					}
				}
			}
			if (flag)
			{
				return;
			}
		}
		long? contextId = Bullet.GetBulletInfo().ContextId;
		BaseActorComponent bulletCharacterActor = GetBulletCharacterActor(parameter.BulletTransform, val);
		HashSet<string> parentIds = BulletUtil.CollectParentsId(bulletInfo);
		BulletController instance = BulletController.Instance;
		BaseActorComponent? bulletCharacterActor2 = GetBulletCharacterActor(parameter.BulletOwner, val);
		BulletEntity bulletEntity = instance.CreateBulletCustomTarget((bulletCharacterActor2 != null) ? ((EntityComponent)bulletCharacterActor2).Entity : null, createBulletRowName, bulletCharacterActor?.ActorTransform ?? MathUtils.Instance.DefaultTransformDouble, new BulletController.BulletCreateParams
		{
			SkillId = bulletInfo.BulletInitParams.SkillId,
			SkillContextId = bulletInfo.BulletInitParams.SkillContextId,
			ParentVictimId = ((ObjectBase)(val?)).Id,
			ParentTargetId = ((ObjectBase)(bulletInfo.Target?)).Id,
			ParentId = ((ObjectBase)Bullet).Id,
			BattleContext = bulletInfo.BulletInitParams.BattleContext,
			ParentIds = parentIds
		}, contextId);
		if (bulletEntity == null)
		{
			return;
		}
		BulletInfo bulletInfo3 = bulletEntity.GetBulletInfo();
		if (bulletInfo3.BulletDataMain.Render.HandOverParentEffect)
		{
			BulletStaticFunction.HandOverEffects(bulletInfo, bulletInfo3);
			return;
		}
		string attachToBoneName = parameter.AttachToBoneName;
		BaseActorComponent bulletCharacterActor3 = GetBulletCharacterActor(parameter.AttachToActor, val);
		if (bulletCharacterActor3 != null && !(attachToBoneName == "None"))
		{
			Nullable dynamicFName = FNameUtil.GetDynamicFName(attachToBoneName);
			BulletActorComponent component3 = ((Entity)bulletEntity).GetComponent<BulletActorComponent>();
			component3.SetActorLocation(bulletCharacterActor3.GetSocketLocation(dynamicFName.Value));
			AActor? owner2 = bulletCharacterActor3.Owner;
			USkeletalMeshComponent mesh = ((ACharacter)((owner2 is ABaseCharacter) ? owner2 : null)).Mesh;
			component3.SetAttachToComponent((USceneComponent?)(object)mesh, dynamicFName.Value, (EAttachmentRule)1, (EAttachmentRule)0, (EAttachmentRule)0, bWeldSimulatedBodies: false);
			component3.NeedDetach = true;
		}
	}

	private BaseActorComponent? GetBulletCharacterActor(EBulletObject bulletObject, Entity victim)
	{
		switch (bulletObject)
		{
		case EBulletObject.攻击者:
			return Bullet.GetBulletInfo().AttackerActorComp;
		case EBulletObject.受击者:
		{
			BaseActorComponent component = victim.GetComponent<BaseActorComponent>();
			if (component != null && ((EntityComponent)component).Valid)
			{
				return component;
			}
			return Bullet.GetBulletInfo().AttackerActorComp;
		}
		default:
			return Bullet.GetBulletInfo().AttackerActorComp;
		}
	}
}
