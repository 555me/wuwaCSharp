using System.Collections.Generic;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities;

public class ModifyDamageElement(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	public EElementType TargetType;

	public HashSet<long> DamageIds = new HashSet<long>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		TargetType = (EElementType)int.Parse(parameters.ExtraEffectParameters_[0]);
		string[] array = parameters.ExtraEffectParameters_[1].Split(',');
		foreach (string s in array)
		{
			DamageIds.Add(long.Parse(s));
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return TargetType;
	}

	public static EElementType? ApplyEffects(BaseBuffComponent? attacker, long damageId)
	{
		if (attacker == null)
		{
			return null;
		}
		foreach (ModifyDamageElement item in attacker.BuffEffectManager.FilterById<ModifyDamageElement>(EExtraEffectId.ModifyDamageElement))
		{
			if (item.DamageIds.Contains(damageId))
			{
				return item.TargetType;
			}
		}
		return null;
	}

	public override string GetDebugEffectString()
	{
		return string.Empty;
	}
}
