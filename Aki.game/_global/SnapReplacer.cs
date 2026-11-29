using System.Collections.Generic;

public class SnapReplacer : BuffEffect
{
	public SnapReplacer(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}

	public override object? OnExecute(params object[] parameters)
	{
		return InstigatorBuffComponent;
	}

	public static CharacterBuffComponent? ApplyEffects(RequirementPayload? requirements, CharacterBuffComponent attacker, CharacterBuffComponent victim)
	{
		IEnumerable<SnapReplacer> enumerable = attacker.BuffEffectManager?.FilterById<SnapReplacer>(EExtraEffectId.ReplaceSnapshotBeforeCalculation);
		if (enumerable != null)
		{
			foreach (SnapReplacer item in enumerable)
			{
				EntityHandle? instigatorEntity = item.InstigatorEntity;
				if (instigatorEntity != null && instigatorEntity.Valid && ((ObjectBase)item.InstigatorEntity.Entity).Id != ((ObjectBase)item.OwnerBuffComponent.GetEntity()).Id && item.Check(requirements ?? new Partial_RequirementPayload(), victim))
				{
					return item.Execute() as CharacterBuffComponent;
				}
			}
		}
		return attacker;
	}
}
