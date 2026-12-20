using Aki.Game.NewWorld.Player.Define;
using CSharpScript.Game.LevelEntityAbility;
using CSharpScript.Game.NewWorld.Player.Component;
using CSharpScript.Game.NewWorld.SceneItem;

namespace Aki.Game.NewWorld.Player.Ability;

public class PlayerConditionalPerceptionAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) : LevelEntityAbilityBase(type, tickPhase, tickOrder, needTickActivate)
{
	private EConditionalPerceptionEnableType ActiveEnableType = EConditionalPerceptionEnableType.Invalid;

	public override bool NeedTickInternal => true;

	public override bool ShouldActivate(Entity entity)
	{
		return CheckShouldActivate(entity);
	}

	public override bool ShouldDeactivate(Entity entity)
	{
		return !CheckShouldActivate(entity);
	}

	public override void OnActivated(Entity entity)
	{
		ActiveEnableType = entity.GetComponent<PlayerConditionalPerceptionComponent>()?.ActiveEnableType ?? EConditionalPerceptionEnableType.Invalid;
	}

	public override void OnDeactivated(Entity entity)
	{
		ClearPerceptionDisplay(ActiveEnableType, entity);
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		PlayerConditionalPerceptionComponent component = entity.GetComponent<PlayerConditionalPerceptionComponent>();
		if (component == null)
		{
			return;
		}
		EConditionalPerceptionEnableType activePerceptionEnableType = component.GetActivePerceptionEnableType();
		if (activePerceptionEnableType != EConditionalPerceptionEnableType.Invalid)
		{
			if (activePerceptionEnableType != ActiveEnableType)
			{
				ClearPerceptionDisplay(ActiveEnableType, entity);
				ActiveEnableType = activePerceptionEnableType;
			}
			RefreshPerceptionDisplay(activePerceptionEnableType, entity);
		}
	}

	private static bool CheckShouldActivate(Entity entity)
	{
		return entity.GetComponent<PlayerConditionalPerceptionComponent>()?.HasPerceptionEntities() ?? false;
	}

	private static void RefreshPerceptionDisplay(EConditionalPerceptionEnableType enableType, Entity playerEntity)
	{
		PlayerConditionalPerceptionComponent component = playerEntity.GetComponent<PlayerConditionalPerceptionComponent>();
		if (component == null)
		{
			return;
		}
		foreach (int perceptionEntityId in component.GetPerceptionEntityIds(enableType))
		{
			Entity val = EntitySystem.Instance.Get(perceptionEntityId);
			if (val != null && !component.HasMarkPerceptionEntity(enableType, perceptionEntityId))
			{
				SceneItemNearbyTrackingComponent component2 = val.GetComponent<SceneItemNearbyTrackingComponent>();
				if (component2 != null)
				{
					component2.EnableTracking = true;
					component.AddMarkPerceptionEntity(enableType, perceptionEntityId);
				}
			}
		}
	}

	private static void ClearPerceptionDisplay(EConditionalPerceptionEnableType enableType, Entity playerEntity)
	{
		PlayerConditionalPerceptionComponent component = playerEntity.GetComponent<PlayerConditionalPerceptionComponent>();
		if (component == null)
		{
			return;
		}
		foreach (int perceptionEntityId in component.GetPerceptionEntityIds(enableType))
		{
			Entity val = EntitySystem.Instance.Get(perceptionEntityId);
			if (val != null)
			{
				SceneItemNearbyTrackingComponent component2 = val.GetComponent<SceneItemNearbyTrackingComponent>();
				if (component2 != null)
				{
					component2.EnableTracking = false;
					component.RemoveMarkPerceptionEntity(enableType, perceptionEntityId);
				}
			}
		}
	}
}
