using System.Collections.Generic;

namespace CSharpScript.Game.Module.SkillButtonUi;

public class GamepadCustomButtonMapping<T>
{
	private readonly Dictionary<T, HashSet<GamepadCustomButtonData>> GamepadCustomButtonMap = new Dictionary<T, HashSet<GamepadCustomButtonData>>();

	public void Add(IEnumerable<T> keys, GamepadCustomButtonData GamepadCustomButtonData)
	{
		foreach (T key in keys)
		{
			if (GamepadCustomButtonMap.TryGetValue(key, out HashSet<GamepadCustomButtonData> value))
			{
				value.Add(GamepadCustomButtonData);
				continue;
			}
			value = new HashSet<GamepadCustomButtonData>();
			value.Add(GamepadCustomButtonData);
			GamepadCustomButtonMap[key] = value;
		}
	}

	public void AddSingle(T key, GamepadCustomButtonData GamepadCustomButtonData)
	{
		if (GamepadCustomButtonMap.TryGetValue(key, out HashSet<GamepadCustomButtonData> value))
		{
			value.Add(GamepadCustomButtonData);
			return;
		}
		value = new HashSet<GamepadCustomButtonData>();
		value.Add(GamepadCustomButtonData);
		GamepadCustomButtonMap[key] = value;
	}

	public void RemoveSingle(T key, GamepadCustomButtonData GamepadCustomButtonData)
	{
		if (GamepadCustomButtonMap.TryGetValue(key, out HashSet<GamepadCustomButtonData> value))
		{
			value.Remove(GamepadCustomButtonData);
		}
	}

	public HashSet<GamepadCustomButtonData>? Get(T key)
	{
		if (!GamepadCustomButtonMap.TryGetValue(key, out HashSet<GamepadCustomButtonData> value))
		{
			return null;
		}
		return value;
	}

	public void Clear()
	{
		GamepadCustomButtonMap.Clear();
	}
}
