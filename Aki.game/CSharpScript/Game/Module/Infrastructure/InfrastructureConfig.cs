using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Infrastructure;

[Config(0)]
public class InfrastructureConfig : ConfigBase
{
	private static InfrastructureConfig? _Instance;

	public static InfrastructureConfig Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	public Nullable GetRoadConfigById(int roadId)
	{
		return ConfigInfrRoadBuildById.GetConfig(roadId, true);
	}

	public IReadOnlyList<InfrRoadBuild> GetRoadConfigList()
	{
		return ConfigInfrRoadBuildAll.GetConfigList(true) ?? Array.Empty<InfrRoadBuild>();
	}

	public Nullable GetRoadConfigByMarkId(int markId)
	{
		return ConfigInfrRoadBuildByMarkId.GetConfig(markId, true);
	}

	public Nullable GetLevelConfigById(int levelId)
	{
		return ConfigInfrLevelByLevel.GetConfig(levelId, true);
	}

	public int GetMaxLevel()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<InfrLevel> allLevelConfigs = GetAllLevelConfigs();
		if (allLevelConfigs.Count == 0)
		{
			throw new InvalidOperationException("Sequence contains no elements");
		}
		InfrLevel val = allLevelConfigs[0];
		int level = val.Level;
		for (int i = 1; i < allLevelConfigs.Count; i++)
		{
			val = allLevelConfigs[i];
			if (val.Level > level)
			{
				val = allLevelConfigs[i];
				level = val.Level;
			}
		}
		return level;
	}

	public IReadOnlyList<InfrLevel> GetAllLevelConfigs()
	{
		return ConfigInfrLevelAll.GetConfigList(true) ?? Array.Empty<InfrLevel>();
	}

	public string GetItemQualityColor(int quality)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigInfrItemQualityById.GetConfig(quality, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			InfrItemQuality valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.Color;
		}
		if (obj == null)
		{
			obj = "#FFE65A";
		}
		return (string)obj;
	}

	public Nullable GetInfrActivityTaskConfig(int configId)
	{
		return ConfigInfrActivityTaskByTaskId.GetConfig(configId, true);
	}

	public string GetArchiveItemQualityPath(int quality)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigInfrArchiveItemQualityById.GetConfig(quality, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			InfrArchiveItemQuality valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.Path;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public Nullable GetArchiveItemConfig(int configId)
	{
		return ConfigInfrArchiveItemById.GetConfig(configId, true);
	}

	public Nullable GetArchiveItemById(int itemId)
	{
		return ConfigInfrArchiveItemById.GetConfig(itemId, true);
	}

	public IReadOnlyList<InfrArchiveItem> GetArchiveItemIdConfigList()
	{
		return ConfigInfrArchiveItemAll.GetConfigList(true) ?? Array.Empty<InfrArchiveItem>();
	}

	public IReadOnlyList<InfrArchiveTask> GetInfrArchiveTaskList()
	{
		return ConfigInfrArchiveTaskAll.GetConfigList(true) ?? Array.Empty<InfrArchiveTask>();
	}

	public IReadOnlyList<InfrPhoneTask> GetInfrPhoneTaskList()
	{
		return ConfigInfrPhoneTaskAll.GetConfigList(true) ?? Array.Empty<InfrPhoneTask>();
	}

	public IReadOnlyList<InfrPasser> GetInfrPasserConfigList()
	{
		return ConfigInfrPasserAll.GetConfigList(true) ?? Array.Empty<InfrPasser>();
	}

	public Nullable GetInfrPasserConfigById(int passerId)
	{
		return ConfigInfrPasserById.GetConfig(passerId, true);
	}

	public Nullable GetInfrPhoneMessageConfigById(int messageId)
	{
		return ConfigInfrPhoneMessageById.GetConfig(messageId, true);
	}

	public IReadOnlyList<InfrPhoneMessage> GetInfrPhoneMessageConfigList()
	{
		return ConfigInfrPhoneMessageAll.GetConfigList(true) ?? Array.Empty<InfrPhoneMessage>();
	}

	public int GetHelpIdActivity()
	{
		return ConfigCommonParamById.GetIntConfig("BuildRoad_ActivityHelpId").GetValueOrDefault();
	}

	public int GetHelpIdRoadProcess()
	{
		return ConfigCommonParamById.GetIntConfig("BuildRoad_RoadProcessHelpId").GetValueOrDefault();
	}

	public IReadOnlyList<InfrAutoPilotCircle> GetAutoPilotCircle()
	{
		return ConfigInfrAutoPilotCircleAll.GetConfigList(true) ?? Array.Empty<InfrAutoPilotCircle>();
	}

	public static InfrastructureConfig GetOrCreateInstance()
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
		_Instance = new InfrastructureConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InfrastructureConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
