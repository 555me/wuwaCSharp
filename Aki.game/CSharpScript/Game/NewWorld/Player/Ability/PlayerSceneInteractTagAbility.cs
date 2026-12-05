using CSharpScript.Game.LevelEntityAbility;
using CSharpScript.Game.LevelGamePlay.SceneInteract;
using CSharpScript.Game.NewWorld.Player.Component;

namespace CSharpScript.Game.NewWorld.Player.Ability;

public class PlayerSceneInteractTagAbility : LevelEntityAbilityBase
{
	private int? AppliedTagId;

	public override bool NeedTickInternal => true;

	public PlayerSceneInteractTagAbility(ELevelEntityAbilityType Type, EAbilityTickPhase TickPhase, int TickOrder, bool NeedTickActivate)
		: base(Type, TickPhase, TickOrder, NeedTickActivate)
	{
	}

	public override bool ShouldActivate(Entity entity)
	{
		return GetBestInteractTagId(entity).HasValue;
	}

	public override bool ShouldDeactivate(Entity entity)
	{
		return !GetBestInteractTagId(entity).HasValue;
	}

	public override void OnActivated(Entity entity)
	{
		SyncTag(entity, GetBestInteractTagId(entity));
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		SyncTag(entity, GetBestInteractTagId(entity));
	}

	public override void OnDeactivated(Entity entity)
	{
		SyncTag(entity, null);
	}

	public override void OnDestroy(Entity entity)
	{
		SyncTag(entity, null);
	}

	private int? GetBestInteractTagId(Entity entity)
	{
		ISceneInteractPoint sceneInteractPoint = entity.GetComponent<PlayerSceneInteractComponent>()?.GetBestInteractPoint();
		if (sceneInteractPoint == null || !ImplementsSceneInteractTag(sceneInteractPoint))
		{
			return null;
		}
		return (sceneInteractPoint as ISceneInteractTag).GetInteractTagId();
	}

	private void SyncTag(Entity entity, int? desiredTagId)
	{
		if (AppliedTagId == desiredTagId)
		{
			return;
		}
		BaseTagComponent component = entity.GetComponent<BaseTagComponent>();
		if (component != null)
		{
			if (AppliedTagId.HasValue)
			{
				component.RemoveTag(AppliedTagId);
			}
			if (desiredTagId.HasValue)
			{
				component.AddTag(desiredTagId);
			}
			AppliedTagId = desiredTagId;
		}
	}

	private static bool ImplementsSceneInteractTag(ISceneInteractPoint point)
	{
		return point is ISceneInteractTag;
	}
}
