using System;
using System.Collections.Generic;
using CSharpScript.Game.NewWorld.Common.Component;

namespace CSharpScript.Game.NewWorld.SceneItem.Model;

[Model(0)]
public class ConnectGamePlayModel : ModelBase
{
	public readonly int TryConnectInterval = 500;

	private readonly Dictionary<int, HashSet<int>> ConnectedRelationCache = new Dictionary<int, HashSet<int>>();

	private readonly Dictionary<int, PassThroughPortalParam> ConnectedRelationPortalParam = new Dictionary<int, PassThroughPortalParam>();

	private static ConnectGamePlayModel? _Instance;

	public static ConnectGamePlayModel Instance => _Instance;

	public void AddConnectedRelation(int scrId, List<int> targetId)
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

	public void SetRelationPortalParam(int scrId, PassThroughPortalParam portalParam)
	{
		ConnectedRelationPortalParam[scrId] = portalParam;
	}

	public void RemoveConnectRelation(int scrId, int targetId)
	{
		if (ConnectedRelationCache.TryGetValue(scrId, out HashSet<int> value))
		{
			value.Remove(targetId);
		}
	}

	public void RemoveRelationPortalType(int scrId)
	{
		ConnectedRelationPortalParam.Remove(scrId);
	}

	public HashSet<int>? GetRelationByEntityId(int scrId)
	{
		return ConnectedRelationCache.GetValueOrDefault(scrId);
	}

	public PassThroughPortalParam? GetRelationPassThroughParam(int scrId)
	{
		return ConnectedRelationPortalParam.GetValueOrDefault(scrId);
	}

	public static ConnectGamePlayModel GetOrCreateInstance()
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
		_Instance = new ConnectGamePlayModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ConnectGamePlayModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
