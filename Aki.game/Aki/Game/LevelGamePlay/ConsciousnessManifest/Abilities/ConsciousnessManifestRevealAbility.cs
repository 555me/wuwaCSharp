using System;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest.Abilities;

public sealed class ConsciousnessManifestRevealAbility : LevelEntityAbilityBase
{
	private ConsciousnessRevealComponent? _component;

	private BaseActorComponent? _actorComponent;

	public ConsciousnessManifestRevealAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	public override bool OnAddAbility(Entity entity)
	{
		_component = entity.GetComponent<ConsciousnessRevealComponent>();
		_actorComponent = entity.GetComponent<BaseActorComponent>();
		ConsciousnessRevealComponent? component = _component;
		if (component != null && component.RevealType.HasValue)
		{
			BaseActorComponent? actorComponent = _actorComponent;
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
		AActor owner = _actorComponent.Owner;
		_component.SetManifestVisible(visible: false);
		ConsciousnessManifestRegistry instance = ConsciousnessManifestRegistry.Instance;
		ConsciousnessRevealEntry consciousnessRevealEntry = new ConsciousnessRevealEntry
		{
			TargetKey = ConsciousnessManifestRegistry.GetEntityTargetKey(((ObjectBase)entity).Id),
			EntityId = ((ObjectBase)entity).Id,
			Entity = entity,
			Actor = owner
		};
		ConsciousnessRevealComponent component = _component;
		consciousnessRevealEntry.Source = ((component == null || !component.IsSpecificScanRegistration) ? EConsciousnessRevealSource.EntityManual : EConsciousnessRevealSource.EntityScan);
		consciousnessRevealEntry.Type = _component.RevealType.Value;
		consciousnessRevealEntry.SpecificScanType = entity.GetComponent<ScanComponent>()?.GetSpecificScanType() ?? 0;
		consciousnessRevealEntry.MatchSpecificScanType = (_component.IsSpecificScanRegistration ? ((Func<int, bool>)((int scanType) => entity.GetComponent<ScanComponent>()?.MatchSpecificScanType(scanType) ?? false)) : null);
		consciousnessRevealEntry.GetLocation = () =>
		{
			BaseActorComponent? actorComponent = _actorComponent;
			return (actorComponent == null || !((EntityComponent)actorComponent).Valid) ? null : _actorComponent.ActorLocationProxy;
		};
		consciousnessRevealEntry.TryGetScanBounds = _component.TryGetScanBounds;
		consciousnessRevealEntry.SetVisible = (bool visible) =>
		{
			_component?.SetManifestVisible(visible);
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
		_component?.RestoreInitialState();
	}

	public override void OnDestroy(Entity entity)
	{
		_component = null;
		_actorComponent = null;
	}
}
