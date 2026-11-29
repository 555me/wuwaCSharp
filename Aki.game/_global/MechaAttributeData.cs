using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class MechaAttributeData
{
	private readonly Dictionary<int, Dictionary<int, int>> LevelBaseAttrMap = new Dictionary<int, Dictionary<int, int>>();

	private readonly Dictionary<int, int> AddAttr = new Dictionary<int, int>();

	private int CurrentLevel = 1;

	public int GetAttrValueById(int attrId)
	{
		return GetAttrValueByLevel(CurrentLevel, attrId);
	}

	public int GetAttrValueByLevel(int level, int attrId)
	{
		return GetAttrBaseValueByLevel(level, attrId) + GetAttrAddValue(attrId);
	}

	public int GetAttrBaseValueByLevel(int level, int attrId)
	{
		return LevelBaseAttrMap.GetValueOrDefault(level)?.GetValueOrDefault(attrId) ?? 0;
	}

	public int GetAttrAddValue(int attrId)
	{
		return AddAttr.GetValueOrDefault(attrId, 0);
	}

	public IReadOnlyDictionary<int, int>? GetBaseAttrMapByLevel(int level)
	{
		return LevelBaseAttrMap.GetValueOrDefault(level);
	}

	public Dictionary<int, int> GetAddAttrMap()
	{
		return AddAttr;
	}

	public void SetCurrentLevel(int level)
	{
		CurrentLevel = level;
	}

	public void SetLevelBaseAttr(int level, IEnumerable<ArrayIntInt>? propList)
	{
		if (!LevelBaseAttrMap.TryGetValue(level, out Dictionary<int, int> value))
		{
			value = new Dictionary<int, int>();
			LevelBaseAttrMap[level] = value;
		}
		value.Clear();
		if (propList == null)
		{
			return;
		}
		foreach (ArrayIntInt prop in propList)
		{
			value[prop.Key] = prop.Value;
		}
	}

	public void RefreshAddAttr(IEnumerable<ArrayIntInt>? propList)
	{
		AddAttr.Clear();
		if (propList == null)
		{
			return;
		}
		foreach (ArrayIntInt prop in propList)
		{
			AddAttr[prop.Key] = prop.Value;
		}
	}

	public void ClearLevelBaseAttr()
	{
		LevelBaseAttrMap.Clear();
	}

	public void FillLevelBaseAttrFromConfig(int modelId, int level)
	{
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		if (!LevelBaseAttrMap.TryGetValue(level, out Dictionary<int, int> value))
		{
			value = new Dictionary<int, int>();
			LevelBaseAttrMap[level] = value;
		}
		value.Clear();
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
		MechaSystemConfig instance3 = MechaSystemConfig.Instance;
		MechaLevel value2 = mechaLevelConfig.Value;
		Nullable propertyGrowthConfig = instance3.GetPropertyGrowthConfig(value2.LevelCap);
		if (!propertyGrowthConfig.HasValue)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("机甲Id", modelId);
			buffer3[1] = ("等级", level);
			ref(string, object) reference = ref buffer3[2];
			value2 = mechaLevelConfig.Value;
			reference = ("战斗等级上限", value2.LevelCap);
			instance4.Error((ELogModule)357, (ELogAuthor)98, "机甲找不到属性成长配置，属性算不出来", (ReadOnlySpan<(string, object)>)buffer3);
			return;
		}
		Dictionary<int, int> dictionary = value;
		BaseProperty value3 = baseProperty.Value;
		int lifeMax = value3.LifeMax;
		MechaPropertyGrowth value4 = propertyGrowthConfig.Value;
		dictionary[2] = MulRatio(lifeMax, value4.LifeMaxRatio);
		Dictionary<int, int> dictionary2 = value;
		value3 = baseProperty.Value;
		int atk = value3.Atk;
		value4 = propertyGrowthConfig.Value;
		dictionary2[7] = MulRatio(atk, value4.AtkRatio);
		Dictionary<int, int> dictionary3 = value;
		value3 = baseProperty.Value;
		int def = value3.Def;
		value4 = propertyGrowthConfig.Value;
		dictionary3[10] = MulRatio(def, value4.DefRatio);
		Dictionary<int, (int, int)> dictionary4 = new Dictionary<int, (int, int)>();
		Dictionary<int, (int, int)> dictionary5 = new Dictionary<int, (int, int)>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			value2 = mechaLevelConfig.Value;
			if (num2 >= value2.GrowthPropLength)
			{
				break;
			}
			value2 = mechaLevelConfig.Value;
			AddGrowthProp(value2.GrowthProp(num), dictionary4, dictionary5);
			num++;
		}
		int num3 = 0;
		while (true)
		{
			int num4 = num3;
			value4 = propertyGrowthConfig.Value;
			if (num4 >= value4.GrowthPropLength)
			{
				break;
			}
			value4 = propertyGrowthConfig.Value;
			AddGrowthProp(value4.GrowthProp(num3), dictionary4, dictionary5);
			num3++;
		}
		int key;
		(int, int) value5;
		foreach (KeyValuePair<int, (int, int)> item5 in dictionary4)
		{
			item5.Deconstruct(out key, out value5);
			(int, int) tuple = value5;
			int key2 = key;
			int item = tuple.Item1;
			int item2 = tuple.Item2;
			long num5 = value.GetValueOrDefault(key2, 0) + item;
			value[key2] = (int)Math.Floor((float)(num5 * (10000 + item2)) * 0.0001f);
		}
		foreach (KeyValuePair<int, (int, int)> item6 in dictionary5)
		{
			item6.Deconstruct(out key, out value5);
			(int, int) tuple2 = value5;
			int key3 = key;
			int item3 = tuple2.Item1;
			int item4 = tuple2.Item2;
			int valueOrDefault = value.GetValueOrDefault(key3, 0);
			value[key3] = valueOrDefault + (int)Math.Floor((float)item3 + (float)valueOrDefault * (float)item4 * 0.0001f);
		}
	}

	private static void AddGrowthProp(Nullable growthProp, Dictionary<int, (int Value, int Ratio)> whiteGrowth, Dictionary<int, (int Value, int Ratio)> greenGrowth)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (growthProp.HasValue)
		{
			ConfigPropValue valueOrDefault = growthProp.GetValueOrDefault();
			bool flag = valueOrDefault.Id > 10000;
			int key = (flag ? (valueOrDefault.Id - 10000) : valueOrDefault.Id);
			Dictionary<int, (int Value, int Ratio)> dictionary = (flag ? greenGrowth : whiteGrowth);
			(int, int) valueOrDefault2 = dictionary.GetValueOrDefault(key, (0, 0));
			int item = valueOrDefault2.Item1;
			int item2 = valueOrDefault2.Item2;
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
		AddAttr.Clear();
	}
}
