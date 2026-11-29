using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

[Config(0)]
public class MotorFightConfig : ConfigBase
{
	private static MotorFightConfig? _Instance;

	public static MotorFightConfig Instance => _Instance;

	public IReadOnlyList<MotorFightRole> GetMotorFightRoleList(int activityId)
	{
		return ConfigMotorFightRoleByActivityId.GetConfigList(activityId, true);
	}

	public Nullable GetMotorFightQuality(int id)
	{
		return ConfigMotorFightQualityById.GetConfig(id, true);
	}

	public Nullable GetMotorFightItemType(int id)
	{
		return ConfigMotorFightItemTypeById.GetConfig(id, true);
	}

	public Nullable GetMotorFightActivityConfig(int id)
	{
		return ConfigMotorFightActivityByActivityId.GetConfig(id, true);
	}

	public Nullable GetMotorFightLevelType(int id)
	{
		return ConfigMotorFightLevelTypeById.GetConfig(id, true);
	}

	public List<MotorFightAttrShow> GetMotorFightAttrShow()
	{
		List<MotorFightAttrShow> list = new List<MotorFightAttrShow>(ConfigMotorFightAttrShowAll.GetConfigList(true));
		list.Sort((MotorFightAttrShow a, MotorFightAttrShow b) => a.SortId - b.SortId);
		return list;
	}

	public Nullable GetMotorFightAttrShowById(int id)
	{
		return ConfigMotorFightAttrShowById.GetConfig(id, true);
	}

	public Nullable GetMotorFightRoleConfig(int id)
	{
		return ConfigMotorFightRoleById.GetConfig(id, true);
	}

	public Nullable GetMotorFightItemConfig(int id)
	{
		return ConfigMotorFightItemById.GetConfig(id, true);
	}

	public IReadOnlyList<MotorFightRank> GetMotorFightRobotRankList()
	{
		return ConfigMotorFightRankAll.GetConfigList(true);
	}

	public static MotorFightConfig GetOrCreateInstance()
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
		_Instance = new MotorFightConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MotorFightConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
