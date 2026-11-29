using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelAi.Tasks;

public class LevelAiTaskSetItemCollision : LevelAiTask
{
	public EntityHandle? ItemEntity;

	public bool IsIgnore;

	protected override ELevelAiNodeResult ExecuteTask()
	{
		if (IsIgnore)
		{
			IgnoreCollision();
		}
		else
		{
			ResetCollision();
		}
		return ELevelAiNodeResult.Succeeded;
	}

	private void IgnoreActorsCollision(SceneItemActorComponent actorComp, bool bCollision)
	{
		CreatureDataComponent component = ((EntityComponent)actorComp).Entity.GetComponent<CreatureDataComponent>();
		BaseCharacterComponent component2 = ((EntityComponent)CreatureDataComponent).Entity.GetComponent<BaseCharacterComponent>();
		int pbDataId = component.GetPbDataId();
		int? ownerEntity = CreatureModel.Instance.GetOwnerEntity(pbDataId);
		SceneItemActorComponent sceneItemActorComponent = null;
		if (ownerEntity.HasValue)
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(ownerEntity.Value);
			sceneItemActorComponent = ((entityByPbDataId == null) ? actorComp : ((Entity)entityByPbDataId.Entity).GetComponent<SceneItemActorComponent>());
		}
		else
		{
			sceneItemActorComponent = actorComp;
		}
		if (sceneItemActorComponent == null)
		{
			return;
		}
		TArray<AActor> val = new TArray<AActor>();
		sceneItemActorComponent.Owner.GetAttachedActors(ref val, true);
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			AActor val2 = val.Get(i);
			TArray<AActor> val3 = new TArray<AActor>();
			val2.GetAttachedActors(ref val3, true);
			int num2 = val3.Num();
			for (int j = 0; j < num2; j++)
			{
				((UPrimitiveComponent)((ACharacter)component2.Actor).CapsuleComponent).IgnoreActorWhenMoving(val3.Get(j), bCollision);
			}
		}
	}

	private void ResetCollision()
	{
		SceneItemActorComponent component = ((Entity)ItemEntity.Entity).GetComponent<SceneItemActorComponent>();
		if (component != null)
		{
			BaseCharacterComponent component2 = ((EntityComponent)CreatureDataComponent).Entity.GetComponent<BaseCharacterComponent>();
			IgnoreActorsCollision(component, bCollision: false);
			((UPrimitiveComponent)((ACharacter)component2.Actor).CapsuleComponent).SetCollisionResponseToChannel((ECollisionChannel)2, (ECollisionResponse)2);
		}
	}

	private void IgnoreCollision()
	{
		SceneItemActorComponent component = ((Entity)ItemEntity.Entity).GetComponent<SceneItemActorComponent>();
		if (component != null)
		{
			IgnoreActorsCollision(component, bCollision: true);
			((UPrimitiveComponent)((ACharacter)((EntityComponent)CreatureDataComponent).Entity.GetComponent<BaseCharacterComponent>().Actor).CapsuleComponent).SetCollisionResponseToChannel((ECollisionChannel)2, (ECollisionResponse)0);
		}
	}
}
