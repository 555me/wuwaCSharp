using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class MotorConfig : ConfigBase
{
	private static MotorConfig? _Instance;

	public static MotorConfig Instance => _Instance;

	public IReadOnlyList<MotorLvl> GetAllMotorLevelList()
	{
		IReadOnlyList<MotorLvl> configList = ConfigMotorLvlAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)311, (ELogAuthor)44, "MotorLevel表无效All", default(ReadOnlySpan<(string, object)>));
			return new List<MotorLvl>();
		}
		return configList;
	}

	public Nullable GetMotorLevelConfig(int level)
	{
		Nullable config = ConfigMotorLvlByLevel.GetConfig(level, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)311, (ELogAuthor)44, "MotorLevel表无效Level", new ReadOnlySpan<(string, object)>(("level", (object)level)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<MotorLevelHint> GetAllMotorLevelHintList()
	{
		IReadOnlyList<MotorLevelHint> configList = ConfigMotorLevelHintAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)311, (ELogAuthor)44, "MotorLevelHint表无效All", default(ReadOnlySpan<(string, object)>));
			return new List<MotorLevelHint>();
		}
		return configList;
	}

	public Nullable GetMotorTechTreeConfig(int treeType)
	{
		Nullable config = ConfigMotorTechTreeById.GetConfig(treeType, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)311, (ELogAuthor)44, "MotorTechTree表无效TreeType", new ReadOnlySpan<(string, object)>(("treeType", (object)treeType)));
			return null;
		}
		return config;
	}

	public int[] GetAllMotorTreeIds()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		IReadOnlyList<MotorTechTree> configList = ConfigMotorTechTreeAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)311, (ELogAuthor)44, "MotorTechTree表无效All", default(ReadOnlySpan<(string, object)>));
			return new int[0];
		}
		foreach (MotorTechTree item in configList)
		{
			MotorTechTree current = item;
			list.Add(current.Id);
		}
		return list.ToArray();
	}

	public IReadOnlyList<MotorTech> GetMotorTechConfigList(int treeType)
	{
		IReadOnlyList<MotorTech> configList = ConfigMotorTechByTreeType.GetConfigList(treeType, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)311, (ELogAuthor)44, "MotorTech表无效TreeType", new ReadOnlySpan<(string, object)>(("treeType", (object)treeType)));
			return new List<MotorTech>();
		}
		return configList;
	}

	public Nullable GetMotorTechConfig(int id)
	{
		Nullable config = ConfigMotorTechById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)311, (ELogAuthor)44, "MotorTech表无效Id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public Nullable GetMotorTechTagConfig(int tagId)
	{
		Nullable config = ConfigMotorTechTagById.GetConfig(tagId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)311, (ELogAuthor)44, "MotorTechTag表无效Id", new ReadOnlySpan<(string, object)>(("tagId", (object)tagId)));
			return null;
		}
		return config;
	}

	public Nullable GetMotorTechLvConfig(int id)
	{
		Nullable config = ConfigMotorTechLvById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)311, (ELogAuthor)44, "MotorTechLv表无效Id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public Nullable GetMotorEffectConfig(int id)
	{
		Nullable config = ConfigMotorEffectById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)311, (ELogAuthor)44, "MotorEffect表无效Id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public Nullable GetMotorTaskConfig(int taskId)
	{
		Nullable config = ConfigMotorTaskById.GetConfig(taskId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)311, (ELogAuthor)44, "MotorTask表无效Id", new ReadOnlySpan<(string, object)>(("taskId", (object)taskId)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<MotorTask> GetMotorTaskConfigList(int treeType)
	{
		IReadOnlyList<MotorTask> configList = ConfigMotorTaskByTreeType.GetConfigList(treeType, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)311, (ELogAuthor)44, "MotorTask表无效TreeType", new ReadOnlySpan<(string, object)>(("treeType", (object)treeType)));
			return new List<MotorTask>();
		}
		return configList;
	}

	public Nullable GetMotorAttrConfig(int attrId)
	{
		Nullable config = ConfigMotorAttrById.GetConfig(attrId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)311, (ELogAuthor)44, "MotorAttr表无效Id", new ReadOnlySpan<(string, object)>(("id", (object)attrId)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<MotorAttr> GetAllMotorAttrList()
	{
		IReadOnlyList<MotorAttr> configList = ConfigMotorAttrAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)311, (ELogAuthor)44, "MotorAttr表无效All", default(ReadOnlySpan<(string, object)>));
			return new List<MotorAttr>();
		}
		return configList;
	}

	public Nullable GetTrialMotorConfig(int id)
	{
		Nullable config = ConfigTrialMotorById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)311, (ELogAuthor)44, "TrialMotor表无效Id", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
			return null;
		}
		return config;
	}

	public static MotorConfig GetOrCreateInstance()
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
		_Instance = new MotorConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MotorConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
