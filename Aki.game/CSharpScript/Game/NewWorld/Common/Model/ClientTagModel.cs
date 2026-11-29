using System;
using System.Collections.Generic;

namespace CSharpScript.Game.NewWorld.Common.Model;

[Model(0)]
public class ClientTagModel : ModelBase
{
	private Dictionary<int, HashSet<int>>? ClientModifiedTag;

	private static ClientTagModel? _Instance;

	public static ClientTagModel Instance => _Instance;

	protected override bool OnInit()
	{
		ClientModifiedTag = new Dictionary<int, HashSet<int>>();
		return true;
	}

	protected override bool OnClear()
	{
		ClientModifiedTag?.Clear();
		ClientModifiedTag = null;
		return true;
	}

	public void ClientAddTagToTarget(int entityId, int tagId)
	{
		if (!ClientModifiedTag.TryGetValue(entityId, out HashSet<int> value))
		{
			value = new HashSet<int>();
			ClientModifiedTag.Add(entityId, value);
		}
		value.Add(tagId);
	}

	public bool ClearTargetTagAdded(int entityId)
	{
		return ClientModifiedTag.Remove(entityId);
	}

	public bool ClientRemoveTagFromTarget(int entityId, int tagId)
	{
		if (!ClientModifiedTag.TryGetValue(entityId, out HashSet<int> value))
		{
			return false;
		}
		return value.Remove(tagId);
	}

	public static ClientTagModel GetOrCreateInstance()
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
		_Instance = new ClientTagModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ClientTagModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
