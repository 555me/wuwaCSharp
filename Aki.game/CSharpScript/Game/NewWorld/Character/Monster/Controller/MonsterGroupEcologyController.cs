using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Module.MonsterGroup;

namespace CSharpScript.Game.NewWorld.Character.Monster.Controller;

[TickController(0)]
public class MonsterGroupEcologyController : ControllerBase
{
	private float DeltaTime;

	private readonly Dictionary<int, IPendingEcologyGroup> PendingEcologyGroups = new Dictionary<int, IPendingEcologyGroup>();

	private readonly Dictionary<int, int> EntityIdToGroupId = new Dictionary<int, int>();

	private static MonsterGroupEcologyController? _Instance;

	public static MonsterGroupEcologyController Instance => _Instance;

	protected override bool OnClear()
	{
		PendingEcologyGroups.Clear();
		EntityIdToGroupId.Clear();
		return true;
	}

	protected override void OnTick(float delta)
	{
		DeltaTime += delta;
		if (DeltaTime < 1000f)
		{
			return;
		}
		DeltaTime = 0f;
		TryGenerateAllPendingGroups();
		Dictionary<int, MonsterGroupEcologyInfo> dictionary = MonsterGroupEcologyModel.Instance?.EcologyGroups;
		if (dictionary == null || dictionary.Count == 0)
		{
			return;
		}
		List<int> list = null;
		foreach (KeyValuePair<int, MonsterGroupEcologyInfo> item in dictionary)
		{
			int key = item.Key;
			MonsterGroupEcologyInfo value = item.Value;
			value.CheckMembersValid();
			value.Tick();
			if (value.ShouldRemove())
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(key);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (int item2 in list)
		{
			MonsterGroupEcologyModel.Instance?.RemoveEcologyGroup(item2);
		}
	}

	private void TryGenerateAllPendingGroups()
	{
		if (PendingEcologyGroups.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>(PendingEcologyGroups.Count);
		foreach (KeyValuePair<int, IPendingEcologyGroup> pendingEcologyGroup in PendingEcologyGroups)
		{
			list.Add(pendingEcologyGroup.Key);
		}
		foreach (int item in list)
		{
			TryGeneratePendingGroup(item);
		}
	}

	private void TryGeneratePendingGroup(int groupEntityId)
	{
		MonsterGroupEcologyModel instance = MonsterGroupEcologyModel.Instance;
		if (instance == null || !PendingEcologyGroups.TryGetValue(groupEntityId, out IPendingEcologyGroup value))
		{
			return;
		}
		MonsterGroupEcologyInfo ecologyGroup = instance.GetEcologyGroup(groupEntityId);
		if (ecologyGroup != null)
		{
			List<int> list = new List<int>();
			foreach (int registeredPbDataId in value.RegisteredPbDataIds)
			{
				if (!ecologyGroup.HasMemberByPbDataId(registeredPbDataId) && !instance.TryAddMemberToEcologyGroup(groupEntityId, registeredPbDataId))
				{
					list.Add(registeredPbDataId);
				}
			}
			if (list.Count == 0)
			{
				PendingEcologyGroups.Remove(groupEntityId);
			}
			else
			{
				value.RegisteredPbDataIds = new HashSet<int>(list);
			}
		}
		else
		{
			int count = value.GroupComp.Entities.Count;
			if (value.RegisteredPbDataIds.Count >= count && instance.GenerateAddEcologyGroup(groupEntityId, value.GroupComp, new List<int>(value.RegisteredPbDataIds)))
			{
				PendingEcologyGroups.Remove(groupEntityId);
			}
		}
	}

	public void RegisterMonsterPbDataId(int groupEntityId, Entity entity, int pbDataId, GroupAiComponent groupComp)
	{
		if (MonsterGroupEcologyModel.Instance == null)
		{
			return;
		}
		if (!groupComp.Entities.Contains(pbDataId))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("GroupEntityId", groupEntityId);
			buffer[1] = ("PbDataId", pbDataId);
			instance.Warn((ELogModule)95, (ELogAuthor)43, "[GroupAi.Ecology] 注册的PbDataId不在群组配置中", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		EntityIdToGroupId[((ObjectBase)entity).Id] = groupEntityId;
		if (!PendingEcologyGroups.TryGetValue(groupEntityId, out IPendingEcologyGroup value))
		{
			value = new PendingEcologyGroup
			{
				GroupComp = groupComp,
				RegisteredPbDataIds = new HashSet<int>()
			};
			PendingEcologyGroups[groupEntityId] = value;
		}
		if (!value.RegisteredPbDataIds.Contains(pbDataId))
		{
			value.RegisteredPbDataIds.Add(pbDataId);
			DeltaTime = 0f;
		}
	}

	public void RemoveEntityFromMonsterGroup(int entityId, int pbDataId)
	{
		if (!EntityIdToGroupId.TryGetValue(entityId, out var value))
		{
			return;
		}
		EntityIdToGroupId.Remove(entityId);
		_ = MonsterGroupEcologyModel.Instance?.RemoveMemberOnEntityDestroyed(value, entityId) ?? false;
		if (PendingEcologyGroups.TryGetValue(value, out IPendingEcologyGroup value2))
		{
			value2.RegisteredPbDataIds.Remove(pbDataId);
			if (value2.RegisteredPbDataIds.Count == 0)
			{
				PendingEcologyGroups.Remove(value);
			}
		}
	}

	public bool CheckEntityInMonsterGroup(int entityId)
	{
		if (!EntityIdToGroupId.TryGetValue(entityId, out var value))
		{
			return false;
		}
		Dictionary<int, MonsterGroupEcologyInfo> dictionary = MonsterGroupEcologyModel.Instance?.EcologyGroups;
		if (dictionary == null)
		{
			return false;
		}
		if (!dictionary.TryGetValue(value, out var value2))
		{
			return false;
		}
		return value2.GroupInfo.ContainsKey(entityId);
	}

	public MonsterEcologyInfo? GetMonsterInfoByEntityId(int entityId)
	{
		if (!EntityIdToGroupId.TryGetValue(entityId, out var value))
		{
			return null;
		}
		Dictionary<int, MonsterGroupEcologyInfo> dictionary = MonsterGroupEcologyModel.Instance?.EcologyGroups;
		if (dictionary == null)
		{
			return null;
		}
		if (!dictionary.TryGetValue(value, out var value2))
		{
			return null;
		}
		value2.GroupInfo.TryGetValue(entityId, out MonsterEcologyInfo value3);
		return value3;
	}

	public static MonsterGroupEcologyController GetOrCreateInstance()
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
		_Instance = new MonsterGroupEcologyController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MonsterGroupEcologyController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
