using System.Collections.Generic;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem;
using UnrealEngine;

public class BulletLogicManipulatableCreateBullet : BulletLogicController<LogicDataManipulatableCreateBullet, object>
{
	private readonly LogicDataManipulatableCreateBullet Parameter;

	public BulletLogicManipulatableCreateBullet(LogicDataManipulatableCreateBullet bulletLogicBase, Entity bullet)
		: base(bulletLogicBase, bullet)
	{
		Parameter = bulletLogicBase;
	}

	public override void BulletLogicActionOnHitObstacles(object? param = null)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		if (!(param is BulletHitActorData { Entity: { } entity } bulletHitActorData) || !entity.GetComponent<CreatureDataComponent>().IsSceneItem())
		{
			return;
		}
		Entity entity2 = bulletHitActorData.Entity;
		if (((entity2 != null) ? entity2.GetComponent<SceneItemManipulatableComponent>() : null) != null && CheckCondition(entity2))
		{
			BulletInfo bulletInfo = Bullet.GetBulletInfo();
			Entity attacker = bulletInfo.Attacker;
			FTransformDouble value = entity2.GetComponent<BaseActorComponent>()?.ActorTransform ?? MathUtils.Instance.DefaultTransformDouble;
			int num = Parameter.CreateBulletRowName.Num();
			long? contextId = bulletInfo.ContextId;
			for (int i = 0; i < num; i++)
			{
				string bulletRowName = Parameter.CreateBulletRowName.Get(i);
				HashSet<string> parentIds = BulletUtil.CollectParentsId(bulletInfo);
				BulletController.Instance.CreateBulletCustomTarget(attacker, bulletRowName, value, new BulletController.BulletCreateParams
				{
					SkillId = bulletInfo.BulletInitParams.SkillId,
					SkillContextId = bulletInfo.BulletInitParams.SkillContextId,
					ParentVictimId = ((ObjectBase)(entity2?)).Id,
					ParentTargetId = ((ObjectBase)(bulletInfo.Target?)).Id,
					ParentId = ((ObjectBase)Bullet).Id,
					BattleContext = bulletInfo.BulletInitParams.BattleContext,
					ParentIds = parentIds
				}, contextId);
			}
		}
	}

	public bool CheckCondition(Entity victim)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		LogicDataManipulatableCreateBullet parameter = Parameter;
		LevelTagComponent levelTagComponent = ((victim != null) ? victim.GetComponent<LevelTagComponent>() : null);
		if (levelTagComponent == null)
		{
			return false;
		}
		TArray<FGameplayTag> gameplayTags = parameter.ExistTagsCondition.GameplayTags;
		int num = gameplayTags.Num();
		for (int i = 0; i < num; i++)
		{
			int tagId = GameplayTagExtensions.TagId(gameplayTags.Get(i));
			if (!levelTagComponent.HasTag(tagId))
			{
				return false;
			}
		}
		TArray<FGameplayTag> gameplayTags2 = parameter.UnExistTagsCondition.GameplayTags;
		int num2 = gameplayTags2.Num();
		for (int j = 0; j < num2; j++)
		{
			int tagId2 = GameplayTagExtensions.TagId(gameplayTags2.Get(j));
			if (levelTagComponent.HasTag(tagId2))
			{
				return false;
			}
		}
		return true;
	}
}
