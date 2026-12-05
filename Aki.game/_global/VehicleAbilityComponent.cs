using UnrealEngine;

public class VehicleAbilityComponent : BaseAbilityComponent
{
	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override UBaseAbilitySystemComponent? GetAbilitySystemComponent()
	{
		VehicleActorComponent component = ((EntityComponent)this).Entity.GetComponent<VehicleActorComponent>();
		if (component == null)
		{
			return null;
		}
		component.Actor.TryAddTsAbilitySystemComponent();
		return ((ABaseCharacter)component.Actor).AbilitySystemComponent;
	}
}
