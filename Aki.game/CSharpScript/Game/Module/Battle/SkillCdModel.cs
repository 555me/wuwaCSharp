using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Module.InstanceDungeon;

namespace CSharpScript.Game.Module.Battle;

public class SkillCdModel : ModelBase
{
	private readonly WorldSkillCdData MainWorldSkillCdData = new WorldSkillCdData();

	private readonly WorldPassiveSkillCdData MainWorldPassiveSkillCdData = new WorldPassiveSkillCdData();

	private readonly WorldSkillCdData InstanceDungeonSkillCdData = new WorldSkillCdData();

	private readonly WorldPassiveSkillCdData InstanceDungeonPassiveSkillCdData = new WorldPassiveSkillCdData();

	public bool SkillDebugMode;

	private static SkillCdModel? _Instance;

	public static SkillCdModel Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		InstanceDungeonSkillCdData.Clear();
		InstanceDungeonPassiveSkillCdData.Clear();
		return true;
	}

	protected override bool OnClear()
	{
		MainWorldSkillCdData.Clear();
		MainWorldPassiveSkillCdData.Clear();
		InstanceDungeonSkillCdData.Clear();
		InstanceDungeonPassiveSkillCdData.Clear();
		return true;
	}

	public WorldSkillCdData GetCurWorldSkillCdData()
	{
		if (!IsUseMainWorldData())
		{
			return InstanceDungeonSkillCdData;
		}
		return MainWorldSkillCdData;
	}

	public WorldPassiveSkillCdData GetCurWorldPassiveSkillCdData()
	{
		if (!IsUseMainWorldData())
		{
			return InstanceDungeonPassiveSkillCdData;
		}
		return MainWorldPassiveSkillCdData;
	}

	public void HandlePlayerSkillInfoPbNotify(PlayerSkillInfoPbNotify notify)
	{
		MainWorldSkillCdData.HandlePlayerSkillInfoPbNotify(notify);
	}

	public void HandlePassiveSkillNotify(PassiveSkillNotify notify)
	{
		MainWorldPassiveSkillCdData.HandlePassiveSkillNotify(notify);
	}

	private bool IsUseMainWorldData()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
		if (instanceId != 0)
		{
			InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(instanceId).Value;
			if (value.ShareAttri == 0)
			{
				return false;
			}
		}
		return true;
	}

	public GroupSkillCdInfo? GetGroupSkillCdInfoBySkillId(int entityId, int skillId)
	{
		WorldSkillCdData curWorldSkillCdData = GetCurWorldSkillCdData();
		SkillCdData value = curWorldSkillCdData.AllShareSkillCdData;
		if (value.SkillId2GroupIdMap.TryGetValue(skillId, out var value2))
		{
			return value.GroupSkillCdInfoMap.GetValueOrDefault(value2);
		}
		if (curWorldSkillCdData.EntitySkillCdMap.TryGetValue(entityId, out value) && value.SkillId2GroupIdMap.TryGetValue(skillId, out value2))
		{
			return value.GroupSkillCdInfoMap.GetValueOrDefault(value2);
		}
		return null;
	}

	public static SkillCdModel GetOrCreateInstance()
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
		_Instance = new SkillCdModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SkillCdModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
