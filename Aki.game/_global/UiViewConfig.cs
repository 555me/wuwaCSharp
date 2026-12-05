using System;
using Aki.Config;
using CSharpScript.Game.Ui;

[Config(0)]
public class UiViewConfig : ConfigBase
{
	private static UiViewConfig? _Instance;

	public static UiViewConfig Instance => _Instance;

	public Nullable GetUiShowConfig(string name)
	{
		return ConfigUiShowByViewName.GetConfig(name, true);
	}

	public Nullable GetUiShowConfig(EUiViewName name)
	{
		return ConfigUiShowByViewName.GetConfig((string)name, true);
	}

	public Nullable GetUiFloatConfig(EUiViewName name)
	{
		return ConfigUiFloatConfigByViewNameIfNull.GetConfig((string)name, (string)name, (string)name, true);
	}

	public Nullable GetUiNormalConfig(EUiViewName name)
	{
		return ConfigUiNormalConfigByViewNameIfNull.GetConfig(name.ToString(), name.ToString(), name.ToString(), true);
	}

	public Nullable GetSceneConfig(string sceneId)
	{
		return ConfigUiSceneCsvById.GetConfig(sceneId, true);
	}

	public string[] GetScenePathList(string sceneId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigUiSceneCsvById.GetConfig(sceneId, true);
		if (!config.HasValue)
		{
			return Array.Empty<string>();
		}
		UiSceneCsv value = config.Value;
		return value.SceneList();
	}

	public static UiViewConfig GetOrCreateInstance()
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
		_Instance = new UiViewConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static UiViewConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
