using System;
using System.Collections.Generic;
using System.Text.Json;
using Aki.Config;
using CSharpScript.Core.Common;
using UnrealEngine;

public class AiBehaviorTreeConfig : ConfigBase
{
	private readonly Dictionary<int, RawAiBehaviorTreeConfigData> ConfigDataMap = new Dictionary<int, RawAiBehaviorTreeConfigData>();

	private static AiBehaviorTreeConfig? _Instance;

	public static AiBehaviorTreeConfig Instance => _Instance;

	protected override bool OnInit()
	{
		ConfigDataMap.Clear();
		return true;
	}

	protected override bool OnClear()
	{
		ConfigDataMap.Clear();
		return true;
	}

	public RawAiBehaviorTreeConfigData? GetAiBehaviorTreeData(int id)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (!ConfigDataMap.ContainsKey(id))
		{
			Nullable config = ConfigAiBehaviorTreeById.GetConfig(id, true);
			if (!config.HasValue)
			{
				return null;
			}
			ConfigDataMap[id] = FbToAiBehaviorTreeData(config.Value);
		}
		return ConfigDataMap[id];
	}

	private static RawAiBehaviorTreeConfigData FbToAiBehaviorTreeData(AiBehaviorTree fb)
	{
		return new RawAiBehaviorTreeConfigData
		{
			Id = fb.Id,
			Description = (fb.Description ?? ""),
			BtPath = (fb.BtPath ?? ""),
			BtType = (fb.BtType ?? "")
		};
	}

	private void ParseConfigFromJsonFile()
	{
		string configPath = PublicUtil.Instance.GetConfigPath("../Config/Raw/Tables/k.可视化编辑/__Temp__/Json/AiBehaviorTree.json");
		if (!PublicUtil.Instance.IsUseTempData())
		{
			configPath = PublicUtil.Instance.GetConfigPath("Content/Aki/UniverseEditorConfig/Json/AiBehaviorTree.json");
		}
		if (!UBlueprintPathsLibrary.FileExists(configPath))
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)51, "不存在AiBehaviorTree.json文件。", new ReadOnlySpan<(string, object)>(("Path", (object)configPath)));
			return;
		}
		string text = "";
		UKuroStaticLibrary.LoadFileToString(ref text, configPath);
		List<RawAiBehaviorTreeConfigData> list = Json.Parse<List<RawAiBehaviorTreeConfigData>>(text, (JsonSerializerOptions)null);
		if (list == null)
		{
			return;
		}
		foreach (RawAiBehaviorTreeConfigData item in list)
		{
			ConfigDataMap[item.Id] = item;
		}
	}

	public static AiBehaviorTreeConfig GetOrCreateInstance()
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
		_Instance = new AiBehaviorTreeConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AiBehaviorTreeConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
