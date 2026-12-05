using System;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Render;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemMonsterGachaItemComponent : EntityComponent
{
	private MonsterGachaItemComponent? Config;

	private SceneItemActorComponent? ActorComp;

	public override bool NeedStartInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		object? param = args.GetP1<CreateEntityData>().GetParam<SceneItemMonsterGachaItemComponent>();
		MonsterGachaItemComponent config = (MonsterGachaItemComponent)((param is MonsterGachaItemComponent) ? param : null);
		Config = config;
		return true;
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		EventSystem.Instance.OnceWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionLoadCompleted, new Action(OnSceneInteractionLoadCompleted));
		return true;
	}

	private void OnSceneInteractionLoadCompleted()
	{
		ResourceSystem.Instance.LoadAsync<ItemMaterialControllerActorData>(Config.MaterialDataPath, (Action<ItemMaterialControllerActorData, string>)((ItemMaterialControllerActorData? result, string _) =>
		{
			if (result != null)
			{
				TArray<AActor> sceneInteractionAllActorsInLevel = SceneInteractionManager.Get().GetSceneInteractionAllActorsInLevel(ActorComp.GetSceneInteractionLevelHandleId());
				for (int i = 0; i < sceneInteractionAllActorsInLevel.Num(); i++)
				{
					AActor actor = sceneInteractionAllActorsInLevel.Get(i);
					ItemMaterialManager.Instance.AddMaterialData(actor, result);
				}
			}
		}), 100, "js_undefined");
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemMonsterGachaItemComponent sceneItemMonsterGachaItemComponent = (SceneItemMonsterGachaItemComponent)(object)componentTemplate;
		if (sceneItemMonsterGachaItemComponent.Config == null)
		{
			Config = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Config), "Config"))
		{
			return false;
		}
		if (sceneItemMonsterGachaItemComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		return true;
	}
}
