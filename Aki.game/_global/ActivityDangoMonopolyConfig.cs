using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class ActivityDangoMonopolyConfig : ConfigBase
{
	private bool? IsOpenHintShow;

	private bool IsPushHint;

	private static ActivityDangoMonopolyConfig? _Instance;

	public static ActivityDangoMonopolyConfig Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	public Nullable GetInfo(int activityId)
	{
		return ConfigDangoMonopolyByActivityId.GetConfig(activityId, true);
	}

	public Nullable GetBoard(int id)
	{
		return ConfigDangoMonopolyBoardById.GetConfig(id, true);
	}

	public DangoMonopolyBoard[] GetBoardList(int groupId)
	{
		if (ConfigDangoMonopolyBoardByGroup.GetConfigList(groupId, true) == null)
		{
			return Array.Empty<DangoMonopolyBoard>();
		}
		return NoLinq.ToArray<DangoMonopolyBoard>((IEnumerable<DangoMonopolyBoard>)ConfigDangoMonopolyBoardByGroup.GetConfigList(groupId, true));
	}

	public Nullable GetTask(int id)
	{
		return ConfigDangoMonopolyTaskById.GetConfig(id, true);
	}

	public DangoMonopolyTask[] GetTaskList(int groupId)
	{
		if (ConfigDangoMonopolyTaskByGroup.GetConfigList(groupId, true) == null)
		{
			return Array.Empty<DangoMonopolyTask>();
		}
		return NoLinq.ToArray<DangoMonopolyTask>((IEnumerable<DangoMonopolyTask>)ConfigDangoMonopolyTaskByGroup.GetConfigList(groupId, true));
	}

	public Nullable GetGrid(int id)
	{
		return ConfigDangoMonopolyGridById.GetConfig(id, true);
	}

	public DangoMonopolyGrid[] GetGridList(int groupId)
	{
		if (ConfigDangoMonopolyGridByGroup.GetConfigList(groupId, true) == null)
		{
			return Array.Empty<DangoMonopolyGrid>();
		}
		return NoLinq.ToArray<DangoMonopolyGrid>((IEnumerable<DangoMonopolyGrid>)ConfigDangoMonopolyGridByGroup.GetConfigList(groupId, true));
	}

	public Nullable GetProperty(int id)
	{
		return ConfigDangoMonopolyPropertyById.GetConfig(id, true);
	}

	public DangoMonopolyMapPoint[] GetGridPoint(int id)
	{
		if (ConfigDangoMonopolyMapPointByActivityId.GetConfigList(id, true) == null)
		{
			return Array.Empty<DangoMonopolyMapPoint>();
		}
		return NoLinq.ToArray<DangoMonopolyMapPoint>((IEnumerable<DangoMonopolyMapPoint>)ConfigDangoMonopolyMapPointByActivityId.GetConfigList(id, true));
	}

	public string GetBattleConfigPath()
	{
		return "/Game/Aki/Character/NPC/Tuanzi/CommonConfig/DangoGlobalConfig_Monopoly.DangoGlobalConfig_Monopoly";
	}

	public int[] GetActiveDangoAniInfo()
	{
		if (ConfigCommonParamById.GetIntArrayConfig("DangoMonopolyActiveDangoAni") == null)
		{
			return Array.Empty<int>();
		}
		return NoLinq.ToArray<int>((IEnumerable<int>)ConfigCommonParamById.GetIntArrayConfig("DangoMonopolyActiveDangoAni"));
	}

	public bool GetIsOpenHintShow()
	{
		if (!IsOpenHintShow.HasValue)
		{
			IsOpenHintShow = ConfigCommonParamById.GetBoolConfig("DangoMonopolyIsOpenHintShow") == true;
		}
		return IsOpenHintShow.Value;
	}

	public void SetPushHintState(bool state)
	{
		IsPushHint = state;
	}

	public bool GetIsPushHintShow()
	{
		if (!IsPushHint)
		{
			return false;
		}
		if (!GetIsOpenHintShow())
		{
			return false;
		}
		return true;
	}

	public int GetDangoMoveInTime()
	{
		return ConfigCommonParamById.GetIntConfig("MonopolyDangoInTime").GetValueOrDefault();
	}

	public int GetDangoMoveOutTime()
	{
		return ConfigCommonParamById.GetIntConfig("MonopolyDangoOutTime").GetValueOrDefault();
	}

	public int GetDangoMoveOutDelayTime()
	{
		return ConfigCommonParamById.GetIntConfig("MonopolyDangoOutDelayTime").GetValueOrDefault();
	}

	public int GetDangoChangeCheckTime()
	{
		return ConfigCommonParamById.GetIntConfig("MonopolyDangoChangeCheckTime").GetValueOrDefault();
	}

	public static ActivityDangoMonopolyConfig GetOrCreateInstance()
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
		_Instance = new ActivityDangoMonopolyConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityDangoMonopolyConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
