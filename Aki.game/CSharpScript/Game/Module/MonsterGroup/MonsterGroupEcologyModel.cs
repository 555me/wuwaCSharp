using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.Module.MonsterGroup;

[Model(0)]
public class MonsterGroupEcologyModel : ModelBase
{
	public readonly Dictionary<int, MonsterGroupEcologyInfo> EcologyGroups = new Dictionary<int, MonsterGroupEcologyInfo>();

	private static MonsterGroupEcologyModel? _Instance;

	public static MonsterGroupEcologyModel Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		foreach (KeyValuePair<int, MonsterGroupEcologyInfo> ecologyGroup in EcologyGroups)
		{
			ecologyGroup.Value.Clear();
		}
		EcologyGroups.Clear();
		return true;
	}

	public MonsterGroupEcologyInfo? GetEcologyGroup(int groupEntityId)
	{
		EcologyGroups.TryGetValue(groupEntityId, out MonsterGroupEcologyInfo value);
		return value;
	}

	public void RemoveEcologyGroup(int groupEntityId)
	{
		if (EcologyGroups.TryGetValue(groupEntityId, out MonsterGroupEcologyInfo value))
		{
			value.Clear();
			EcologyGroups.Remove(groupEntityId);
		}
	}

	public bool RemoveMemberOnEntityDestroyed(int groupEntityId, int memberEntityId)
	{
		if (!EcologyGroups.TryGetValue(groupEntityId, out MonsterGroupEcologyInfo value))
		{
			return false;
		}
		return value.RemoveMemberByEntityId(memberEntityId);
	}

	public bool TryAddMemberToEcologyGroup(int groupEntityId, int pbDataId)
	{
		if (!EcologyGroups.TryGetValue(groupEntityId, out MonsterGroupEcologyInfo value))
		{
			return false;
		}
		return value.TryAddMember(pbDataId);
	}

	public bool GenerateAddEcologyGroup(int entityId, GroupAiComponent groupComp, IReadOnlyList<int> registeredPbDataIds)
	{
		MonsterGroupEcologyInfo monsterGroupEcologyInfo = new MonsterGroupEcologyInfo(entityId);
		if (!monsterGroupEcologyInfo.Init(groupComp, registeredPbDataIds))
		{
			return false;
		}
		EcologyGroups[entityId] = monsterGroupEcologyInfo;
		return true;
	}

	public static MonsterGroupEcologyModel GetOrCreateInstance()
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
		_Instance = new MonsterGroupEcologyModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MonsterGroupEcologyModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
