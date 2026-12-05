using System.Collections.Generic;
using Aki.Protocol;

public class SpecialEnergyModifier : BuffEffect
{
	protected HashSet<int>? ModifyEnergy;

	protected float Percent;

	public SpecialEnergyModifier(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ != null && extraEffectParameters_.Length != 0)
		{
			string[] array = extraEffectParameters_[0].Split('#');
			ModifyEnergy = new HashSet<int>();
			for (int i = 0; i < array.Length; i++)
			{
				ModifyEnergy.Add(int.Parse(array[i]));
			}
			Percent = AbilityUtils.GetLevelValue(parameters.ExtraEffectGrowParameters1, Level, 0f);
		}
	}

	public override void OnCreated()
	{
	}

	public override void OnRemoved(bool bPremature)
	{
	}

	public override object? OnExecute(params object[] parameters)
	{
		if (parameters.Length == 0)
		{
			return 0f;
		}
		int item = (int)parameters[0];
		if (ModifyEnergy == null || !ModifyEnergy.Contains(item))
		{
			return 0f;
		}
		return Percent * (float)(Buff?.StackCount ?? 1);
	}

	public override string GetDebugEffectString()
	{
		if (ModifyEnergy != null)
		{
			return $"结算特殊能量获取系数加成:生效能量ID{string.Join(",", ModifyEnergy)}, 加成系数{Percent}";
		}
		return "";
	}

	public static float ApplyEffects(Entity? attacker, BaseBuffComponent buffComp, EAttributeType attrId, RequirementPayload requirements)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected I4, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected I4, but got Unknown
		CharacterBuffComponent characterBuffComponent = ((attacker != null) ? attacker.GetComponent<CharacterBuffComponent>() : null);
		ExtraEffectManager extraEffectManager = characterBuffComponent?.BuffEffectManager;
		if (extraEffectManager == null)
		{
			return 0f;
		}
		float num = 0f;
		foreach (SpecialEnergyModifier item in extraEffectManager.FilterById<SpecialEnergyModifier>(EExtraEffectId.SpecialEnergyModifier))
		{
			if (item.Check(requirements, buffComp))
			{
				num += (float)(item.Execute((int)attrId) ?? ((object)0f));
			}
		}
		if (characterBuffComponent != null && characterBuffComponent.IsRoleBuffComponent() && characterBuffComponent is RoleBuffComponent roleBuffComponent && roleBuffComponent.HasBuffAuthority())
		{
			PlayerBuffComponent formationBuffComp = roleBuffComponent.GetFormationBuffComp();
			if (formationBuffComp?.BuffEffectManager != null)
			{
				foreach (SpecialEnergyModifier item2 in formationBuffComp.BuffEffectManager.FilterById<SpecialEnergyModifier>(EExtraEffectId.SpecialEnergyModifier))
				{
					if (item2.Check(requirements, buffComp))
					{
						num += (float)(item2.Execute((int)attrId) ?? ((object)0f));
					}
				}
			}
		}
		return num;
	}
}
