using System;

public class DamageAmplifyOnHit : BuffEffect, IStaticVariableResetter
{
	public float Value;

	public static float TempModifiedResult;

	static DamageAmplifyOnHit()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public DamageAmplifyOnHit(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		Value = AbilityUtils.GetLevelValue(parameters.ExtraEffectGrowParameters1, Level, 0f);
	}

	public override object? OnExecute(params object[] parameters)
	{
		return Value * (float)(Buff?.StackCount ?? 1);
	}

	public static float ApplyEffects(RequirementPayload requirements, SnapshotPayload snapshots)
	{
		CharacterBuffComponent? ownerBuffComponent = snapshots.Attacker.OwnerBuffComponent;
		CharacterBuffComponent ownerBuffComponent2 = snapshots.Target.OwnerBuffComponent;
		float num = 0f;
		foreach (DamageAmplifyOnHit item in ownerBuffComponent.BuffEffectManager.FilterById<DamageAmplifyOnHit>(EExtraEffectId.DamageAmplifyOnHit))
		{
			if (item.Check(requirements, ownerBuffComponent2) && item.Execute() is float num2)
			{
				num += num2;
			}
		}
		return num;
	}

	public override string GetDebugEffectString()
	{
		return string.Empty;
	}

	public static void CreateStaticDefaultValue()
	{
		TempModifiedResult = 0f;
	}

	public static void ResetStaticDefaultValue()
	{
		TempModifiedResult = 0f;
	}
}
