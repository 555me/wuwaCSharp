using System;
using System.Collections.Generic;
using System.Text.Json;
using Aki.Config;
using CSharpScript.Core.Common;
using UnrealEngine;

[Config(0)]
public class AnsPerformConfig : ConfigBase
{
	private Dictionary<int, AnsPerform>? ConfigDataMap;

	private static AnsPerformConfig? _Instance;

	public static AnsPerformConfig Instance => _Instance;

	protected override bool OnInit()
	{
		ConfigDataMap = new Dictionary<int, AnsPerform>();
		return true;
	}

	protected override bool OnClear()
	{
		ConfigDataMap = null;
		return true;
	}

	private Nullable GetConfig(int id)
	{
		return ConfigAnsPerformById.GetConfig(id, false) ?? ((Nullable)null);
	}

	public Nullable GetConfigData(int id)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = null;
		if (!ConfigDataMap.ContainsKey(id))
		{
			val = GetConfig(id);
			if (!val.HasValue)
			{
				return null;
			}
			ConfigDataMap[id] = val.Value;
		}
		return new Nullable(ConfigDataMap[id]) ?? ((Nullable)null);
	}

	private void ParseConfigFromJsonFile()
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		string configPath = PublicUtil.Instance.GetConfigPath("../Config/Raw/Tables/k.可视化编辑/__Temp__/Json/AnsPerformData.json");
		if (!PublicUtil.Instance.IsUseTempData())
		{
			configPath = PublicUtil.Instance.GetConfigPath("Content/Aki/UniverseEditorConfig/Json/AnsPerformData.json");
		}
		if (!UBlueprintPathsLibrary.FileExists(configPath))
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)51, "[CharacterFlowDynamic] 不存在AnsPerform.json文件。", new ReadOnlySpan<(string, object)>(("Path", (object)configPath)));
			return;
		}
		string text = "";
		UKuroStaticLibrary.LoadFileToString(ref text, configPath);
		AnsPerform[] array = Json.Parse<AnsPerform[]>(text, (JsonSerializerOptions)null);
		for (int i = 0; i < array.Length; i++)
		{
			AnsPerform value = array[i];
			if (!ConfigDataMap.ContainsKey(value.Id))
			{
				ConfigDataMap[value.Id] = value;
			}
		}
	}

	public static AnsPerformConfig GetOrCreateInstance()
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
		_Instance = new AnsPerformConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AnsPerformConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
