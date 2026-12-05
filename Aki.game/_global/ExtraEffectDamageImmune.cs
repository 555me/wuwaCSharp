using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities;

public class ExtraEffectDamageImmune(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	private bool[] ImmuneElements = new bool[7];

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		for (int i = 0; i < extraEffectParameters_.Length; i++)
		{
			EElementType eElementType = (EElementType)int.Parse(extraEffectParameters_[i]);
			ImmuneElements[(int)eElementType] = true;
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		if (parameters.Length == 0 || !(parameters[0] is TDamageParam tDamageParam))
		{
			return false;
		}
		return ImmuneElements[(int)tDamageParam.Element];
	}

	public static bool ApplyEffects(RequirementPayload requirements, TDamageParam inputParam, SnapshotPayload snapshots)
	{
		CharacterBuffComponent ownerBuffComponent = snapshots.Attacker.OwnerBuffComponent;
		foreach (ExtraEffectDamageImmune item in snapshots.Target.OwnerBuffComponent.BuffEffectManager.FilterById<ExtraEffectDamageImmune>(EExtraEffectId.DamageImmune))
		{
			if (item.Check(requirements, ownerBuffComponent) == ((bool?)item.Execute(inputParam) == true))
			{
				return true;
			}
		}
		return false;
	}
}
