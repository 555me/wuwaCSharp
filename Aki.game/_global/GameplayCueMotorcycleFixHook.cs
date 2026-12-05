using System;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;

public class GameplayCueMotorcycleFixHook : GameplayCueBase
{
	private GameplayCueHookCommonItem? HookItem;

	protected override void OnInit()
	{
	}

	protected override void OnTick(float delta)
	{
	}

	protected override void OnCreate()
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		WorldEntity? entity = EntityHandle.Entity;
		MotorcycleExploreComponent motorcycleExploreComponent = ((entity != null) ? ((Entity)entity).GetComponent<MotorcycleExploreComponent>() : null);
		if (motorcycleExploreComponent == null || !((EntityComponent)motorcycleExploreComponent).Valid)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)80, "GameplayCueMotorcycleFixHook播放失败, 当前探索组件已失效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Vector interactingTargetLocation = motorcycleExploreComponent.GetInteractingTargetLocation();
		if (interactingTargetLocation == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)80, "GameplayCueMotorcycleFixHook播放失败, interactingTargetLocation为空", new ReadOnlySpan<(string, object)>(("ClientEntityId", (object)((ObjectBase)((EntityComponent)motorcycleExploreComponent).Entity).Id)));
		}
		else
		{
			HookItem = GameplayCueHookCommonItem.Spawn(ActorInternal, FNameUtil.GetDynamicFName(CueConfig.Socket).Value, interactingTargetLocation.ToUeVector(false), GetResourcePaths());
		}
	}

	private string[] GetResourcePaths()
	{
		WorldEntity? entity = EntityHandle.Entity;
		BaseActorComponent baseActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
		string[] array = CueConfig.Resources();
		if (baseActorComponent == null || !((EntityComponent)baseActorComponent).Valid)
		{
			return array;
		}
		string[] array2 = new string[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = baseActorComponent.GetReplaceEffect(array[i]) ?? array[i];
		}
		return array2;
	}

	protected override void OnDestroy()
	{
		if (HookItem != null)
		{
			HookItem.Destroy();
			HookItem = null;
		}
	}
}
