using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.SunSpirit;

public class DoubleKeyIndexSet<TK1, TK2, TV> : Dictionary<TK1, Dictionary<TK2, HashSet<TV>>>
{
	public void AddValToSet(TK1 key1, TK2 key2, TV val)
	{
		if (!TryGetValue(key1, out Dictionary<TK2, HashSet<TV>> value))
		{
			value = (base[key1] = new Dictionary<TK2, HashSet<TV>>());
		}
		if (!value.TryGetValue(key2, out var value2))
		{
			value2 = (value[key2] = new HashSet<TV>());
		}
		value2.Add(val);
	}

	public void DeleteValFromSet(TK1 key1, TK2 key2, TV val)
	{
		if (TryGetValue(key1, out Dictionary<TK2, HashSet<TV>> value) && value.TryGetValue(key2, out var value2))
		{
			value2.Remove(val);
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

	public HashSet<TV>? GetSet(TK1 key1, TK2 key2)
	{
		if (TryGetValue(key1, out Dictionary<TK2, HashSet<TV>> value) && value.TryGetValue(key2, out var value2))
		{
			return value2;
		}
		return null;
	}
}
