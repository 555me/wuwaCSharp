using System;
using System.Collections.Generic;

namespace CSharpScript.Game.NewWorld.SceneItem.Model;

[Model(0)]
public class SceneItemConnectorModel : ModelBase
{
	private readonly Dictionary<int, HashSet<int>> ConnectedRelationCache = new Dictionary<int, HashSet<int>>();

	private static SceneItemConnectorModel? _Instance;

	public static SceneItemConnectorModel Instance => _Instance;

	public void AddConnectedRelation(int scrId, int[] targetId)
	{
		if (!ConnectedRelationCache.TryGetValue(scrId, out HashSet<int> value))
		{
			value = new HashSet<int>();
			ConnectedRelationCache[scrId] = value;
		}
		foreach (int item in targetId)
		{
			value.Add(item);
		}
	}

	public void RemoveConnectRelation(int scrId, int targetId)
	{
		if (ConnectedRelationCache.TryGetValue(scrId, out HashSet<int> value))
		{
			value.Remove(targetId);
		}
	}

	public HashSet<int>? GetRelationByEntityId(int scrId)
	{
		return ConnectedRelationCache.GetValueOrDefault(scrId);
	}

	public static SceneItemConnectorModel GetOrCreateInstance()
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
		_Instance = new SceneItemConnectorModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SceneItemConnectorModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
