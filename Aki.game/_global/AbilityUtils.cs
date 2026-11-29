using Aki.Protocol;

public class AbilityUtils
{
	public static T GetLevelValue<T>(T[]? array, int level, T defaultValueIfNotFound)
	{
		if (array == null || array.Length == 0)
		{
			return defaultValueIfNotFound;
		}
		if (level >= 1 && level - 1 < array.Length)
		{
			return array[level - 1];
		}
		if (level == 0)
		{
			return array[0];
		}
		return array[^1];
	}

	public static double GetArrayValue(double[]? array, int index, double defaultValueIfNotFound)
	{
		if (array == null || array.Length == 0 || index < 0)
		{
			return defaultValueIfNotFound;
		}
		if (index < array.Length)
		{
			return array[index];
		}
		return array[^1];
	}

	public static float GetAttrValue(IAttributeSet? attrSet, EAttributeType attrId, EAttributeBasedFloatCalculationType attrCalcPolicy)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (attrSet == null)
		{
			return 0f;
		}
		return attrCalcPolicy switch
		{
			EAttributeBasedFloatCalculationType.BonusValue => attrSet.GetCurrentValue(attrId) - attrSet.GetBaseValue(attrId), 
			EAttributeBasedFloatCalculationType.CurrentValue => attrSet.GetCurrentValue(attrId), 
			_ => attrSet.GetBaseValue(attrId), 
		};
	}

	public static void SetSpecialEnergyAttrValue(int entityId, int attrId, float value)
	{
		if (CharacterAttributeTypes.specialEnergyIds.Contains((EAttributeType)attrId))
		{
			BaseAttributeComponent component = EntitySystem.Instance.GetComponent<BaseAttributeComponent>(entityId);
			if (component != null && ((EntityComponent)component).Valid)
			{
				component.SetBaseValue((EAttributeType)attrId, value);
			}
		}
	}

	public static bool ModifyFuLuoLuoSpecialEnergy(Entity target, int energyType)
	{
		SpecialSkillBase specialSkillBase = ((target == null) ? null : target.GetComponent<CharacterSpecialSkillComponent>()?.SpecialSkill);
		if (specialSkillBase == null)
		{
			return false;
		}
		if (specialSkillBase is SpecialSkillFuLuoLuo specialSkillFuLuoLuo)
		{
			if (energyType == 0)
			{
				specialSkillFuLuoLuo.RemoveSpecialEnergy();
			}
			else
			{
				specialSkillFuLuoLuo.AddSpecialEnergy(energyType);
			}
			return true;
		}
		return false;
	}

	public static int GetFuLuoLuoSpecialEnergyType(Entity target, int index)
	{
		SpecialSkillBase specialSkillBase = ((target == null) ? null : target.GetComponent<CharacterSpecialSkillComponent>()?.SpecialSkill);
		if (specialSkillBase == null)
		{
			return 0;
		}
		if (specialSkillBase is SpecialSkillFuLuoLuo specialSkillFuLuoLuo)
		{
			return specialSkillFuLuoLuo.GetSpecialEnergyType(index);
		}
		return 0;
	}
}
