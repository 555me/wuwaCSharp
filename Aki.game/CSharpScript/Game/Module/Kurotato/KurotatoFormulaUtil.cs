using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Extension;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato;

public static class KurotatoFormulaUtil
{
	private const float PERMYRIAD_RATIO = 10000f;

	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyDictionary<int, Func<KurotatoWeapon, float>> WeaponBasicPropertyMap = new Dictionary<int, Func<KurotatoWeapon, float>>
	{
		{
			220,
			(KurotatoWeapon weapon) => weapon.AttackSpeedBasic
		},
		{
			136,
			(KurotatoWeapon weapon) => weapon.Attr136Basic
		},
		{
			139,
			(KurotatoWeapon weapon) => weapon.Attr139Basic
		},
		{
			140,
			(KurotatoWeapon weapon) => weapon.Attr140Basic
		},
		{
			151,
			(KurotatoWeapon weapon) => weapon.Attr151Basic
		}
	};

	private const float MinDivisor = 0.1f;

	public static float GetFormulaResult(int formulaId, int weaponId = 0, int weaponIncId = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		Nullable formulaById = KurotatoConfig.Instance.GetFormulaById(formulaId);
		if (!formulaById.HasValue)
		{
			return 0f;
		}
		KurotatoFormula value = formulaById.Value;
		float value2;
		switch ((EKurotatoFormulaType)value.Type)
		{
		case EKurotatoFormulaType.PropertyGet:
			value2 = CalcFormulaType1(value, weaponId, weaponIncId);
			break;
		case EKurotatoFormulaType.DamageCalc:
			value2 = CalcFormulaType2(value, weaponId);
			break;
		case EKurotatoFormulaType.DivideCalc:
			value2 = CalcFormulaType3(value, weaponId, weaponIncId);
			break;
		case EKurotatoFormulaType.MultiplyCalc:
			value2 = CalcFormulaType4(value, weaponId, weaponIncId);
			break;
		case EKurotatoFormulaType.MultiplyParamCalc:
			value2 = CalcFormulaType5(value, weaponId, weaponIncId);
			break;
		case EKurotatoFormulaType.MultiplyParamDivCalc:
			value2 = CalcFormulaType6(value, weaponId, weaponIncId);
			break;
		default:
			return 0f;
		}
		float num = ApplyLimit(value2, value);
		float num2 = (float)Math.Pow(10.0, value.Precision);
		return (float)(Math.Ceiling(num * num2) / (double)num2);
	}

	private static float ApplyLimit(float value, KurotatoFormula config)
	{
		EKurotatoFormulaLimitType limitType = (EKurotatoFormulaLimitType)config.LimitType;
		float num = value;
		if (limitType == EKurotatoFormulaLimitType.HasUpperLimit || limitType == EKurotatoFormulaLimitType.AllHasLimit)
		{
			num = Math.Min(num, config.UpperLimit);
		}
		if (limitType == EKurotatoFormulaLimitType.HasLowerLimit || limitType == EKurotatoFormulaLimitType.AllHasLimit)
		{
			num = Math.Max(num, config.LowerLimit);
		}
		return num;
	}

	public static float GetAttr(int attrType)
	{
		return KurotatoModel.Instance.BattleData.GetPlayerPropertyValue(attrType);
	}

	private static float GetWeaponEntityAttrValue(int attrType, int weaponIncId)
	{
		AKSC_Entity weaponEntity = GetWeaponEntity(weaponIncId);
		if (weaponEntity == null)
		{
			return 0f;
		}
		UKSC_SkillComp skillComp = weaponEntity.GetSkillComp();
		int? num;
		if (skillComp == null)
		{
			num = null;
		}
		else
		{
			UKSC_AttrSet attrSet_ = skillComp.AttrSet_;
			if (attrSet_ == null)
			{
				num = null;
			}
			else
			{
				TMap<EKSC_AttrType, int> attrs_ = attrSet_.Attrs_;
				num = ((attrs_ != null) ? DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)attrs_, (EKSC_AttrType)(byte)attrType) : ((int?)null));
			}
		}
		int? num2 = num;
		return num2.GetValueOrDefault();
	}

	private static float CalcFormulaType1(KurotatoFormula config, int weaponId, int weaponIncId)
	{
		float num = ResolvePropValue(config.Prop1, weaponId, weaponIncId) + ResolvePropValue(config.Prop2, weaponId, weaponIncId) + ResolvePropValue(config.Prop3, weaponId, weaponIncId);
		if (config.ParamInt1 == 0)
		{
			return num;
		}
		return num / (float)config.ParamInt1;
	}

	private static float ResolvePropValue(string prop, int weaponId, int weaponIncId)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(prop))
		{
			return 0f;
		}
		int num = prop.IndexOf(':');
		if (num < 0)
		{
			return 0f;
		}
		string propertyVarName = prop.Substring(0, num);
		string text = prop.Substring(num + 1);
		Nullable propertyByPropertyVarName = KurotatoConfig.Instance.GetPropertyByPropertyVarName(propertyVarName);
		if (!propertyByPropertyVarName.HasValue)
		{
			return 0f;
		}
		KurotatoProperty value = propertyByPropertyVarName.Value;
		int id = value.Id;
		return text switch
		{
			"R" => GetAttr(id), 
			"W" => GetWeaponEntityAttrValue(id, weaponIncId), 
			"WB" => GetWeaponBasicPropertyValue(id, weaponId), 
			_ => 0f, 
		};
	}

	private static float GetWeaponBasicPropertyValue(int propId, int weaponId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		Nullable propertyById = KurotatoConfig.Instance.GetPropertyById(propId);
		object obj;
		if (!propertyById.HasValue)
		{
			obj = null;
		}
		else
		{
			KurotatoProperty valueOrDefault = propertyById.GetValueOrDefault();
			obj = valueOrDefault.KSCBasePropertyVarName;
		}
		string text = (string)obj;
		if (string.IsNullOrEmpty(text))
		{
			return 0f;
		}
		Nullable weaponConfigByWeaponId = KurotatoConfig.Instance.GetWeaponConfigByWeaponId(weaponId);
		if (!weaponConfigByWeaponId.HasValue)
		{
			return 0f;
		}
		KurotatoWeapon value = weaponConfigByWeaponId.Value;
		if (WeaponBasicPropertyMap.TryGetValue(propId, out Func<KurotatoWeapon, float> value2))
		{
			return value2(value);
		}
		Nullable baseProperty = KurotatoConfig.Instance.GetBaseProperty(value.BasicProperty);
		if (!baseProperty.HasValue)
		{
			return 0f;
		}
		return GetKSCBasePropertyValue(baseProperty.Value, text);
	}

	private static float GetKSCBasePropertyValue(KSCBaseProperty baseProperty, string varName)
	{
		int num = default;
		if (baseProperty.TryGetMember(varName, ref num))
		{
			return num;
		}
		return 0f;
	}

	private static AKSC_Entity? GetWeaponEntity(int weaponIncId)
	{
		PotatoSubModel potatoSubModel = KuroSimpleCombatController.Instance.CurSubModel as PotatoSubModel;
		if (potatoSubModel?.WeaponKscEntityMap == null)
		{
			return null;
		}
		if (!potatoSubModel.WeaponKscEntityMap.TryGetValue(weaponIncId, out AKSC_Entity value))
		{
			return null;
		}
		return value;
	}

	private static float CalcFormulaType2(KurotatoFormula config, int weaponId)
	{
		float num = (float)config.ParamInt1 / 10000f;
		float num2 = (float)config.ParamInt2 / 10000f;
		float num3 = (float)config.ParamInt3 / 10000f;
		float num4 = (float)config.ParamInt4 / 10000f;
		float num5 = (float)config.ParamInt5 / 10000f;
		float num6 = (float)config.ParamInt6 / 10000f;
		float num7 = (float)config.ParamInt7 / 10000f;
		int paramInt = config.ParamInt8;
		int paramInt2 = config.ParamInt9;
		float num8 = GetAttrWithWeaponBasic((EKSC_AttrType)7);
		float num9 = GetAttrWithWeaponBasic((EKSC_AttrType)2);
		float num10 = GetAttrWithWeaponBasic((EKSC_AttrType)21);
		float num11 = GetAttrWithWeaponBasic((EKSC_AttrType)120);
		float num12 = GetAttrWithWeaponBasic((EKSC_AttrType)121);
		float num13 = GetAttrWithWeaponBasic((EKSC_AttrType)122);
		float num14 = GetAttrWithWeaponBasic((EKSC_AttrType)123);
		float num15 = GetAttrWithWeaponBasic((EKSC_AttrType)124);
		float num16 = GetAttrWithWeaponBasic((EKSC_AttrType)125);
		float num17 = GetAttrWithWeaponBasic((EKSC_AttrType)126);
		float num18 = GetAttrWithWeaponBasic((EKSC_AttrType)127);
		float num19 = GetAttrWithWeaponBasic((EKSC_AttrType)128);
		float num20 = GetAttrWithWeaponBasic((EKSC_AttrType)129);
		float num21 = GetAttrWithWeaponBasic((EKSC_AttrType)130);
		float num22 = GetAttrWithWeaponBasic((EKSC_AttrType)131);
		float num23 = GetAttrWithWeaponBasic((EKSC_AttrType)132);
		float num24 = 1f + num10 / 10000f;
		float num25 = num8 * num24 * num + num9 * num24 * num2 + num11 * (num24 + num16 / 10000f) * num3 + num12 * (num24 + num17 / 10000f) * num4 + num13 * (num24 + num18 / 10000f) * num5 + num14 * (num24 + num19 / 10000f) * num6 + num15 * num24 * num7;
		float num26 = 1f + ((1f + num21 / 10000f) * (1f + num23 / 10000f) - 1f) * (float)paramInt;
		float num27 = 1f + ((1f + num20 / 10000f) * (1f + num22 / 10000f) - 1f) * (float)paramInt2;
		return num25 * num26 * num27;
		float GetAttrWithWeaponBasic(EKSC_AttrType attrType)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected I4, but got Unknown
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected I4, but got Unknown
			return GetAttr((int)attrType) + GetWeaponBasicPropertyValue((int)attrType, weaponId);
		}
	}

	private static float CalcFormulaType3(KurotatoFormula config, int weaponId, int weaponIncId)
	{
		float num = ResolvePropValue(config.Prop1, weaponId, weaponIncId);
		float num2 = ResolvePropValue(config.Prop2, weaponId, weaponIncId);
		float num3 = Math.Max(1f + num2 / 10000f, 0.1f);
		return num / num3;
	}

	private static float CalcFormulaType4(KurotatoFormula config, int weaponId, int weaponIncId)
	{
		float num = ResolvePropValue(config.Prop1, weaponId, weaponIncId);
		float num2 = ResolvePropValue(config.Prop2, weaponId, weaponIncId);
		return num * (1f + num2 / 10000f);
	}

	private static float CalcFormulaType5(KurotatoFormula config, int weaponId, int weaponIncId)
	{
		return ResolvePropValue(config.Prop1, weaponId, weaponIncId) * (float)config.ParamInt1 / 10000f;
	}

	private static float CalcFormulaType6(KurotatoFormula config, int weaponId, int weaponIncId)
	{
		float num = ResolvePropValue(config.Prop1, weaponId, weaponIncId);
		if (config.ParamInt1 == 0)
		{
			return num;
		}
		float num2 = ResolvePropValue(config.Prop2, weaponId, weaponIncId);
		return num * (1f + num2 / (float)config.ParamInt1);
	}
}
