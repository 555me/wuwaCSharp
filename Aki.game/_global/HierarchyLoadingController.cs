using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Render;
using UnrealEngine;

[Controller(0)]
public class HierarchyLoadingController : ControllerBase
{
	private const int WXSG_MAPID = 912;

	private const int MAIN_WORLD_MAPID = 8;

	private const int NEW_FEDERATION_ROOT_AREA_ID = 4000;

	private const int MAX_AREA_PARENT_DEPTH = 50;

	private readonly int[] MengZhouAreas = new int[4] { 44001, 44002, 44003, 44004 };

	private readonly string[] AllDataLayers = new string[3] { "DataLayerRuntime_HideInLow", "DataLayerRuntime_HideInMedium", "DataLayerRuntime_HideInHigh" };

	private readonly Dictionary<EQualityHierarchyLevel, string[]> DataLayerHideLevelMap = new Dictionary<EQualityHierarchyLevel, string[]>
	{
		{
			EQualityHierarchyLevel.Low,
			new string[3] { "DataLayerRuntime_HideInLow", "DataLayerRuntime_HideInMedium", "DataLayerRuntime_HideInHigh" }
		},
		{
			EQualityHierarchyLevel.Medium,
			new string[2] { "DataLayerRuntime_HideInMedium", "DataLayerRuntime_HideInHigh" }
		},
		{
			EQualityHierarchyLevel.High,
			new string[1] { "DataLayerRuntime_HideInHigh" }
		}
	};

	private readonly Dictionary<int, EQualityHierarchyLevel> QualityLevelPCMap = new Dictionary<int, EQualityHierarchyLevel>
	{
		{
			0,
			EQualityHierarchyLevel.Low
		},
		{
			1,
			EQualityHierarchyLevel.Low
		},
		{
			2,
			EQualityHierarchyLevel.Medium
		},
		{
			3,
			EQualityHierarchyLevel.High
		},
		{
			4,
			EQualityHierarchyLevel.Highest
		},
		{
			5,
			EQualityHierarchyLevel.Highest
		}
	};

	private readonly Dictionary<int, EQualityHierarchyLevel> QualityLevelMobileMap = new Dictionary<int, EQualityHierarchyLevel>
	{
		{
			0,
			EQualityHierarchyLevel.Low
		},
		{
			1,
			EQualityHierarchyLevel.Low
		},
		{
			2,
			EQualityHierarchyLevel.Medium
		},
		{
			3,
			EQualityHierarchyLevel.High
		},
		{
			4,
			EQualityHierarchyLevel.Highest
		}
	};

	private readonly Dictionary<int, EQualityHierarchyLevel> QualityLevelPCMapDown = new Dictionary<int, EQualityHierarchyLevel>
	{
		{
			0,
			EQualityHierarchyLevel.Low
		},
		{
			1,
			EQualityHierarchyLevel.Low
		},
		{
			2,
			EQualityHierarchyLevel.Low
		},
		{
			3,
			EQualityHierarchyLevel.Medium
		},
		{
			4,
			EQualityHierarchyLevel.High
		},
		{
			5,
			EQualityHierarchyLevel.Highest
		}
	};

	private readonly Dictionary<int, EQualityHierarchyLevel> QualityLevelMobileMapDown = new Dictionary<int, EQualityHierarchyLevel>
	{
		{
			0,
			EQualityHierarchyLevel.Low
		},
		{
			1,
			EQualityHierarchyLevel.Low
		},
		{
			2,
			EQualityHierarchyLevel.Low
		},
		{
			3,
			EQualityHierarchyLevel.Medium
		},
		{
			4,
			EQualityHierarchyLevel.High
		}
	};

	private readonly Dictionary<int, EQualityHierarchyLevel> QualityLevelMobileMapMengZhou = new Dictionary<int, EQualityHierarchyLevel>
	{
		{
			0,
			EQualityHierarchyLevel.Low
		},
		{
			1,
			EQualityHierarchyLevel.Low
		},
		{
			2,
			EQualityHierarchyLevel.Low
		},
		{
			3,
			EQualityHierarchyLevel.High
		},
		{
			4,
			EQualityHierarchyLevel.Highest
		}
	};

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<int, HashSet<int>?> SpecialMapAreas;

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<int, HashSet<int>?> SpecialMapAreasMobile;

	private static HierarchyLoadingController? _Instance;

	public static HierarchyLoadingController Instance => _Instance;

	private bool IsSpecialMapOrArea()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		AkiMapSource mapConfig = GameModeModel.Instance.MapConfig;
		int mapId = mapConfig.MapId;
		bool flag = Info.Instance.IsMobilePlatform();
		Dictionary<int, HashSet<int>> dictionary = SpecialMapAreas;
		if (flag)
		{
			dictionary = SpecialMapAreasMobile;
		}
		if (!dictionary.TryGetValue(mapId, out var value))
		{
			return false;
		}
		if (value == null)
		{
			return true;
		}
		int currentAreaId = AreaModel.Instance.GetCurrentAreaId(EAreaLevel.FirstLevel);
		return value.Contains(currentAreaId);
	}

	private bool IsMengZhouMap()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		AkiMapSource mapConfig = GameModeModel.Instance.MapConfig;
		if (mapConfig.MapId == 8)
		{
			int currentAreaId = AreaModel.Instance.GetCurrentAreaId(EAreaLevel.FirstLevel);
			return Array.IndexOf(MengZhouAreas, currentAreaId) >= 0;
		}
		return false;
	}

	private string[] GetHideDataLayerByImageQualityLevel(int level)
	{
		bool flag = Info.Instance.IsPcOrGamepadPlatform();
		bool flag2 = IsSpecialMapOrArea();
		Dictionary<int, EQualityHierarchyLevel> dictionary = (flag ? QualityLevelPCMap : QualityLevelMobileMap);
		if (flag2)
		{
			if (!Info.Instance.IsMobilePlatform() || !IsMengZhouMap())
			{
				dictionary = (flag ? QualityLevelPCMapDown : QualityLevelMobileMapDown);
			}
			else
			{
				dictionary = QualityLevelMobileMapMengZhou;
			}
		}
		if (!dictionary.ContainsKey(level))
		{
			return Array.Empty<string>();
		}
		EQualityHierarchyLevel key = dictionary[level];
		return DataLayerHideLevelMap.GetValueOrDefault(key, Array.Empty<string>());
	}

	private static bool IsInArea(int rootAreaId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable areaInfo = AreaModel.Instance.AreaInfo;
		int num;
		if (!areaInfo.HasValue)
		{
			num = 0;
		}
		else
		{
			Area valueOrDefault = areaInfo.GetValueOrDefault();
			num = valueOrDefault.AreaId;
		}
		int num2 = num;
		AreaConfig instance = AreaConfig.Instance;
		int num3 = 0;
		while (num2 > 0 && num3 < 50)
		{
			if (num2 == rootAreaId)
			{
				return true;
			}
			num2 = instance.GetParentAreaId(num2);
			num3++;
		}
		return false;
	}

	private void HookLoadDataLayers()
	{
		Log.Instance.Info((ELogModule)250, (ELogAuthor)95, "触发datalayer切换", default(ReadOnlySpan<(string, object)>));
		string[] allDataLayers;
		if (Info.Instance.IsLowMemoryDevice && GameModeModel.Instance.MapId == 8 && IsInArea(4000))
		{
			allDataLayers = AllDataLayers;
			foreach (string dataLayerName in allDataLayers)
			{
				RenderModuleController.Instance.SetWorldPartitionDataLayerState(dataLayerName, isEnable: false);
			}
			return;
		}
		UGameUserSettings gameUserSettings = UGameUserSettings.GetGameUserSettings();
		if (gameUserSettings == null)
		{
			Log.Instance.Info((ELogModule)250, (ELogAuthor)95, "GetGameUserSettings失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int gameQualitySettingLevel = gameUserSettings.GetGameQualitySettingLevel();
		string[] hideDataLayerByImageQualityLevel = GetHideDataLayerByImageQualityLevel(gameQualitySettingLevel);
		allDataLayers = AllDataLayers;
		foreach (string text in allDataLayers)
		{
			if (Array.IndexOf(hideDataLayerByImageQualityLevel, text) >= 0)
			{
				RenderModuleController.Instance.SetWorldPartitionDataLayerState(text, isEnable: false);
			}
			else
			{
				RenderModuleController.Instance.SetWorldPartitionDataLayerState(text, isEnable: true);
			}
		}
	}

	protected override bool OnInit()
	{
		AddEvents();
		return true;
	}

	protected override bool OnClear()
	{
		RemoveEvents();
		return true;
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.SetImageQualityWithValue, (Delegate)new Action<int>(OnSetImageQuality));
		EventSystem.Instance.Add(EEventName.EndTravelMap, (Action)OnEndTravelMap);
		EventSystem.Instance.Add(EEventName.ChangeArea, (Delegate)new Action<int?, int>(OnChangeArea));
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.SetImageQualityWithValue, (Delegate)new Action<int>(OnSetImageQuality));
		EventSystem.Instance.Remove(EEventName.EndTravelMap, (Action)OnEndTravelMap);
		EventSystem.Instance.Remove(EEventName.ChangeArea, (Delegate)new Action<int?, int>(OnChangeArea));
	}

	private void OnSetImageQuality(int settingLevel)
	{
		HookLoadDataLayers();
	}

	private void OnEndTravelMap()
	{
		HookLoadDataLayers();
	}

	private void OnChangeArea(int? preAreaId, int curAreaId)
	{
		HookLoadDataLayers();
	}

	public static HierarchyLoadingController GetOrCreateInstance()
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
		_Instance = new HierarchyLoadingController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static HierarchyLoadingController()
	{
		SpecialMapAreas = new Dictionary<int, HashSet<int>> { { 912, null } };
		SpecialMapAreasMobile = new Dictionary<int, HashSet<int>>
		{
			{ 912, null },
			{
				8,
				new HashSet<int> { 44001, 44002, 44003, 44004 }
			}
		};
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
