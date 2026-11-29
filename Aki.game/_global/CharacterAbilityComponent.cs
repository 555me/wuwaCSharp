using UnrealEngine;

public class CharacterAbilityComponent : BaseAbilityComponent
{
	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override UBaseAbilitySystemComponent? GetAbilitySystemComponent()
	{
		CharacterActorComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		if (component == null)
		{
			return null;
		}
		component.Actor.TryAddTsAbilitySystemComponent();
		return ((ABaseCharacter)component.Actor).AbilitySystemComponent;
	}
}
