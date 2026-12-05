using System;
using System.Collections.Generic;
using System.Text.Json;
using Aki.Config;
using CSharpScript.Core.Common;
using UnrealEngine;

namespace CSharpScript.Game.World.Define;

[Config(0)]
public class AnimalStandbyMontageConfig : ConfigBase
{
	private Dictionary<string, List<AnimalStandbyMontage>>? ConfigDataMap;

	private static AnimalStandbyMontageConfig? _Instance;

	public static AnimalStandbyMontageConfig Instance => _Instance;

	protected override bool OnInit()
	{
		ConfigDataMap = new Dictionary<string, List<AnimalStandbyMontage>>();
		return true;
	}

	protected override bool OnClear()
	{
		ConfigDataMap = null;
		return true;
	}

	private bool GetAnimalStandbyMontageConfig(string bpPath, List<AnimalStandbyMontage> @out)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<AnimalStandbyMontage> configList = ConfigAnimalStandbyMontageByBp.GetConfigList(bpPath, false);
		if (configList == null)
		{
			return false;
		}
		@out.Clear();
		foreach (AnimalStandbyMontage item in configList)
		{
			@out.Add(item);
		}
		return true;
	}

	public List<AnimalStandbyMontage>? GetAnimalStandbyMontageData(string bpPath)
	{
		if (!ConfigDataMap.ContainsKey(bpPath))
		{
			List<AnimalStandbyMontage> list = new List<AnimalStandbyMontage>();
			if (!GetAnimalStandbyMontageConfig(bpPath, list))
			{
				return null;
			}
			ConfigDataMap.Add(bpPath, list);
		}
		List<AnimalStandbyMontage> valueOrDefault = ConfigDataMap.GetValueOrDefault(bpPath);
		if (valueOrDefault == null)
		{
			return null;
		}
		return valueOrDefault;
	}

	private void ParseConfigFromJsonFile()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		string configPath = PublicUtil.Instance.GetConfigPath("../Config/Raw/Tables/k.可视化编辑/__Temp__/Json/AnimalStandbyTag.json");
		if (!PublicUtil.Instance.IsUseTempData())
		{
			configPath = PublicUtil.Instance.GetConfigPath("Content/Aki/UniverseEditorConfig/Json/AnimalStandbyTag.json");
		}
		if (!UBlueprintPathsLibrary.FileExists(configPath))
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)51, "不存在AnimalStandbyTag.json文件。", new ReadOnlySpan<(string, object)>(("Path", (object)configPath)));
			return;
		}
		string text = "";
		UKuroStaticLibrary.LoadFileToString(ref text, configPath);
		AnimalStandbyMontage[] array = Json.Parse<AnimalStandbyMontage[]>(text, (JsonSerializerOptions)null);
		if (array == null)
		{
			return;
		}
		AnimalStandbyMontage[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			AnimalStandbyMontage item = array2[i];
			if (!string.IsNullOrEmpty(item.Bp))
			{
				if (!ConfigDataMap.ContainsKey(item.Bp))
				{
					ConfigDataMap.Add(item.Bp, new List<AnimalStandbyMontage>());
				}
				ConfigDataMap.GetValueOrDefault(item.Bp).Add(item);
			}
		}
	}

	public static AnimalStandbyMontageConfig GetOrCreateInstance()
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
		_Instance = new AnimalStandbyMontageConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AnimalStandbyMontageConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
