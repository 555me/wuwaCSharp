using System.Collections.Generic;

namespace CSharpScript.Game.Module.SkillButtonUi;

public class BehaviorButtonMapping<T> where T : notnull
{
	private readonly Dictionary<T, HashSet<BehaviorButtonData>> BehaviorButtonMap = new Dictionary<T, HashSet<BehaviorButtonData>>();

	public void Add(IEnumerable<T> keys, BehaviorButtonData skillButtonData)
	{
		foreach (T key in keys)
		{
			if (BehaviorButtonMap.TryGetValue(key, out HashSet<BehaviorButtonData> value))
			{
				value.Add(skillButtonData);
				continue;
			}
			value = new HashSet<BehaviorButtonData>();
			value.Add(skillButtonData);
			BehaviorButtonMap[key] = value;
		}
	}

	public void AddSingle(T key, BehaviorButtonData skillButtonData)
	{
		if (BehaviorButtonMap.TryGetValue(key, out HashSet<BehaviorButtonData> value))
		{
			value.Add(skillButtonData);
			return;
		}
		value = new HashSet<BehaviorButtonData>();
		value.Add(skillButtonData);
		BehaviorButtonMap[key] = value;
	}

	public HashSet<BehaviorButtonData>? Get(T key)
	{
		if (!BehaviorButtonMap.TryGetValue(key, out HashSet<BehaviorButtonData> value))
		{
			return null;
		}
		return value;
	}

	public IEnumerable<T> GetAllKey()
	{
		return BehaviorButtonMap.Keys;
	}

	public void Clear()
	{
		BehaviorButtonMap.Clear();
	}
}
