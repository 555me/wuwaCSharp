using System;
using System.Collections.Generic;
using System.Text.Json;
using Aki.Config;
using CSharpScript.Core.Common;
using UnrealEngine;

public class TimeScheduleConfig : ConfigBase
{
	private readonly Dictionary<int, RawTimeScheduleConfigData> ConfigDataMap = new Dictionary<int, RawTimeScheduleConfigData>();

	private static TimeScheduleConfig? _Instance;

	public static TimeScheduleConfig Instance => _Instance;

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

	public RawTimeScheduleConfigData? GetTimeScheduleData(int id)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (!ConfigDataMap.ContainsKey(id))
		{
			Nullable config = ConfigTimeScheduleById.GetConfig(id, true);
			if (!config.HasValue)
			{
				return null;
			}
			ConfigDataMap[id] = FbToTimeScheduleData(config.Value);
		}
		if (!ConfigDataMap.TryGetValue(id, out RawTimeScheduleConfigData value))
		{
			return null;
		}
		return value;
	}

	private static RawTimeScheduleConfigData FbToTimeScheduleData(TimeSchedule fb)
	{
		return new RawTimeScheduleConfigData
		{
			Id = fb.Id,
			TimeScheduleTag = (fb.TimeScheduleTag ?? ""),
			StartTime = (fb.StartTime ?? ""),
			Position = fb.GetPositionArray(),
			Rotation = fb.GetRotationArray(),
			BehaviorTree = fb.BehaviorTree,
			SplineEntityUid = (fb.SplineEntityUid ?? ""),
			CommonBtOverride = (fb.CommonBtOverride ?? "")
		};
	}

	private void ParseConfigFromJsonFile()
	{
		string configPath = PublicUtil.Instance.GetConfigPath("../Config/Raw/Tables/k.可视化编辑/__Temp__/Json/TimeSchedule.json");
		if (!PublicUtil.Instance.IsUseTempData())
		{
			configPath = PublicUtil.Instance.GetConfigPath("Content/Aki/UniverseEditorConfig/Json/TimeSchedule.json");
		}
		if (!UBlueprintPathsLibrary.FileExists(configPath))
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)51, "不存在TimeSchedule.json文件。", new ReadOnlySpan<(string, object)>(("Path", (object)configPath)));
			return;
		}
		string text = "";
		UKuroStaticLibrary.LoadFileToString(ref text, configPath);
		List<RawTimeScheduleConfigData> list = Json.Parse<List<RawTimeScheduleConfigData>>(text, (JsonSerializerOptions)null);
		if (list == null)
		{
			return;
		}
		foreach (RawTimeScheduleConfigData item in list)
		{
			ConfigDataMap[item.Id] = item;
		}
	}

	public static TimeScheduleConfig GetOrCreateInstance()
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
		_Instance = new TimeScheduleConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TimeScheduleConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
