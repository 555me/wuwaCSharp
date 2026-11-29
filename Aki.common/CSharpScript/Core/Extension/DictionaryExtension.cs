using System.Collections.Generic;

namespace CSharpScript.Core.Extension;

public static class DictionaryExtension
{
	public static V? GetValueOrNull<K, V>(this IReadOnlyDictionary<K, V> dict, K key) where V : struct
	{
		if (dict.TryGetValue(key, out var value))
		{
			return value;
		}
		return null;
	}

	public static void AddRange<K, V>(this IDictionary<K, V> dict, IEnumerable<KeyValuePair<K, V>> items)
	{
		foreach (KeyValuePair<K, V> item in items)
		{
			dict[item.Key] = item.Value;
		}
	}
}
