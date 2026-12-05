using System;
using CSharpScript.Game.LevelEntityAbility;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket;

public class PlayerElementalReactionAbility : LevelEntityAbilityBase
{
	private Nullable CurrentElementType;

	public override bool NeedTickInternal => true;

	public PlayerElementalReactionAbility(ELevelEntityAbilityType Type, EAbilityTickPhase TickPhase, int TickOrder, bool NeedTickActivate)
		: base(Type, TickPhase, TickOrder, NeedTickActivate)
	{
	}

	public override bool OnAddAbility(Entity entity)
	{
		return entity.GetComponent<PlayerElementalCasketComponent>() != null;
	}

	public override bool ShouldActivate(Entity entity)
	{
		return entity.GetComponent<PlayerElementalCasketComponent>().FieldOpened;
	}

	public override bool ShouldDeactivate(Entity entity)
	{
		return !entity.GetComponent<PlayerElementalCasketComponent>().FieldOpened;
	}

	public override void OnActivated(Entity entity)
	{
		PlayerElementalCasketComponent component = entity.GetComponent<PlayerElementalCasketComponent>();
		CurrentElementType = component.FieldElementType;
		ElementalCasketController.Instance.SetFieldReactions(((ObjectBase)entity).Id, component.GetCurrentFieldReactions());
	}

	public override void OnDeactivated(Entity entity)
	{
		CurrentElementType = null;
		ElementalCasketController.Instance.ClearFieldReactions(((ObjectBase)entity).Id);
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		PlayerElementalCasketComponent component = entity.GetComponent<PlayerElementalCasketComponent>();
		Nullable fieldElementType = component.FieldElementType;
		if (CurrentElementType != fieldElementType)
		{
			CurrentElementType = component.FieldElementType;
			int id = ((ObjectBase)entity).Id;
			ElementalCasketController.Instance.ClearFieldReactions(id);
			ElementalCasketController.Instance.SetFieldReactions(((ObjectBase)entity).Id, component.GetCurrentFieldReactions());
		}
	}
}
