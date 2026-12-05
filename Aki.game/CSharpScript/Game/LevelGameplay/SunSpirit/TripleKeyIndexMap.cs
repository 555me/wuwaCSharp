using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.SunSpirit;

public class TripleKeyIndexMap<TK1, TK2, TK3, TV> : Dictionary<TK1, Dictionary<TK2, Dictionary<TK3, TV>>>
{
	public TV? GetVal(TK1 key1, TK2 key2, TK3 key3)
	{
		if (TryGetValue(key1, out Dictionary<TK2, Dictionary<TK3, TV>> value) && value.TryGetValue(key2, out var value2) && value2.TryGetValue(key3, out var value3))
		{
			return value3;
		}
		return default;
	}

	public void SetVal(TK1 key1, TK2 key2, TK3 key3, TV val)
	{
		if (!TryGetValue(key1, out Dictionary<TK2, Dictionary<TK3, TV>> value))
		{
			value = (base[key1] = new Dictionary<TK2, Dictionary<TK3, TV>>());
		}
		if (!value.TryGetValue(key2, out var value2))
		{
			value2 = (value[key2] = new Dictionary<TK3, TV>());
		}
		value2[key3] = val;
	}

	public void DelVal(TK1 key1, TK2 key2, TK3 key3)
	{
		if (TryGetValue(key1, out Dictionary<TK2, Dictionary<TK3, TV>> value) && value.TryGetValue(key2, out var value2))
		{
			value2.Remove(key3);
			if (value2.Count == 0)
			{
				value.Remove(key2);
			}
			if (value.Count == 0)
			{
				Remove(key1);
			}
		}
	}

	public bool HasVal(TK1 key1, TK2 key2, TK3 key3)
	{
		if (TryGetValue(key1, out Dictionary<TK2, Dictionary<TK3, TV>> value) && value.TryGetValue(key2, out var value2))
		{
			return value2.ContainsKey(key3);
		}
		return false;
	}

	public Dictionary<TK3, TV>? GetValMap(TK1 key1, TK2 key2)
	{
		if (TryGetValue(key1, out Dictionary<TK2, Dictionary<TK3, TV>> value) && value.TryGetValue(key2, out var value2))
		{
			return value2;
		}
		return null;
	}
}
