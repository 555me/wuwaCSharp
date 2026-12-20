using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class MechaAttributeData
{
	private readonly Dictionary<int, Dictionary<int, int>> LevelBaseAttrMap = new Dictionary<int, Dictionary<int, int>>();

	private readonly Dictionary<int, Dictionary<int, int>> LevelAddAttrMap = new Dictionary<int, Dictionary<int, int>>();

	private int CurrentLevel = 1;

	public int GetAttrValueById(int attrId)
	{
		return GetAttrValueByLevel(CurrentLevel, attrId);
	}

	public int GetAttrValueByLevel(int level, int attrId)
	{
		return GetAttrBaseValueByLevel(level, attrId) + GetAttrAddValueByLevel(level, attrId);
	}

	public int GetAttrBaseValueByLevel(int level, int attrId)
	{
		return LevelBaseAttrMap.GetValueOrDefault(level)?.GetValueOrDefault(attrId) ?? 0;
	}

	public int GetAttrAddValueByLevel(int level, int attrId)
	{
		return LevelAddAttrMap.GetValueOrDefault(level)?.GetValueOrDefault(attrId) ?? 0;
	}

	public IReadOnlyDictionary<int, int>? GetBaseAttrMapByLevel(int level)
	{
		return LevelBaseAttrMap.GetValueOrDefault(level);
	}

	public void SetCurrentLevel(int level)
	{
		CurrentLevel = level;
	}

	public void SetLevelAttr(int level, IEnumerable<ArrayIntInt>? basePropList, IEnumerable<ArrayIntInt>? addPropList)
	{
		FillAttrMap(GetOrCreateLevelAttr(LevelBaseAttrMap, level), basePropList);
		FillAttrMap(GetOrCreateLevelAttr(LevelAddAttrMap, level), addPropList);
	}

	private static Dictionary<int, int> GetOrCreateLevelAttr(Dictionary<int, Dictionary<int, int>> levelAttrMap, int level)
	{
		if (!levelAttrMap.TryGetValue(level, out Dictionary<int, int> value))
		{
			value = (levelAttrMap[level] = new Dictionary<int, int>());
		}
		value.Clear();
		return value;
	}

	private static void FillAttrMap(Dictionary<int, int> attr, IEnumerable<ArrayIntInt>? propList)
	{
		if (propList == null)
		{
			return;
		}
		foreach (ArrayIntInt prop in propList)
		{
			attr[prop.Key] = prop.Value;
		}
	}

	public void ClearLevelAttr()
	{
		LevelBaseAttrMap.Clear();
		LevelAddAttrMap.Clear();
	}

	public void FillAllLevelAttrFromConfig(int modelId, int worldLevel)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MechaLevel> mechaLevelConfigList = MechaSystemConfig.Instance.GetMechaLevelConfigList(modelId);
		if (mechaLevelConfigList != null)
		{
			for (int i = 0; i < mechaLevelConfigList.Count; i++)
			{
				MechaLevel val = mechaLevelConfigList[i];
				int levelCap = val.LevelCap;
				int levelCap2 = ((worldLevel < 1) ? levelCap : Math.Min(levelCap, worldLevel));
				val = mechaLevelConfigList[i];
				FillLevelBaseAttrFromConfig(modelId, val.Level, MechaSystemConfig.Instance.GetPropertyGrowthConfig(levelCap2));
			}
		}
	}

	public void FillAllLevelAttrFromConfig(int modelId, Nullable growth)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MechaLevel> mechaLevelConfigList = MechaSystemConfig.Instance.GetMechaLevelConfigList(modelId);
		if (mechaLevelConfigList != null)
		{
			for (int i = 0; i < mechaLevelConfigList.Count; i++)
			{
				MechaLevel val = mechaLevelConfigList[i];
				FillLevelBaseAttrFromConfig(modelId, val.Level, growth);
			}
		}
	}

	public void FillLevelBaseAttrFromConfig(int modelId, int level, Nullable growth)
	{
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> orCreateLevelAttr = GetOrCreateLevelAttr(LevelBaseAttrMap, level);
		Dictionary<int, int> orCreateLevelAttr2 = GetOrCreateLevelAttr(LevelAddAttrMap, level);
		Nullable baseProperty = MechaSystemUtil.GetBaseProperty(modelId);
		if (!baseProperty.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("机甲Id", modelId);
			buffer[1] = ("等级", level);
			instance.Error((ELogModule)357, (ELogAuthor)98, "机甲找不到基础属性配置，属性算不出来", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		Nullable mechaLevelConfig = MechaSystemConfig.Instance.GetMechaLevelConfig(modelId, level);
		if (!mechaLevelConfig.HasValue)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("机甲Id", modelId);
			buffer2[1] = ("等级", level);
			instance2.Error((ELogModule)357, (ELogAuthor)98, "机甲找不到等级配置，属性算不出来", (ReadOnlySpan<(string, object)>)buffer2);
			return;
		}
		MechaLevel value;
		if (!growth.HasValue)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("机甲Id", modelId);
			buffer3[1] = ("等级", level);
			ref(string, object) reference = ref buffer3[2];
			value = mechaLevelConfig.Value;
			reference = ("战斗等级上限", value.LevelCap);
			instance3.Error((ELogModule)357, (ELogAuthor)98, "机甲找不到属性成长配置，属性算不出来", (ReadOnlySpan<(string, object)>)buffer3);
			return;
		}
		BaseProperty value2 = baseProperty.Value;
		int lifeMax = value2.LifeMax;
		MechaPropertyGrowth value3 = growth.Value;
		orCreateLevelAttr[2] = MulRatio(lifeMax, value3.LifeMaxRatio);
		value2 = baseProperty.Value;
		int atk = value2.Atk;
		value3 = growth.Value;
		orCreateLevelAttr[7] = MulRatio(atk, value3.AtkRatio);
		value2 = baseProperty.Value;
		int def = value2.Def;
		value3 = growth.Value;
		orCreateLevelAttr[10] = MulRatio(def, value3.DefRatio);
		FillDisplayBaseProperty(orCreateLevelAttr, baseProperty.Value);
		Dictionary<int, (int, int)> dictionary = new Dictionary<int, (int, int)>();
		Dictionary<int, (int, int)> dictionary2 = new Dictionary<int, (int, int)>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			value = mechaLevelConfig.Value;
			if (num2 >= value.GrowthPropLength)
			{
				break;
			}
			value = mechaLevelConfig.Value;
			AddGrowthProp(value.GrowthProp(num), dictionary, dictionary2);
			num++;
		}
		int num3 = 0;
		while (true)
		{
			int num4 = num3;
			value3 = growth.Value;
			if (num4 >= value3.GrowthPropLength)
			{
				break;
			}
			value3 = growth.Value;
			AddGrowthProp(value3.GrowthProp(num3), dictionary, dictionary2);
			num3++;
		}
		int key;
		(int, int) value4;
		foreach (KeyValuePair<int, (int, int)> item5 in dictionary)
		{
			item5.Deconstruct(out key, out value4);
			(int, int) tuple = value4;
			int key2 = key;
			int item = tuple.Item1;
			int item2 = tuple.Item2;
			long num5 = orCreateLevelAttr.GetValueOrDefault(key2, 0) + item;
			orCreateLevelAttr[key2] = (int)Math.Floor((float)(num5 * (10000 + item2)) * 0.0001f);
		}
		foreach (KeyValuePair<int, (int, int)> item6 in dictionary2)
		{
			item6.Deconstruct(out key, out value4);
			(int, int) tuple2 = value4;
			int key3 = key;
			int item3 = tuple2.Item1;
			int item4 = tuple2.Item2;
			int valueOrDefault = orCreateLevelAttr.GetValueOrDefault(key3, 0);
			orCreateLevelAttr2[key3] = (int)Math.Floor((float)item3 + (float)valueOrDefault * (float)item4 * 0.0001f);
		}
	}

	private static void FillDisplayBaseProperty(Dictionary<int, int> baseAttr, BaseProperty baseProperty)
	{
		SetBaseAttrIfNonZero(baseAttr, (EAttributeType)8, baseProperty.Crit);
		SetBaseAttrIfNonZero(baseAttr, (EAttributeType)9, baseProperty.CritDamage);
		SetBaseAttrIfNonZero(baseAttr, (EAttributeType)142, baseProperty.WeaknessMastery);
		SetBaseAttrIfNonZero(baseAttr, (EAttributeType)11, baseProperty.EnergyEfficiency);
		SetBaseAttrIfNonZero(baseAttr, (EAttributeType)141, baseProperty.BreakWeaknessRatio);
		SetBaseAttrIfNonZero(baseAttr, (EAttributeType)14, baseProperty.DamageChangeNormalSkill);
		SetBaseAttrIfNonZero(baseAttr, (EAttributeType)17, baseProperty.DamageChangeAuto);
		SetBaseAttrIfNonZero(baseAttr, (EAttributeType)18, baseProperty.DamageChangeCast);
		SetBaseAttrIfNonZero(baseAttr, (EAttributeType)19, baseProperty.DamageChangeUltra);
		SetBaseAttrIfNonZero(baseAttr, (EAttributeType)21, baseProperty.DamageChangePhys);
		SetBaseAttrIfNonZero(baseAttr, (EAttributeType)22, baseProperty.DamageChangeElement1);
		SetBaseAttrIfNonZero(baseAttr, (EAttributeType)23, baseProperty.DamageChangeElement2);
		SetBaseAttrIfNonZero(baseAttr, (EAttributeType)24, baseProperty.DamageChangeElement3);
		SetBaseAttrIfNonZero(baseAttr, (EAttributeType)25, baseProperty.DamageChangeElement4);
		SetBaseAttrIfNonZero(baseAttr, (EAttributeType)26, baseProperty.DamageChangeElement5);
		SetBaseAttrIfNonZero(baseAttr, (EAttributeType)27, baseProperty.DamageChangeElement6);
		SetBaseAttrIfNonZero(baseAttr, (EAttributeType)28, baseProperty.DamageResistancePhys);
		SetBaseAttrIfNonZero(baseAttr, (EAttributeType)29, baseProperty.DamageResistanceElement1);
		SetBaseAttrIfNonZero(baseAttr, (EAttributeType)30, baseProperty.DamageResistanceElement2);
		SetBaseAttrIfNonZero(baseAttr, (EAttributeType)31, baseProperty.DamageResistanceElement3);
		SetBaseAttrIfNonZero(baseAttr, (EAttributeType)32, baseProperty.DamageResistanceElement4);
		SetBaseAttrIfNonZero(baseAttr, (EAttributeType)33, baseProperty.DamageResistanceElement5);
		SetBaseAttrIfNonZero(baseAttr, (EAttributeType)34, baseProperty.DamageResistanceElement6);
		SetBaseAttrIfNonZero(baseAttr, (EAttributeType)35, baseProperty.HealChange);
	}

	private static void SetBaseAttrIfNonZero(Dictionary<int, int> baseAttr, EAttributeType attrType, int value)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected I4, but got Unknown
		if (value != 0)
		{
			baseAttr[(int)attrType] = value;
		}
	}

	private static void AddGrowthProp(Nullable growthProp, Dictionary<int, (int Value, int Ratio)> whiteGrowth, Dictionary<int, (int Value, int Ratio)> greenGrowth)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (growthProp.HasValue)
		{
			ConfigPropValue valueOrDefault = growthProp.GetValueOrDefault();
			Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(valueOrDefault.Id);
			int num;
			if (!propertyIndexInfo.HasValue)
			{
				num = 0;
			}
			else
			{
				PropertyIndex valueOrDefault2 = propertyIndexInfo.GetValueOrDefault();
				num = valueOrDefault2.ConvertToWhiteId;
			}
			int num2 = num;
			bool flag = num2 != 0;
			int key = (flag ? num2 : valueOrDefault.Id);
			Dictionary<int, (int Value, int Ratio)> dictionary = (flag ? greenGrowth : whiteGrowth);
			(int, int) valueOrDefault3 = dictionary.GetValueOrDefault(key, (0, 0));
			int item = valueOrDefault3.Item1;
			int item2 = valueOrDefault3.Item2;
			dictionary[key] = (valueOrDefault.IsRatio ? (item, item2 + (int)Math.Floor(valueOrDefault.Value)) : (item + (int)valueOrDefault.Value, item2));
		}
	}

	private static int MulRatio(int baseValue, int ratio)
	{
		return (int)Math.Floor((float)baseValue * (float)ratio * 0.0001f);
	}

	public void Clear()
	{
		LevelBaseAttrMap.Clear();
		LevelAddAttrMap.Clear();
	}
}
