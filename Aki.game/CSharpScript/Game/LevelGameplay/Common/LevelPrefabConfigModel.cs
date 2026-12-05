using System;
using System.Text.Json;
using CSharpScript.Core.Common;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.Common;

[Model(0)]
public class LevelPrefabConfigModel : ModelBase
{
	private LevelPrefabConfig? Config;

	private string? ConfigPath;

	private static LevelPrefabConfigModel? _Instance;

	public static LevelPrefabConfigModel Instance => _Instance;

	protected override bool OnInit()
	{
		string text = "";
		string configPath = GetConfigPath();
		UKuroStaticLibrary.LoadFileToString(ref text, configPath);
		if (StringUtils.IsNothing(text))
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)32, "LoadFileToString returned empty content", new ReadOnlySpan<(string, object)>(("Path", (object)configPath)));
			return false;
		}
		LevelPrefabConfig levelPrefabConfig = Json.Parse<LevelPrefabConfig>(text, (JsonSerializerOptions)null);
		if (levelPrefabConfig == null)
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)32, "Failed to parse LevelPrefabConfig.json", new ReadOnlySpan<(string, object)>(("Path", (object)configPath)));
			return true;
		}
		Config = levelPrefabConfig;
		return true;
	}

	private string GetConfigPath()
	{
		if (ConfigPath == null)
		{
			string text = UKismetSystemLibrary.ConvertToAbsolutePath(UBlueprintPathsLibrary.ProjectContentDir());
			ConfigPath = UKismetSystemLibrary.ConvertToAbsolutePath(text + "Aki/Config/Json/NewKuroLevelPrefabConfig.json");
		}
		return ConfigPath;
	}

	public bool IsCloseUroPrefab(string prefabName)
	{
		if (Config == null)
		{
			return false;
		}
		return Array.Exists(Config.CloseUroPrefab, (string x) => x == prefabName);
	}

	public static LevelPrefabConfigModel GetOrCreateInstance()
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
		_Instance = new LevelPrefabConfigModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LevelPrefabConfigModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
