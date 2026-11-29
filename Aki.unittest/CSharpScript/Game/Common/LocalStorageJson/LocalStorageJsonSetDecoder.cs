using System;
using System.Collections.Generic;
using System.Text.Json;
using CSharpScript.Game.Module.WorldMap;

namespace CSharpScript.Game.Common.LocalStorageJson;

internal static class LocalStorageJsonSetDecoder
{
	public static bool TryDecode<T>(JsonElement contentArray, Type targetType, JsonSerializerOptions elementOptions, out T? result)
	{
		if (targetType == typeof(HashSet<EMapNoteId>))
		{
			result = (T)(object)DecodeHashSet<EMapNoteId>(contentArray, elementOptions);
			return true;
		}
		if (targetType == typeof(HashSet<int>))
		{
			result = (T)(object)DecodeHashSet<int>(contentArray, elementOptions);
			return true;
		}
		result = default;
		return false;
	}

	private static HashSet<TElement> DecodeHashSet<TElement>(JsonElement contentArray, JsonSerializerOptions elementOptions)
	{
		HashSet<TElement> hashSet = new HashSet<TElement>();
		foreach (JsonElement item in contentArray.EnumerateArray())
		{
			TElement val = item.Deserialize<TElement>(elementOptions);
			if (val != null)
			{
				hashSet.Add(val);
			}
		}
		return hashSet;
	}
}
