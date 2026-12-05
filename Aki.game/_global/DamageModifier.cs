using System;
using Aki.Protocol;

public class DamageModifier : ModifierCalculator, IStaticVariableResetter
{
	public float Value;

	public static float TempModifiedResult;

	public bool ModifyTough;

	public bool UpperBound;

	private int ExecuteCount;

	private int ExecuteCountLimit;

	static DamageModifier()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public DamageModifier(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}

	protected override bool CheckAuthority()
	{
		return OwnerBuffComponent?.HasBuffAuthority() ?? false;
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		ModifyTough = extraEffectParameters_.Length > 3 && !string.IsNullOrEmpty(extraEffectParameters_[3]);
		if (ModifyTough)
		{
			CalculationPolicy = (ESnapCalculateType)int.Parse(extraEffectParameters_[3]);
			StackParam = new long[1];
			RefParam1 = ((extraEffectParameters_.Length > 4) ? float.Parse(extraEffectParameters_[4]) : 0f);
			if (extraEffectParameters_.Length > 5 && !string.IsNullOrEmpty(extraEffectParameters_[5]))
			{
				string[] array = extraEffectParameters_[5].Split('#');
				RefAttrId = (EAttributeType)int.Parse(array[0]);
				RefTargetType = (ESnapAttributeSourceType)int.Parse(array[1]);
				RefValueType = (EAttributeRefType)int.Parse(array[2]);
				RefParam2 = float.Parse(array[3]);
				ExecuteCountLimit = ((array.Length > 4) ? int.Parse(array[4]) : 0);
				ExecuteCount = 0;
			}
			if (extraEffectParameters_.Length > 6 && !string.IsNullOrEmpty(extraEffectParameters_[6]))
			{
				string[] array2 = extraEffectParameters_[6].Split('#');
				UpperBound = ((array2.Length > 2) ? int.Parse(array2[2]) : 0) == 1;
			}
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		if (parameters.Length < 2 || !(parameters[0] is SnapshotPayload snapshots) || !(parameters[1] is float num))
		{
			return -1f;
		}
		if (!ModifyTough || (ExecuteCount >= ExecuteCountLimit && ExecuteCountLimit > 0))
		{
			return -1f;
		}
		float num2 = CalculateValue(snapshots);
		if (UpperBound)
		{
			if (num2 < num)
			{
				ExecuteCount++;
				return num2;
			}
			return num;
		}
		ExecuteCount++;
		return num2;
	}

	private static DamageModifier? GetLatestModifier(BaseBuffComponent? victim, BaseBuffComponent attacker, RequirementPayload requirements)
	{
		if (victim == null || victim.BuffEffectManager == null)
		{
			return null;
		}
		DamageModifier result = null;
		foreach (DamageModifier item in victim.BuffEffectManager.FilterById<DamageModifier>(EExtraEffectId.DamageModify))
		{
			if (item.Check(requirements, attacker))
			{
				result = item;
			}
		}
		return result;
	}

	private static DamageModifier? CompareLatestModifier(DamageModifier? modifier1, DamageModifier? modifier2)
	{
		if (modifier1 == null || modifier1.Buff == null)
		{
			return modifier2;
		}
		if (modifier2 == null || modifier2.Buff == null)
		{
			return modifier1;
		}
		if (!(modifier1.Buff.CreateTimestamp > modifier2.Buff.CreateTimestamp))
		{
			return modifier2;
		}
		return modifier1;
	}

	public static float ApplyEffects(RequirementPayload requirements, SnapshotPayload snapshots, float toughResult)
	{
		CharacterBuffComponent ownerBuffComponent = snapshots.Attacker.OwnerBuffComponent;
		DamageModifier? latestModifier = GetLatestModifier(snapshots.Target.OwnerBuffComponent, ownerBuffComponent, requirements);
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(CreatureModel.Instance.GetPlayerId());
		DamageModifier latestModifier2 = GetLatestModifier((playerEntity != null) ? ((Entity)playerEntity).GetComponent<PlayerBuffComponent>() : null, ownerBuffComponent, requirements);
		DamageModifier damageModifier = CompareLatestModifier(latestModifier, latestModifier2);
		if (damageModifier == null)
		{
			return toughResult;
		}
		float num = (float)(damageModifier.Execute(snapshots, toughResult) ?? ((object)0f));
		if (!(num >= 0f))
		{
			return toughResult;
		}
		return num;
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
