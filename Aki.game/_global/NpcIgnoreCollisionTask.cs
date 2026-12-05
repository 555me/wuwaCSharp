using UnrealEngine;

internal class NpcIgnoreCollisionTask : NpcWaitEntityTask
{
	public NpcIgnoreCollisionTask(Entity npcEntity, int pbDataId)
		: base(npcEntity, pbDataId)
	{
	}

	protected override void Reset(Entity entity)
	{
		SceneItemActorComponent component = entity.GetComponent<SceneItemActorComponent>();
		if (component != null && component.GetIsSceneInteractionLoadCompleted())
		{
			IgnoreSceneItemCollision(entity, shouldIgnore: false);
		}
	}

	protected override void Execute(Entity entity)
	{
		IgnoreSceneItemCollision(entity, shouldIgnore: true);
		Finish();
	}

	private void IgnoreSceneItemCollision(Entity entity, bool shouldIgnore)
	{
		SceneItemActorComponent component = entity.GetComponent<SceneItemActorComponent>();
		Entity? npcEntity = NpcEntity;
		BaseCharacterComponent baseCharacterComponent = ((npcEntity != null) ? npcEntity.GetComponent<BaseCharacterComponent>() : null);
		if (component == null || baseCharacterComponent == null)
		{
			Phase = ETaskPhase.Failed;
			return;
		}
		AActor interactCollisionActor = component.GetInteractCollisionActor();
		if (interactCollisionActor == null || !((UnrealObject)interactCollisionActor).IsValid())
		{
			Phase = ETaskPhase.Failed;
		}
		else
		{
			((AActor)baseCharacterComponent.Actor).IgnoreActorWhenMoving(interactCollisionActor, shouldIgnore, true);
		}
	}
}
