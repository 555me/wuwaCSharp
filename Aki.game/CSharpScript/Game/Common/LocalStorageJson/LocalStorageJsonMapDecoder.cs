using System;
using System.Collections.Generic;
using System.Text.Json;
using Aki.Game.Module.Chronicle;
using CSharpScript.Game.Module.SolarSchool;
using FilterDefine;

namespace CSharpScript.Game.Common.LocalStorageJson;

internal static class LocalStorageJsonMapDecoder
{
	public static bool TryDecode<T>(JsonElement contentArray, Type targetType, JsonSerializerOptions keyOptions, JsonSerializerOptions valueOptions, out T? result)
	{
		if (targetType == typeof(Dictionary<ESolarSchoolLocalRecordType, HashSet<int>>))
		{
			result = (T)(object)DecodeDictionary<ESolarSchoolLocalRecordType, HashSet<int>>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<EFunction, int>))
		{
			result = (T)(object)DecodeDictionary<EFunction, int>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<FilterDefine.EFilterType, List<int>>))
		{
			result = (T)(object)DecodeDictionary<FilterDefine.EFilterType, List<int>>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<int, bool>))
		{
			result = (T)(object)DecodeDictionary<int, bool>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<int, double>))
		{
			result = (T)(object)DecodeDictionary<int, double>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<int, float>))
		{
			result = (T)(object)DecodeDictionary<int, float>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<int, float[]>))
		{
			result = (T)(object)DecodeDictionary<int, float[]>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<int, AbyssDangoOwnerData>))
		{
			result = (T)(object)DecodeDictionary<int, AbyssDangoOwnerData>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<int, ChronicleRecentQuestRecord>))
		{
			result = (T)(object)DecodeDictionary<int, ChronicleRecentQuestRecord>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<int, AreaExplorePlayState>))
		{
			result = (T)(object)DecodeDictionary<int, AreaExplorePlayState>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<int, SolarSchoolActivityLocalData>))
		{
			result = (T)(object)DecodeDictionary<int, SolarSchoolActivityLocalData>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<int, SolarSchoolRedDotLocalData>))
		{
			result = (T)(object)DecodeDictionary<int, SolarSchoolRedDotLocalData>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<int, SolarSchoolSlotLocalData>))
		{
			result = (T)(object)DecodeDictionary<int, SolarSchoolSlotLocalData>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<int, LocalFriendApplication>))
		{
			result = (T)(object)DecodeDictionary<int, LocalFriendApplication>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<int, Dictionary<int, double>>))
		{
			result = (T)(object)DecodeDictionary<int, Dictionary<int, double>>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<int, Dictionary<int, AbyssDangoOwnerData>>))
		{
			result = (T)(object)DecodeDictionary<int, Dictionary<int, AbyssDangoOwnerData>>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<int, Dictionary<int, AreaExplorePlayState>>))
		{
			result = (T)(object)DecodeDictionary<int, Dictionary<int, AreaExplorePlayState>>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<int, Dictionary<int, HashSet<int>>>))
		{
			result = (T)(object)DecodeDictionary<int, Dictionary<int, HashSet<int>>>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<int, HashSet<int>>))
		{
			result = (T)(object)DecodeDictionary<int, HashSet<int>>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<int, List<int>>))
		{
			result = (T)(object)DecodeDictionary<int, List<int>>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<int, int>))
		{
			result = (T)(object)DecodeDictionary<int, int>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<int, int[]>))
		{
			result = (T)(object)DecodeDictionary<int, int[]>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<int, long>))
		{
			result = (T)(object)DecodeDictionary<int, long>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<int, string>))
		{
			result = (T)(object)DecodeDictionary<int, string>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<string, bool>))
		{
			result = (T)(object)DecodeDictionary<string, bool>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<string, FilterStorageData>))
		{
			result = (T)(object)DecodeDictionary<string, FilterStorageData>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<string, GamepadTypeUsage>))
		{
			result = (T)(object)DecodeDictionary<string, GamepadTypeUsage>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<string, LocalPlayerIpLevelData[]>))
		{
			result = (T)(object)DecodeDictionary<string, LocalPlayerIpLevelData[]>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<string, MarqueeStorageData>))
		{
			result = (T)(object)DecodeDictionary<string, MarqueeStorageData>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<string, RegionAndIpSt>))
		{
			result = (T)(object)DecodeDictionary<string, RegionAndIpSt>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<string, SortStorageData>))
		{
			result = (T)(object)DecodeDictionary<string, SortStorageData>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<string, IList<IList<string>>>))
		{
			result = (T)(object)DecodeDictionary<string, IList<IList<string>>>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<string, List<ActivityCacheData>>))
		{
			result = (T)(object)DecodeDictionary<string, List<ActivityCacheData>>(contentArray, keyOptions, valueOptions);
			return true;
		}
		if (targetType == typeof(Dictionary<string, int>))
		{
			result = (T)(object)DecodeDictionary<string, int>(contentArray, keyOptions, valueOptions);
			return true;
		}
		result = default;
		return false;
	}

	private static Dictionary<TKey, TValue> DecodeDictionary<TKey, TValue>(JsonElement contentArray, JsonSerializerOptions keyOptions, JsonSerializerOptions valueOptions) where TKey : notnull
	{
		Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>();
		foreach (JsonElement item in contentArray.EnumerateArray())
		{
			if (item.ValueKind != JsonValueKind.Array)
			{
				throw new JsonException("Map.Content 元素不是 [k,v] 数组");
			}
			using JsonElement.ArrayEnumerator arrayEnumerator2 = item.EnumerateArray().GetEnumerator();
			if (!arrayEnumerator2.MoveNext())
			{
				throw new JsonException("Map.Content 元素缺少 key");
			}
			TKey val = arrayEnumerator2.Current.Deserialize<TKey>(keyOptions);
			if (!arrayEnumerator2.MoveNext())
			{
				throw new JsonException("Map.Content 元素缺少 value");
			}
			TValue value = arrayEnumerator2.Current.Deserialize<TValue>(valueOptions);
			if (val != null)
			{
				dictionary[val] = value;
			}
		}
		return dictionary;
	}
}
