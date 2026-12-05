using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato;

public static class KurotatoUtil
{
	public static string GetEffectDescription(IReadOnlyList<int> effectIdList)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		foreach (int effectId in effectIdList)
		{
			KurotatoEffect value = KurotatoConfig.Instance.GetEffectById(effectId).Value;
			list.Add(value.Desc);
		}
		return string.Join("\n", list);
	}

	public static List<string> GetEffectDescriptionLines(IReadOnlyList<int> effectIdList)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		foreach (int effectId in effectIdList)
		{
			KurotatoEffect value = KurotatoConfig.Instance.GetEffectById(effectId).Value;
			list.Add(value.Desc);
		}
		return list;
	}

	public static string GetPropertyShowValue(int propertyId, float value)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		KurotatoProperty value2 = KurotatoConfig.Instance.GetPropertyById(propertyId).Value;
		int precision = value2.Precision;
		float factor = (float)Math.Pow(10.0, precision);
		return (EKurotatoPropertyShowType)value2.ShowType switch
		{
			EKurotatoPropertyShowType.WPercent => CeilToPrecision(value / 100f) + "%", 
			EKurotatoPropertyShowType.Percent => CeilToPrecision(value) + "%", 
			_ => CeilToPrecision(value), 
		};
		string CeilToPrecision(float n)
		{
			return (Math.Ceiling(n * factor) / (double)factor).ToString("F" + precision);
		}
	}

	public static void SetAttrValueColor(UUIText text, float value, float? baseValue)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (baseValue.HasValue && value > baseValue.Value)
		{
			((UUIItem)text).SetColor(FColor.FromHex("#31dea7"));
		}
		else if (baseValue.HasValue && value < baseValue.Value)
		{
			((UUIItem)text).SetColor(FColor.FromHex("#f53864"));
		}
		else
		{
			((UUIItem)text).SetColor(FColor.FromHex("#ffffff"));
		}
	}

	public static void ApplyAttrColor(UUIText text, float rawValue, float? baseValue, bool isLocked)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (isLocked)
		{
			((UUIItem)text).SetColor(FColor.FromHex("#ffffff"));
		}
		else
		{
			SetAttrValueColor(text, rawValue, baseValue);
		}
	}

	public static string WrapAttrValueColor(string valueStr, float currentValue, float baseValue)
	{
		if (currentValue > baseValue)
		{
			return $"<color={"#31dea7"}>{valueStr}</color>";
		}
		if (currentValue < baseValue)
		{
			return $"<color={"#f53864"}>{valueStr}</color>";
		}
		return valueStr;
	}

	public static List<IKurotatoAttrDisplay> GetItemAttrDisplayList(IReadOnlyList<int> effectIdList, bool colorCompare = false, bool showName = true, bool colorBySign = false)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		List<IKurotatoAttrDisplay> list = new List<IKurotatoAttrDisplay>();
		KurotatoConfig instance = KurotatoConfig.Instance;
		foreach (int effectId in effectIdList)
		{
			Nullable effectById = instance.GetEffectById(effectId);
			if (!effectById.HasValue)
			{
				continue;
			}
			KurotatoEffect value = effectById.Value;
			if (value.DisableShow == 1 || value.Type != "ModifyProp")
			{
				continue;
			}
			string param = value.Param1 ?? "";
			string param2 = value.Param2 ?? "";
			string text = ParseParamValue(param, "Prop");
			string s = ParseParamValue(param2, "Amount");
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			Nullable propertyByName = instance.GetPropertyByName(text);
			if (propertyByName.HasValue)
			{
				KurotatoProperty value2 = propertyByName.Value;
				float result = 0f;
				float.TryParse(s, out result);
				string text2 = ConfigMultiTextLang.GetLocalTextNew(value2.ShowName, (string)null) ?? value2.ShowName;
				string propertyShowValue = GetPropertyShowValue(value2.Id, Math.Abs(result));
				string text3 = GetItemAttrValueStr(result, propertyShowValue, colorBySign);
				if (!colorBySign & colorCompare)
				{
					text3 = WrapAttrValueColor(text3, result, value2.BasicValue);
				}
				string text4 = (showName ? (text2 + " " + text3) : text3);
				list.Add(new KurotatoAttrDisplay
				{
					Icon = value2.Icon,
					Text = text4,
					PropertyId = value2.Id
				});
			}
		}
		return list;
	}

	private static string GetItemAttrValueStr(float amount, string showValue, bool colorBySign)
	{
		if (!colorBySign)
		{
			return ((amount >= 0f) ? "+" : "-") + showValue;
		}
		if (amount > 0f)
		{
			return $"<color={"#31dea7"}>{showValue}</color>";
		}
		if (amount < 0f)
		{
			return $"<color={"#f53864"}>-{showValue}</color>";
		}
		return showValue;
	}

	public static List<IKurotatoAttrDisplay> GetItemAttrPreviewList(IReadOnlyList<int> effectIdList)
	{
		List<IKurotatoAttrDisplay> list = new List<IKurotatoAttrDisplay>();
		foreach (IKurotatoAttrDisplay itemAttrDisplay in GetItemAttrDisplayList(effectIdList, colorCompare: false, showName: false))
		{
			list.Add(new KurotatoAttrDisplay
			{
				Icon = itemAttrDisplay.Icon,
				Text = WrapPreviewSignColor(itemAttrDisplay.Text),
				PropertyId = itemAttrDisplay.PropertyId
			});
		}
		return list;
	}

	private static string WrapPreviewSignColor(string signedValueStr)
	{
		string value = (signedValueStr.StartsWith("-") ? "#f53864" : "#31dea7");
		return $"<color={value}>{signedValueStr}</color>";
	}

	public static List<(int PropertyId, int LockValue)> GetItemAttrLockPreviewList(IReadOnlyList<int> effectIdList)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		List<(int, int)> list = new List<(int, int)>();
		KurotatoConfig instance = KurotatoConfig.Instance;
		foreach (int effectId in effectIdList)
		{
			Nullable effectById = instance.GetEffectById(effectId);
			if (!effectById.HasValue)
			{
				continue;
			}
			KurotatoEffect value = effectById.Value;
			if (value.DisableShow == 1 || value.Type != "LockProp")
			{
				continue;
			}
			string text = ParseParamValue(value.Param1 ?? "", "Prop");
			string s = ParseParamValue(value.Param2 ?? "", "Value");
			if (!string.IsNullOrEmpty(text))
			{
				Nullable propertyByName = instance.GetPropertyByName(text);
				if (propertyByName.HasValue)
				{
					KurotatoProperty value2 = propertyByName.Value;
					int.TryParse(s, out var result);
					list.Add((value2.Id, result));
				}
			}
		}
		return list;
	}

	public static string GetCardDesc(string desc, IReadOnlyList<string> descParams, int weaponId = 0, int weaponIncId = 0, bool colorCompare = false)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(desc))
		{
			return "";
		}
		string text = ConfigMultiTextLang.GetLocalTextNew(desc, (string)null) ?? "";
		List<string> list = new List<string>();
		foreach (string descParam in descParams)
		{
			if (descParam.StartsWith("GS"))
			{
				int num = int.Parse(descParam.Substring(2));
				Nullable formulaById = KurotatoConfig.Instance.GetFormulaById(num);
				int num2;
				if (!formulaById.HasValue)
				{
					num2 = 0;
				}
				else
				{
					KurotatoFormula valueOrDefault = formulaById.GetValueOrDefault();
					num2 = valueOrDefault.Precision;
				}
				int num3 = num2;
				float formulaResult = KurotatoFormulaUtil.GetFormulaResult(num, weaponId, weaponIncId);
				string text2 = ((num3 > 0) ? formulaResult.ToString("F" + num3) : formulaResult.ToString());
				if (colorCompare && weaponIncId > 0)
				{
					float formulaResult2 = KurotatoFormulaUtil.GetFormulaResult(num, weaponId);
					if (formulaResult > formulaResult2)
					{
						list.Add($"<color={"#31dea7"}>{text2}</color>");
					}
					else if (formulaResult < formulaResult2)
					{
						list.Add($"<color={"#f53864"}>{text2}</color>");
					}
					else
					{
						list.Add(text2);
					}
				}
				else
				{
					list.Add(text2);
				}
			}
			else if (descParam.StartsWith("TB"))
			{
				int propertyId = int.Parse(descParam.Substring(2));
				Nullable propertyById = KurotatoConfig.Instance.GetPropertyById(propertyId);
				object value;
				KurotatoProperty val;
				if (!propertyById.HasValue)
				{
					value = null;
				}
				else
				{
					val = propertyById.GetValueOrDefault();
					value = val.Icon;
				}
				string item;
				if (string.IsNullOrEmpty((string?)value))
				{
					item = "";
				}
				else
				{
					val = propertyById.Value;
					item = "<texture=" + val.Icon + ",0.3/>";
				}
				list.Add(item);
			}
			else
			{
				list.Add(descParam);
			}
		}
		return StringUtils.Format(text, list.ToArray());
	}

	public static List<IKurotatoAttrDisplay> GetWeaponPropertyDisplayList(IReadOnlyList<int> showPropertyIds, int weaponId, int weaponIncId = 0)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		List<IKurotatoAttrDisplay> list = new List<IKurotatoAttrDisplay>();
		KurotatoConfig instance = KurotatoConfig.Instance;
		Nullable weaponGroupConfigByWeaponId = instance.GetWeaponGroupConfigByWeaponId(weaponId);
		foreach (int showPropertyId in showPropertyIds)
		{
			Nullable propertyById = instance.GetPropertyById(showPropertyId);
			if (!propertyById.HasValue)
			{
				continue;
			}
			KurotatoProperty value = propertyById.Value;
			string weaponPropertyDesc = value.WeaponPropertyDesc;
			if (string.IsNullOrEmpty(weaponPropertyDesc))
			{
				continue;
			}
			List<string> list2 = new List<string>();
			foreach (string item in value.WeaponPropertyDescParamIter())
			{
				list2.Add(item);
			}
			if (ShouldHideWeaponPropertyByFormulaZero(value.Id, list2, weaponId, weaponIncId))
			{
				continue;
			}
			string text = GetCardDesc(weaponPropertyDesc, list2, weaponId, weaponIncId, colorCompare: true);
			if (value.Id == 136 && weaponGroupConfigByWeaponId.HasValue)
			{
				KurotatoWeaponGroup value2 = weaponGroupConfigByWeaponId.Value;
				string weaponTypeDescSuffixByWeaponType = GetWeaponTypeDescSuffixByWeaponType((EKurotatoWeaponType)value2.Type);
				if (!string.IsNullOrEmpty(weaponTypeDescSuffixByWeaponType))
				{
					text = text + " " + weaponTypeDescSuffixByWeaponType;
				}
			}
			list.Add(new KurotatoAttrDisplay
			{
				Icon = value.Icon,
				Text = text,
				PropertyId = value.Id
			});
		}
		return list;
	}

	private static bool ShouldHideWeaponPropertyByFormulaZero(int propertyId, IReadOnlyList<string> descParams, int weaponId, int weaponIncId)
	{
		if ((uint)(propertyId - 139) > 1u && propertyId != 151)
		{
			return false;
		}
		if (descParams.Count != 1)
		{
			return false;
		}
		string text = descParams[0];
		if (string.IsNullOrEmpty(text) || !text.StartsWith("GS"))
		{
			return false;
		}
		return KurotatoFormulaUtil.GetFormulaResult(int.Parse(text.Substring(2)), weaponId, weaponIncId) == 0f;
	}

	private static string GetWeaponTypeDescSuffixByWeaponType(EKurotatoWeaponType weaponGroupType)
	{
		return weaponGroupType switch
		{
			EKurotatoWeaponType.Melee => ConfigMultiTextLang.GetLocalTextNew("KurotatoWeaponType_1", (string)null) ?? "", 
			EKurotatoWeaponType.Ranged => ConfigMultiTextLang.GetLocalTextNew("KurotatoWeaponType_2", (string)null) ?? "", 
			_ => "", 
		};
	}

	private static string ParseParamValue(string param, string key)
	{
		if (string.IsNullOrEmpty(param))
		{
			return "";
		}
		string text = key + ":";
		if (param.StartsWith(text))
		{
			return param.Substring(text.Length);
		}
		return "";
	}
}
