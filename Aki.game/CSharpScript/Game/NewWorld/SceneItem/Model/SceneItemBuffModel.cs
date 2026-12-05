using System;
using System.Collections.Generic;

namespace CSharpScript.Game.NewWorld.SceneItem.Model;

[Model(0)]
public class SceneItemBuffModel : ModelBase
{
	private readonly Dictionary<int, Dictionary<long, List<int>>> SceneItemBuffCacheMap = new Dictionary<int, Dictionary<long, List<int>>>();

	private static SceneItemBuffModel? _Instance;

	public static SceneItemBuffModel Instance => _Instance;

	public bool Add(int targetEntityId, long buffId, int producerEntityId)
	{
		if (!SceneItemBuffCacheMap.TryGetValue(targetEntityId, out Dictionary<long, List<int>> value))
		{
			value = new Dictionary<long, List<int>>();
			SceneItemBuffCacheMap.Add(targetEntityId, value);
		}
		if (!value.TryGetValue(buffId, out var value2))
		{
			value2 = new List<int>();
			value.Add(buffId, value2);
		}
		if (!value2.Contains(producerEntityId))
		{
			value2.Add(producerEntityId);
			return true;
		}
		return false;
	}

	public List<int> Remove(int targetEntityId, long buffId, int deltaCount, int? producerEntityId = null)
	{
		List<int> result = new List<int>();
		if (SceneItemBuffCacheMap.TryGetValue(targetEntityId, out Dictionary<long, List<int>> value))
		{
			if (value.TryGetValue(buffId, out var value2))
			{
				if (producerEntityId.HasValue && producerEntityId != 0)
				{
					int num = value2.IndexOf(producerEntityId.Value);
					if (num > -1)
					{
						result = value2.Slice(num, deltaCount);
						value2.RemoveRange(num, deltaCount);
					}
				}
				else
				{
					int num2 = ((deltaCount == -1) ? value2.Count : deltaCount);
					result = value2.Slice(0, num2);
					value2.RemoveRange(0, num2);
				}
				if (value2.Count == 0)
				{
					value.Remove(buffId);
				}
			}
			if (value.Count == 0)
			{
				SceneItemBuffCacheMap.Remove(targetEntityId);
			}
		}
		return result;
	}

	public bool RemoveAll(int targetEntityId)
	{
		return SceneItemBuffCacheMap.Remove(targetEntityId);
	}

	public bool Switch(int newTargetEntityId, int oldTargetEntityId)
	{
		if (SceneItemBuffCacheMap.ContainsKey(newTargetEntityId) || !SceneItemBuffCacheMap.TryGetValue(oldTargetEntityId, out Dictionary<long, List<int>> value))
		{
			return false;
		}
		SceneItemBuffCacheMap.Add(newTargetEntityId, value);
		SceneItemBuffCacheMap.Remove(oldTargetEntityId);
		return true;
	}

	public List<int>? GetSceneItemIds(int targetEntityId)
	{
		if (!SceneItemBuffCacheMap.TryGetValue(targetEntityId, out Dictionary<long, List<int>> value))
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (List<int> value2 in value.Values)
		{
			foreach (int item in value2)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static SceneItemBuffModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new SceneItemBuffModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SceneItemBuffModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
