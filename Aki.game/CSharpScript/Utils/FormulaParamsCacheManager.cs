using System;
using System.Collections.Generic;
using System.Text.Json;

namespace CSharpScript.Utils;

public class FormulaParamsCacheManager : IStaticVariableResetter
{
	private class CachedParamsEntry
	{
		public Dictionary<string, TFormulaValue> Params = new Dictionary<string, TFormulaValue>();

		public int RefCount;
	}

	private static Dictionary<string, CachedParamsEntry>? Cache;

	static FormulaParamsCacheManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Cache = new Dictionary<string, CachedParamsEntry>();
	}

	public static void ResetStaticDefaultValue()
	{
		Cache = null;
	}

	public static Dictionary<string, TFormulaValue> Acquire(string paramsRaw)
	{
		if (Cache.TryGetValue(paramsRaw, out CachedParamsEntry value))
		{
			value.RefCount++;
			return value.Params;
		}
		using JsonDocument jsonDocument = JsonDocument.Parse(paramsRaw);
		if (jsonDocument.RootElement.ValueKind != JsonValueKind.Object)
		{
			throw new Exception("Formula default params must be a JSON object");
		}
		Dictionary<string, TFormulaValue> dictionary = new Dictionary<string, TFormulaValue>();
		foreach (JsonProperty item in jsonDocument.RootElement.EnumerateObject())
		{
			dictionary[item.Name] = Formula.FromJsonElement(item.Value);
		}
		Cache[paramsRaw] = new CachedParamsEntry
		{
			Params = dictionary,
			RefCount = 1
		};
		return dictionary;
	}

	public static void Release(string paramsRaw)
	{
		if (Cache.TryGetValue(paramsRaw, out CachedParamsEntry value))
		{
			value.RefCount--;
			if (value.RefCount <= 0)
			{
				Cache.Remove(paramsRaw);
			}
		}
	}
}
