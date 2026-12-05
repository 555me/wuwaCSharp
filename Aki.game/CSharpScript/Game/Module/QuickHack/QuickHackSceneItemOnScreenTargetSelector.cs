using CSharpScript.Game.NewWorld.SceneItem;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackSceneItemOnScreenTargetSelector : QuickHackBaseOnScreenTargetSelector
{
	protected override void OnInit()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		EntityTypeQuery = (EEntityTypeQuery)15;
		TargetHackType = EQuickHackTargetType.SceneItem;
	}

	protected override bool CheckEntityValid(EntityHandle entityHandle)
	{
		if (!entityHandle.IsInit)
		{
			return false;
		}
		WorldEntity entity = entityHandle.Entity;
		if (((Entity)entity).GetComponent<CreatureDataComponent>().GetRemoveState())
		{
			return false;
		}
		if (!((Entity)entity).Active)
		{
			return false;
		}
		if (((Entity)entity).GetComponent<SceneItemQuickHackComponent>() == null)
		{
			return false;
		}
		if (((Entity)entity).GetComponent<SceneItemActorComponent>() == null)
		{
			return false;
		}
		return true;
	}

	protected override bool CheckEntityRendered(EntityHandle entityHandle)
	{
		SceneItemActorComponent component = ((Entity)entityHandle.Entity).GetComponent<SceneItemActorComponent>();
		component.TryRefreshShowActor();
		AActor curLevelPrefabShowActor = component.CurLevelPrefabShowActor;
		if (curLevelPrefabShowActor != null && ((UnrealObject)curLevelPrefabShowActor).IsValid())
		{
			return curLevelPrefabShowActor.WasRecentlyRenderedOnScreen(0.2f);
		}
		return false;
	}

	protected override FVectorDouble GetEntityLocation(EntityHandle entityHandle)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		SceneItemActorComponent component = ((Entity)entityHandle.Entity).GetComponent<SceneItemActorComponent>();
		AActor referenceActor = component.GetReferenceActor("Center");
		if (referenceActor == null || !((UnrealObject)referenceActor).IsValid())
		{
			return component.ActorLocation;
		}
		return referenceActor.D_K2_GetActorLocation();
	}
}
