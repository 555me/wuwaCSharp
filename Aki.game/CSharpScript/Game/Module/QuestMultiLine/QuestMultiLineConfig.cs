using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.QuestMultiLine;

[Config(0)]
public class QuestMultiLineConfig : ConfigBase
{
	private static QuestMultiLineConfig? _Instance;

	public static QuestMultiLineConfig Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	public static Nullable GetTimePointConfigById(int id)
	{
		Nullable config = ConfigQuestTimePointConfigById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)341, (ELogAuthor)106, "QuestTimePointConfig表 无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public static Nullable GetComponentConfigById(int id)
	{
		Nullable config = ConfigQuestTimeComponentConfigById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)341, (ELogAuthor)106, "QuestTimeComponentConfig表 无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public static Nullable GetComponentStatusConfigById(int id)
	{
		Nullable config = ConfigQuestComponentStatusTypeById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)341, (ELogAuthor)106, "QuestComponentStatusType表 无效Id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public static Nullable GetBranchPageConfigById(int id)
	{
		Nullable config = ConfigQuestBranchPageConfigById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)341, (ELogAuthor)106, "QuestBranchPageConfig表 无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public static Nullable GetQuestBranchConfig(int id)
	{
		Nullable config = ConfigQuestBranchConfigById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)341, (ELogAuthor)106, "QuestBranchConfig表 无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public static IReadOnlyList<QuestTimePointConfig>? GetAllTimePointConfigs()
	{
		IReadOnlyList<QuestTimePointConfig> configList = ConfigQuestTimePointConfigAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)341, (ELogAuthor)106, "QuestTimePointConfig表无数据", default(ReadOnlySpan<(string, object)>));
		}
		return configList;
	}

	public static Nullable GetBranchComponentGroupConfig(int id)
	{
		Nullable config = ConfigQuestBranchComponentGroupById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)341, (ELogAuthor)106, "QuestBranchComponentGroup表 无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public static QuestMultiLineConfig GetOrCreateInstance()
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
		_Instance = new QuestMultiLineConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static QuestMultiLineConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
