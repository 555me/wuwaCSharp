using System;
using System.Collections;
using System.Collections.Generic;
using Aki.Common.Proxy;

public sealed class GameplayTagIdLookup(GameplayTagRuntimeTable table, bool allowOriginalNameRemap) : IReadOnlyDictionary<string, int>, IEnumerable<KeyValuePair<string, int>>, IEnumerable, IReadOnlyCollection<KeyValuePair<string, int>>
{
	private readonly Dictionary<string, int> NameToTagIdCache = new Dictionary<string, int>();

	private readonly HashSet<string> InvalidNames = new HashSet<string>();

	public int this[string key]
	{
		get
		{
			if (TryGetValue(key, out var value))
			{
				return value;
			}
			Log.Instance.Error((ELogModule)23, (ELogAuthor)64, "GameplayTag不存在，请检查GameplayTag设置", new ReadOnlySpan<(string, object)>(("TagName", (object)key)));
			return 0;
		}
	}

	public int Count => NameToTagIdCache.Count;

	public IEnumerable<int> Values
	{
		get
		{
			Log.Instance.Error((ELogModule)23, (ELogAuthor)64, "GameplayTagIdLookup按需构建，不支持遍历Values", default(ReadOnlySpan<(string, object)>));
			return Array.Empty<int>();
		}
	}

	public IEnumerable<string> Keys
	{
		get
		{
			Log.Instance.Error((ELogModule)23, (ELogAuthor)64, "GameplayTagIdLookup不存储字符串key，不支持遍历Keys", default(ReadOnlySpan<(string, object)>));
			return Array.Empty<string>();
		}
	}

	public bool TryGetValue(string key, out int value)
	{
		if (NameToTagIdCache.TryGetValue(key, out value))
		{
			return true;
		}
		if (InvalidNames.Contains(key))
		{
			value = 0;
			return false;
		}
		if (table.TryGetTagId(key, allowOriginalNameRemap, out value))
		{
			NameToTagIdCache[key] = value;
			return true;
		}
		InvalidNames.Add(key);
		return false;
	}

	public bool ContainsKey(string key)
	{
		int value;
		return TryGetValue(key, out value);
	}

	public IEnumerator<KeyValuePair<string, int>> GetEnumerator()
	{
		Log.Instance.Error((ELogModule)23, (ELogAuthor)64, "GameplayTagIdLookup不存储字符串key，不支持遍历", default(ReadOnlySpan<(string, object)>));
		return ((IEnumerable<KeyValuePair<string, int>>)Array.Empty<KeyValuePair<string, int>>()).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
