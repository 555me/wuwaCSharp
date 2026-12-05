using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.ActorFxEmote;

[Model(0)]
public class ActorFxEmoteModel : ModelBase
{
	public const string DEFAULT_SOCKET_KEY = "__default";

	private Dictionary<int, ActorFxEmoteData> EntityDataMap = new Dictionary<int, ActorFxEmoteData>();

	private static ActorFxEmoteModel? _Instance;

	public static ActorFxEmoteModel Instance => _Instance;

	protected override bool OnClear()
	{
		EntityDataMap.Clear();
		return true;
	}

	public ActorFxEmoteData? GetEntityData(int entityId)
	{
		return EntityDataMap.GetValueOrDefault(entityId);
	}

	public ActorFxEmoteData GetOrCreateEntityData(int entityId)
	{
		if (!EntityDataMap.TryGetValue(entityId, out ActorFxEmoteData value))
		{
			value = new ActorFxEmoteData();
			EntityDataMap[entityId] = value;
		}
		return value;
	}

	public void RemoveEntityData(int entityId)
	{
		EntityDataMap.Remove(entityId);
	}

	public void ForEachEntityData(Action<int, ActorFxEmoteData> callback)
	{
		foreach (var (arg, arg2) in EntityDataMap)
		{
			callback(arg, arg2);
		}
	}

	public static ActorFxEmoteModel GetOrCreateInstance()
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
		_Instance = new ActorFxEmoteModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActorFxEmoteModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
