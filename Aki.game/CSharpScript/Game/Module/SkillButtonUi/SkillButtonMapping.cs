using System.Collections.Generic;

namespace CSharpScript.Game.Module.SkillButtonUi;

public class SkillButtonMapping<T>
{
	private readonly Dictionary<T, HashSet<SkillButtonData>> SkillButtonMap = new Dictionary<T, HashSet<SkillButtonData>>();

	public void Add(IEnumerable<T> keys, SkillButtonData skillButtonData)
	{
		foreach (T key in keys)
		{
			if (SkillButtonMap.TryGetValue(key, out HashSet<SkillButtonData> value))
			{
				value.Add(skillButtonData);
				continue;
			}
			value = new HashSet<SkillButtonData>();
			value.Add(skillButtonData);
			SkillButtonMap[key] = value;
		}
	}

	public void AddSingle(T key, SkillButtonData skillButtonData)
	{
		if (SkillButtonMap.TryGetValue(key, out HashSet<SkillButtonData> value))
		{
			value.Add(skillButtonData);
			return;
		}
		value = new HashSet<SkillButtonData>();
		value.Add(skillButtonData);
		SkillButtonMap[key] = value;
	}

	public void RemoveSingle(T key, SkillButtonData skillButtonData)
	{
		if (SkillButtonMap.TryGetValue(key, out HashSet<SkillButtonData> value))
		{
			value.Remove(skillButtonData);
		}
	}

	public HashSet<SkillButtonData>? Get(T key)
	{
		if (!SkillButtonMap.TryGetValue(key, out HashSet<SkillButtonData> value))
		{
			return null;
		}
		return value;
	}

	public void Clear()
	{
		SkillButtonMap.Clear();
	}
}
