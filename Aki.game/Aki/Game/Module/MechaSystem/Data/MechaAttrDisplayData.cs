using System;
using System.Globalization;
using System.Text;
using Aki.Config;
using Aki.Protocol;

namespace Aki.Game.Module.MechaSystem.Data;

public class MechaAttrDisplayData
{
	public required MechaBaseData MechaData { get; init; }

	public required bool IsBattleAttr { get; init; }

	public required int AttrId { get; init; }

	public required int Level { get; init; }

	public required bool DisplayBg { get; init; }

	public bool ExpandDescription { get; set; }

	public bool UseEntityAttr { get; init; }

	public (string, string, string) GetMechaAttributeItemInfo()
	{
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		int level = MechaData.GetLevel();
		string icon;
		string name;
		string item;
		if (!IsBattleAttr)
		{
			Nullable mechaAttrConfig = MechaSystemConfig.Instance.GetMechaAttrConfig(AttrId);
			if (!mechaAttrConfig.HasValue)
			{
				return (string.Empty, string.Empty, string.Empty);
			}
			MechaAttr valueOrDefault = mechaAttrConfig.GetValueOrDefault();
			icon = valueOrDefault.Icon;
			name = valueOrDefault.Name;
			EMechaAttrType attrId = (EMechaAttrType)AttrId;
			int showAttrValue = MechaData.GetShowAttrValue(attrId);
			int showAttrValueByLevel = MechaData.GetShowAttrValueByLevel(attrId, Level);
			int num = showAttrValueByLevel - showAttrValue;
			if (num != 0 && Level > level)
			{
				StringBuilder mechaAttrValueStringBuilder = GetMechaAttrValueStringBuilder(valueOrDefault, showAttrValue);
				if (valueOrDefault.IsNumber)
				{
					item = mechaAttrValueStringBuilder.Append(GetEnoughColorStr(isEnough: true, GetMechaAttrValueStringBuilder(valueOrDefault, num, withPositiveSign: true))).ToString();
				}
				else
				{
					StringBuilder mechaAttrValueStringBuilder2 = GetMechaAttrValueStringBuilder(valueOrDefault, showAttrValueByLevel);
					item = GetEnoughColorStr(isEnough: true, StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("MotorBike_Status_Speed_LvUp", (string)null), new string[2]
					{
						mechaAttrValueStringBuilder.ToString(),
						mechaAttrValueStringBuilder2.ToString()
					}));
				}
			}
			else
			{
				item = GetMechaAttrValueString(valueOrDefault, showAttrValueByLevel);
			}
		}
		else
		{
			Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(AttrId);
			if (!propertyIndexInfo.HasValue)
			{
				return (string.Empty, string.Empty, string.Empty);
			}
			PropertyIndex valueOrDefault2 = propertyIndexInfo.GetValueOrDefault();
			icon = valueOrDefault2.Icon;
			name = valueOrDefault2.Name;
			MechaAttributeData attributeData = MechaData.GetAttributeData();
			int attrValueByLevel = attributeData.GetAttrValueByLevel(level, AttrId);
			int attrValueByLevel2 = attributeData.GetAttrValueByLevel(Level, AttrId);
			int num2 = attrValueByLevel2 - attrValueByLevel;
			item = ((num2 == 0 || Level <= level) ? GetBattleAttrValueString(valueOrDefault2, attrValueByLevel2) : GetBattleAttrValueStringBuilder(valueOrDefault2, attrValueByLevel).Append(GetEnoughColorStr(isEnough: true, GetBattleAttrValueStringBuilder(valueOrDefault2, num2, withPositiveSign: true))).ToString());
		}
		return (icon, name, item);
	}

	public (string, string, string, string, string) GetMechaAttributeDetailItemInfo()
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Invalid comparison between Unknown and I4
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Invalid comparison between Unknown and I4
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Invalid comparison between Unknown and I4
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Invalid comparison between Unknown and I4
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Invalid comparison between Unknown and I4
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		string icon;
		string name;
		string item;
		string item2;
		string item3;
		if (!IsBattleAttr)
		{
			Nullable mechaAttrConfig = MechaSystemConfig.Instance.GetMechaAttrConfig(AttrId);
			if (mechaAttrConfig.HasValue)
			{
				MechaAttr valueOrDefault = mechaAttrConfig.GetValueOrDefault();
				icon = valueOrDefault.Icon;
				name = valueOrDefault.Name;
				item = string.Empty;
				item2 = valueOrDefault.Desc;
				EMechaAttrType attrId = (EMechaAttrType)AttrId;
				int showAttrValueByLevel = MechaData.GetShowAttrValueByLevel(attrId, Level);
				item3 = GetMechaAttrValueString(valueOrDefault, showAttrValueByLevel);
				goto IL_01a9;
			}
			return (string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
		}
		Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(AttrId);
		PropertyIndex valueOrDefault2;
		int num;
		int num2;
		if (propertyIndexInfo.HasValue)
		{
			valueOrDefault2 = propertyIndexInfo.GetValueOrDefault();
			icon = valueOrDefault2.Icon;
			name = valueOrDefault2.Name;
			item2 = valueOrDefault2.Dec;
			if (TryGetEntityBattleAttrValue(out var baseValue, out var addValue))
			{
				num = baseValue;
				num2 = addValue;
			}
			else
			{
				MechaAttributeData attributeData = MechaData.GetAttributeData();
				num = attributeData.GetAttrBaseValueByLevel(Level, AttrId);
				num2 = attributeData.GetAttrAddValueByLevel(Level, AttrId);
			}
			EAttributeType val = (EAttributeType)AttrId;
			if ((int)val <= 7)
			{
				if ((int)val != 2 && (int)val != 7)
				{
					goto IL_0175;
				}
			}
			else if ((int)val != 10)
			{
				if ((int)val != 69)
				{
					goto IL_0175;
				}
				num = (num + num2) / 100;
				num2 = 0;
			}
			goto IL_017f;
		}
		return (string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
		IL_017f:
		item3 = GetBattleAttrValueString(valueOrDefault2, num);
		item = ((num2 != 0) ? GetEnoughColorStr(num2 > 0, GetBattleAttrValueStringBuilder(valueOrDefault2, num2, withPositiveSign: true)) : string.Empty);
		goto IL_01a9;
		IL_0175:
		num += num2;
		num2 = 0;
		goto IL_017f;
		IL_01a9:
		return (icon, name, item3, item, item2);
	}

	private bool TryGetEntityBattleAttrValue(out int baseValue, out int addValue)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		baseValue = 0;
		addValue = 0;
		if (!UseEntityAttr || Level != MechaData.GetLevel())
		{
			return false;
		}
		int entityRoleId = MechaData.GetEntityRoleId();
		if (entityRoleId <= 0)
		{
			return false;
		}
		SceneTeamItem sceneTeamItem = SceneTeamModel.Instance?.GetTeamItem(entityRoleId, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.ConfigId,
			OnlyMyRole = true,
			IncludeMecha = true
		});
		if (sceneTeamItem == null || sceneTeamItem.EntityHandle?.Valid != true)
		{
			return false;
		}
		WorldEntity? entity = sceneTeamItem.EntityHandle.Entity;
		BaseAttributeComponent baseAttributeComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseAttributeComponent>() : null);
		if (baseAttributeComponent == null)
		{
			return false;
		}
		EAttributeType attrId = (EAttributeType)AttrId;
		float baseValue2 = baseAttributeComponent.GetBaseValue(attrId);
		baseValue = (int)baseValue2;
		addValue = (int)(baseAttributeComponent.GetCurrentValue(attrId) - baseValue2);
		return true;
	}

	public static StringBuilder AppendMillisecond(StringBuilder stringBuilder, int millisecond, bool withPositiveSign = false)
	{
		int num = Math.Abs(millisecond);
		int value = num / 1000;
		int num2 = num % 1000;
		int num3 = num2 / 100;
		int num4 = num2 / 10 % 10;
		int num5 = num2 % 10;
		int num6;
		if (num5 != 0)
		{
			num6 = 3;
		}
		else
		{
			num6 = ((num4 != 0) ? 2 : ((num3 != 0) ? 1 : 0));
		}
		if (millisecond <= 0)
		{
			if (millisecond < 0)
			{
				stringBuilder.Append('-');
			}
		}
		else if (withPositiveSign)
		{
			stringBuilder.Append('+');
		}
		stringBuilder.Append(value);
		if (num6 > 0)
		{
			stringBuilder.Append(NumberFormatInfo.CurrentInfo.NumberDecimalSeparator).Append(num3);
			if (num6 > 1)
			{
				stringBuilder.Append(num4);
				if (num6 > 2)
				{
					stringBuilder.Append(num5);
				}
			}
		}
		return stringBuilder;
	}

	public static string GetMechaAttrValueString(MechaAttr config, int value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder mechaAttrValueStringBuilder = GetMechaAttrValueStringBuilder(config, value);
		if (!config.IsNumber)
		{
			return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("MotorBike_Status_Speed_Lv", (string)null), new string[1] { mechaAttrValueStringBuilder.ToString() });
		}
		return mechaAttrValueStringBuilder.ToString();
	}

	private static StringBuilder GetMechaAttrValueStringBuilder(MechaAttr config, int value, bool withPositiveSign = false)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = Math.Abs(value);
		if (value <= 0)
		{
			if (value < 0)
			{
				stringBuilder.Append('-');
			}
		}
		else if (withPositiveSign)
		{
			stringBuilder.Append('+');
		}
		if (config.IsPercent)
		{
			stringBuilder.Append(MathUtils.Instance.GetFloatPointFloorString((double)num / 100.0, 1)).Append('%');
		}
		else if (config.Id == 9)
		{
			AppendMillisecond(stringBuilder, num);
		}
		else
		{
			stringBuilder.Append(num);
		}
		if (!string.IsNullOrWhiteSpace(config.Suffix))
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(config.Suffix, (string)null);
			if (!string.IsNullOrWhiteSpace(localTextNew))
			{
				stringBuilder.Append(localTextNew);
			}
		}
		return stringBuilder;
	}

	public static string GetBattleAttrValueString(PropertyIndex config, int value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return GetBattleAttrValueStringBuilder(config, value).ToString();
	}

	private static StringBuilder GetBattleAttrValueStringBuilder(PropertyIndex config, int value, bool withPositiveSign = false)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = Math.Abs(value);
		if (value <= 0)
		{
			if (value < 0)
			{
				stringBuilder.Append('-');
			}
		}
		else if (withPositiveSign)
		{
			stringBuilder.Append('+');
		}
		if (config.IsPercent)
		{
			stringBuilder.Append(MathUtils.Instance.GetFloatPointFloorString((double)num / 100.0, 1)).Append('%');
		}
		else
		{
			stringBuilder.Append(num);
		}
		return stringBuilder;
	}

	private static string GetEnoughColorStr<T>(bool isEnough, T value)
	{
		return new StringBuilder().Append(isEnough ? "<color=#97ff86>" : "<color=#c25757>").Append(value).Append("</color>")
			.ToString();
	}
}
