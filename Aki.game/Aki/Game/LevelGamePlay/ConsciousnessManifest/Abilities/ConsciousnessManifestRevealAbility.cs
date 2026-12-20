using System;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest.Abilities;

public sealed class ConsciousnessManifestRevealAbility : LevelEntityAbilityBase
{
	private ConsciousnessRevealComponent? Component;

	private BaseActorComponent? ActorComponent;

	public ConsciousnessManifestRevealAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	public override bool OnAddAbility(Entity entity)
	{
		Component = entity.GetComponent<ConsciousnessRevealComponent>();
		ActorComponent = entity.GetComponent<BaseActorComponent>();
		ConsciousnessRevealComponent? component = Component;
		if (component != null && component.RevealType.HasValue)
		{
			BaseActorComponent? actorComponent = ActorComponent;
			if (actorComponent == null)
			{
				return false;
			}
			AActor? owner = actorComponent.Owner;
			return ((owner != null) ? new bool?(((UnrealObject)owner).IsValid()) : ((bool?)null)) == true;
		}
		return false;
	}

	public override void OnActivated(Entity entity)
	{
		AActor owner = ActorComponent.Owner;
		Component.SetManifestVisible(visible: false);
		ConsciousnessManifestRegistry instance = ConsciousnessManifestRegistry.Instance;
		ConsciousnessRevealEntry consciousnessRevealEntry = new ConsciousnessRevealEntry
		{
			TargetKey = ConsciousnessManifestRegistry.GetEntityTargetKey(((ObjectBase)entity).Id),
			EntityId = ((ObjectBase)entity).Id,
			Entity = entity,
			Actor = owner
		};
		ConsciousnessRevealComponent component = Component;
		consciousnessRevealEntry.Source = ((component == null || !component.IsSpecificScanRegistration) ? EConsciousnessRevealSource.EntityManual : EConsciousnessRevealSource.EntityScan);
		consciousnessRevealEntry.Type = Component.RevealType.Value;
		consciousnessRevealEntry.SpecificScanType = entity.GetComponent<ScanComponent>()?.GetSpecificScanType() ?? 0;
		consciousnessRevealEntry.MatchSpecificScanType = (Component.IsSpecificScanRegistration ? ((Func<int, bool>)((int scanType) => entity.GetComponent<ScanComponent>()?.MatchSpecificScanType(scanType) ?? false)) : null);
		consciousnessRevealEntry.GetLocation = () =>
		{
			BaseActorComponent? actorComponent = ActorComponent;
			return (actorComponent == null || !((EntityComponent)actorComponent).Valid) ? null : ActorComponent.ActorLocationProxy;
		};
		consciousnessRevealEntry.TryGetScanBounds = Component.TryGetScanBounds;
		consciousnessRevealEntry.SetVisible = (bool visible) =>
		{
			Component?.SetManifestVisible(visible);
		};
		consciousnessRevealEntry.OnEnterRange = (int scanType) =>
		{
			entity.GetComponent<ScanComponent>()?.StartProcess(scanType);
		};
		consciousnessRevealEntry.GetTarget = () => entity;
		instance.Register(consciousnessRevealEntry);
	}

	public override void OnDeactivated(Entity entity)
	{
		ConsciousnessManifestRegistry.Instance.UnregisterEntity(((ObjectBase)entity).Id);
		Component?.RestoreInitialState();
	}

	public override void OnDestroy(Entity entity)
	{
		Component = null;
		ActorComponent = null;
	}
}
