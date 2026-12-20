using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using CSharpScript.Game.NewWorld.SceneItem;
using UnrealEngine;

public class GameplayCueManipulateInteract : GameplayCueBase
{
	private GameplayCueHookCommonItem? HookItem;

	private SceneItemExploreInteractComponent? TargetComp;

	protected override void OnInit()
	{
	}

	protected override void OnTick(float delta)
	{
	}

	protected override void OnAfterTick(float delta)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (HookItem != null)
		{
			SceneItemExploreInteractComponent? targetComp = TargetComp;
			if (targetComp != null && ((EntityComponent)targetComp).Valid)
			{
				HookItem.Tick(TargetComp.GetRealtimeLocation());
			}
		}
	}

	protected override void OnCreate()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		TargetComp = GetInteractComponent()?.GetCurrentInteractTarget();
		SceneItemExploreInteractComponent? targetComp = TargetComp;
		if (targetComp == null || !((EntityComponent)targetComp).Valid)
		{
			TargetComp = null;
			return;
		}
		FVectorDouble realtimeLocation = TargetComp.GetRealtimeLocation();
		bool lineAttach = CueConfig.ParametersLength <= 0 || CueConfig.Parameters(0) == "0";
		HookItem = GameplayCueHookCommonItem.Spawn(ActorInternal, FNameUtil.GetDynamicFName(CueConfig.Socket).Value, realtimeLocation, CueConfig.Resources(), lineAttach);
	}

	protected override void OnDestroy()
	{
		if (HookItem != null)
		{
			HookItem.Destroy();
			HookItem = null;
		}
		TargetComp = null;
	}

	private CharacterManipulateInteractComponent? GetInteractComponent()
	{
		WorldEntity entity = EntityHandle.Entity;
		CharacterManipulateInteractComponent component = ((Entity)entity).GetComponent<CharacterManipulateInteractComponent>();
		if (component != null)
		{
			return component;
		}
		if (((Entity)entity).GetComponent<FollowShooterComponent>() != null)
		{
			EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
			if (getCurrentEntity == null)
			{
				return null;
			}
			WorldEntity? entity2 = getCurrentEntity.Entity;
			if (entity2 == null)
			{
				return null;
			}
			return ((Entity)entity2).GetComponent<CharacterManipulateInteractComponent>();
		}
		return null;
	}
}
