using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem;
using UnrealEngine;

public class BulletLogicManipulatableTagsChange : BulletLogicController<LogicDataManipulatableTagsChange, object>
{
	public readonly LogicDataManipulatableTagsChange Parameter;

	public BulletLogicManipulatableTagsChange(LogicDataManipulatableTagsChange bulletLogicBase, Entity bullet)
		: base(bulletLogicBase, bullet)
	{
		Parameter = bulletLogicBase;
	}

	public override void BulletLogicActionOnHitObstacles(object? param = null)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if (!(param is BulletHitActorData { Entity: { } entity } bulletHitActorData) || !entity.GetComponent<CreatureDataComponent>().IsSceneItem())
		{
			return;
		}
		Entity entity2 = bulletHitActorData.Entity;
		SceneItemManipulatableComponent obj = ((entity2 != null) ? entity2.GetComponent<SceneItemManipulatableComponent>() : null);
		LogicDataManipulatableTagsChange parameter = Parameter;
		LevelTagComponent levelTagComponent = ((entity2 != null) ? entity2.GetComponent<LevelTagComponent>() : null);
		if (obj != null && CheckCondition(entity2) && levelTagComponent != null)
		{
			TArray<FGameplayTag> gameplayTags = parameter.AddTags.GameplayTags;
			int num = gameplayTags.Num();
			for (int i = 0; i < num; i++)
			{
				int tagId = GameplayTagExtensions.TagId(gameplayTags.Get(i));
				levelTagComponent.AddServerTagByIdLocal(tagId, "特定子弹命中可控物添加标签");
			}
			TArray<FGameplayTag> gameplayTags2 = parameter.RemoveTags.GameplayTags;
			int num2 = gameplayTags2.Num();
			for (int j = 0; j < num2; j++)
			{
				int tagId2 = GameplayTagExtensions.TagId(gameplayTags2.Get(j));
				levelTagComponent.RemoveServerTagByIdLocal(tagId2, "特定子弹命中可控物移除标签");
			}
		}
	}

	public bool CheckCondition(Entity victim)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		LogicDataManipulatableTagsChange parameter = Parameter;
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
