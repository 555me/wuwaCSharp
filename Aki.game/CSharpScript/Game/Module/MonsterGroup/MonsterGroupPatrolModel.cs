using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.MonsterGroup;

[Model(0)]
public class MonsterGroupPatrolModel : ModelBase
{
	public readonly Dictionary<int, MonsterPatrolInfo> MonsterEntityInfoMap = new Dictionary<int, MonsterPatrolInfo>();

	public readonly Dictionary<int, MonsterGroupInfo> MonsterGroups = new Dictionary<int, MonsterGroupInfo>();

	private readonly Dictionary<int, HashSet<int>> GroupSyncTagIds = new Dictionary<int, HashSet<int>>();

	private static MonsterGroupPatrolModel? _Instance;

	public static MonsterGroupPatrolModel Instance => _Instance;

	protected override bool OnInit()
	{
		EventSystem.Instance.Add<int, int>(EEventName.OnGroupAiSyncTagAdded, OnGroupSyncTagAdded);
		EventSystem.Instance.Add<int, int>(EEventName.OnGroupAiSyncTagRemoved, OnGroupSyncTagRemoved);
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove<int, int>(EEventName.OnGroupAiSyncTagAdded, OnGroupSyncTagAdded);
		EventSystem.Instance.Remove<int, int>(EEventName.OnGroupAiSyncTagRemoved, OnGroupSyncTagRemoved);
		GroupSyncTagIds.Clear();
		foreach (MonsterGroupInfo value in MonsterGroups.Values)
		{
			value.Clear();
		}
		MonsterEntityInfoMap.Clear();
		MonsterGroups.Clear();
		return true;
	}

	public void RemoveMonsterGroup(int id)
	{
		if (!MonsterGroups.ContainsKey(id))
		{
			return;
		}
		MonsterGroupInfo monsterGroupInfo = MonsterGroups[id];
		foreach (KeyValuePair<int, MonsterPatrolInfo> item in monsterGroupInfo.GroupInfo)
		{
			MonsterEntityInfoMap.Remove(item.Value.EntityId);
		}
		monsterGroupInfo.Clear();
		MonsterGroups.Remove(id);
	}

	public MonsterGroupInfo? GetMonsterGroup(int id)
	{
		if (MonsterGroups.Count <= 0)
		{
			return null;
		}
		if (!MonsterGroups.TryGetValue(id, out MonsterGroupInfo value))
		{
			return null;
		}
		return value;
	}

	public IReadOnlySet<int>? GetGroupSyncTagIds(int ownerPbDataId)
	{
		if (!GroupSyncTagIds.TryGetValue(ownerPbDataId, out HashSet<int> value))
		{
			return null;
		}
		return value;
	}

	private void OnGroupSyncTagAdded(int ownerPbDataId, int tagId)
	{
		if (!GroupSyncTagIds.TryGetValue(ownerPbDataId, out HashSet<int> value))
		{
			value = new HashSet<int>();
			GroupSyncTagIds.Add(ownerPbDataId, value);
		}
		value.Add(tagId);
	}

	private void OnGroupSyncTagRemoved(int ownerPbDataId, int tagId)
	{
		if (GroupSyncTagIds.TryGetValue(ownerPbDataId, out HashSet<int> value))
		{
			value.RemoveWhere((int cachedTagId) => GameplayTagUtils.IsChildTag(cachedTagId, tagId));
			if (value.Count == 0)
			{
				GroupSyncTagIds.Remove(ownerPbDataId);
			}
		}
	}

	public MonsterPatrolInfo? GetMonsterInfoByEntityId(int id)
	{
		if (!MonsterEntityInfoMap.TryGetValue(id, out MonsterPatrolInfo value))
		{
			return null;
		}
		return value;
	}

	public bool TryAddMonsterToGroup(int groupEntityId, int pbDataId)
	{
		if (!MonsterGroups.TryGetValue(groupEntityId, out MonsterGroupInfo value))
		{
			return false;
		}
		if (!value.TryAddMonster(pbDataId))
		{
			return false;
		}
		foreach (KeyValuePair<int, MonsterPatrolInfo> item in value.GroupInfo)
		{
			MonsterPatrolInfo value2 = item.Value;
			if (value2.PbDataId == pbDataId)
			{
				MonsterEntityInfoMap[value2.EntityId] = value2;
				EventSystem.Instance.Emit(EEventName.OnGeneratedMonsterPatrolGroup, groupEntityId);
				break;
			}
		}
		return true;
	}

	public bool RemoveMemberOnEntityDestroyed(int groupEntityId, int memberEntityId)
	{
		if (!MonsterGroups.TryGetValue(groupEntityId, out MonsterGroupInfo value))
		{
			MonsterEntityInfoMap.Remove(memberEntityId);
			return false;
		}
		return value.RemoveMemberByEntityId(memberEntityId);
	}

	public bool CreateGroup(int entityId, GroupAiComponent groupComp, IReadOnlyList<int> registeredPbDataIds)
	{
		MonsterGroupInfo monsterGroupInfo = new MonsterGroupInfo(entityId);
		monsterGroupInfo.OnMemberRemoved = (int memberEntityId) =>
		{
			MonsterEntityInfoMap.Remove(memberEntityId);
		};
		if (!monsterGroupInfo.Init(groupComp, registeredPbDataIds))
		{
			return false;
		}
		foreach (KeyValuePair<int, MonsterPatrolInfo> item in monsterGroupInfo.GroupInfo)
		{
			MonsterPatrolInfo value = item.Value;
			MonsterEntityInfoMap[value.EntityId] = value;
		}
		MonsterGroups[entityId] = monsterGroupInfo;
		EventSystem.Instance.Emit(EEventName.OnGeneratedMonsterPatrolGroup, entityId);
		return true;
	}

	public static MonsterGroupPatrolModel GetOrCreateInstance()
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
		_Instance = new MonsterGroupPatrolModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MonsterGroupPatrolModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
