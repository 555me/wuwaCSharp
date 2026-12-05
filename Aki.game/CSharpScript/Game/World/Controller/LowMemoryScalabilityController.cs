using System;
using System.Collections.Generic;
using System.Globalization;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Manager;
using CSharpScript.Game.Module.Area;
using UnrealEngine;

namespace CSharpScript.Game.World.Controller;

public class LowMemoryScalabilityController : ControllerBase
{
	private const int XUEYUAN_MAPID = 906;

	private const int WXSG_MAPID = 912;

	private const int MAIN_WORLD_MAPID = 8;

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<int, HashSet<int>?> LowMemoryMapAreas;

	private const float LARGE_BUILDING_TEXTURE_FACTOR = 0.5f;

	private const float LARGE_BUILDING_TEXTURE_FACTOR_LOW_MEMORY = 0.2f;

	private const float HUGE_BUILDING_TEXTURE_FACTOR = 0.3f;

	private const float HUGE_BUILDING_TEXTURE_FACTOR_LOW_MEMORY = 0.15f;

	private const float HUGE_ROC_TEXTURE_FACTOR = 0.3f;

	private const float HUGE_ROC_TEXTURE_FACTOR_LOW_MEMORY = 0.15f;

	private const int UNCLASSIFIED_TEXTURE_FACTOR = 1;

	private const float UNCLASSIFIED_TEXTURE_FACTOR_LOW_MEMORY = 0.8f;

	private const int IOS_STREAMING_POOL_SIZE_LOW_MEMORY = 100;

	private const int IOS_STREAMING_POOL_SIZE_FOR_MESHES_LOW_MEMORY = 50;

	private const int IOS_STREAMING_POOL_SIZE_IN_LOADING_LOW_MEMORY = 50;

	private const int IOS_STREAMING_POOL_SIZE_FOR_MESHES_IN_LOADING_LOW_MEMORY = 20;

	private const string CHAO_YUE_HUI_DATA_LAYER = "DataLayerRuntime_DLTask_37ZCZYH01";

	private const string RENDER_QUALITY_CVAR = "sg.KuroRenderQuality";

	private const float CHAO_YUE_HUI_SCREEN_PERCENTAGE = 60f;

	[StaticVariableRuleIgnore]
	private static readonly string[] ChaoYueHuiQualityCVars;

	private bool bEnableChaoYueHuiQuality;

	private bool bCanRefreshChaoYueHuiQuality;

	private Dictionary<string, float>? QualityValuesBeforeChaoYueHui;

	private static LowMemoryScalabilityController? _Instance;

	private bool IsMobileLowMemoryDevice => Info.Instance.IsLowMemoryDevice;

	public static LowMemoryScalabilityController Instance => _Instance;

	protected override bool OnInit()
	{
		if (!IsMobileLowMemoryDevice)
		{
			return true;
		}
		bEnableChaoYueHuiQuality = Info.Instance.IsMobilePlatform();
		if (bEnableChaoYueHuiQuality)
		{
			bCanRefreshChaoYueHuiQuality = true;
			EventSystem.Instance.Add(EEventName.ClearWorld, (Action)OnClearChaoYueHuiWorld);
			EventSystem.Instance.Add(EEventName.AfterLoadMap, (Action)OnChaoYueHuiMapReady);
			EventSystem.Instance.Add(EEventName.WorldPartitionDataLayerStateUpdated, (Action)OnDataLayerStateUpdated);
		}
		EventSystem.Instance.Add(EEventName.EndTravelMap, (Action)OnEndTravelMap);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.ChangeArea, (Delegate)new Action<int?, int>(OnChangeArea));
		EventSystem.Instance.Add(EEventName.OnManuallyClearStreamingPool, (Action)OnManuallyClearStreamingPool);
		EventSystem.Instance.Add(EEventName.OnManuallyResetStreamingPool, (Action)OnManuallyResetStreamingPool);
		if (IsMobileLowMemoryDevice)
		{
			InitMobileLowMemorySettings();
			ApplyLowMemoryPlannedLoadingRange();
		}
		return true;
	}

	protected override bool OnClear()
	{
		if (!IsMobileLowMemoryDevice)
		{
			return true;
		}
		if (bEnableChaoYueHuiQuality)
		{
			OnClearChaoYueHuiWorld();
			EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)OnClearChaoYueHuiWorld);
			EventSystem.Instance.Remove(EEventName.AfterLoadMap, (Action)OnChaoYueHuiMapReady);
			EventSystem.Instance.Remove(EEventName.WorldPartitionDataLayerStateUpdated, (Action)OnDataLayerStateUpdated);
			bEnableChaoYueHuiQuality = false;
		}
		EventSystem.Instance.Remove(EEventName.EndTravelMap, (Action)OnEndTravelMap);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.ChangeArea, (Delegate)new Action<int?, int>(OnChangeArea));
		EventSystem.Instance.Remove(EEventName.OnManuallyClearStreamingPool, (Action)OnManuallyClearStreamingPool);
		EventSystem.Instance.Remove(EEventName.OnManuallyResetStreamingPool, (Action)OnManuallyResetStreamingPool);
		UKuroBodySetupLibrary.EmptyClearWpBodySetupBlackList();
		return true;
	}

	private void InitMobileLowMemorySettings()
	{
		Log.Instance.Info((ELogModule)81, (ELogAuthor)61, "Init Mobile Low Memory Settings", default(ReadOnlySpan<(string, object)>));
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "wp.Runtime.UnloadHLODCellWhenAllHLODActorHidden 1", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "wp.Runtime.EnableHLODCellMappingOptimization 1", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.KuroSurfaceRipple.Enable 0", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.KuroInstanceGrassInteraction.Enabled 0", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.KuroWeaponEnvInteraction.Enabled 0", (APlayerController)null);
	}

	private void OnEndTravelMap()
	{
		ScaleStreamingTextureOnEndTravelMap();
		OptimizeStreamingOnEndTravelMap();
		OptimizeStreamingGridRangeOnEndTravelMap();
	}

	public bool IsSpecialLowMemoryMap()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		AkiMapSource mapConfig = GameModeModel.Instance.MapConfig;
		int mapId = mapConfig.MapId;
		if (!LowMemoryMapAreas.TryGetValue(mapId, out HashSet<int> value))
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

	public static bool IsMengZhouMap()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		AkiMapSource mapConfig = GameModeModel.Instance.MapConfig;
		int mapId = mapConfig.MapId;
		if (mapId == 8)
		{
			if (!LowMemoryMapAreas.TryGetValue(mapId, out HashSet<int> value))
			{
				return false;
			}
			if (value == null)
			{
				return false;
			}
			int currentAreaId = AreaModel.Instance.GetCurrentAreaId(EAreaLevel.FirstLevel);
			return value.Contains(currentAreaId);
		}
		return false;
	}

	private void ScaleStreamingTextureOnEndTravelMap()
	{
		float value = 0.5f;
		float value2 = 0.3f;
		float value3 = 0.3f;
		float value4 = 1f;
		if (IsSpecialLowMemoryMap())
		{
			value = 0.2f;
			value2 = 0.15f;
			value3 = 0.15f;
			value4 = 0.8f;
		}
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Streaming.GroupBoost.LargeBuildingTextureFactor {value}", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Streaming.GroupBoost.HugeBuildingTextureFactor {value2}", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Streaming.GroupBoost.HugeRocTextureFactor {value3}", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Streaming.GroupBoost.UnclassifiedTextureFactor {value4}", (APlayerController)null);
	}

	private void OptimizeStreamingOnEndTravelMap()
	{
		if (IsSpecialLowMemoryMap())
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "s.ContinuouslyIncrementalGCWhileLevelsPendingPurge 1", (APlayerController)null);
		}
		ApplyLowMemoryPlannedLoadingRange();
	}

	private void OnWorldDone()
	{
		OnEndTravelMap();
		WorldController.Instance.ManuallyResetStreamingPool();
		if (bEnableChaoYueHuiQuality)
		{
			RefreshChaoYueHuiQuality();
		}
	}

	private void OnChangeArea(int? preAreaId, int curAreaId)
	{
		OnWorldDone();
	}

	private void OptimizeStreamingGridRangeOnEndTravelMap()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		if (UKuroStaticLibrary.IsLowMemoryDevice() && (int)Info.Instance.PlatformType == 1)
		{
			if (IsMengZhouMap())
			{
				Log.Instance.Info((ELogModule)81, (ELogAuthor)37, "Enter MengZhouMap Set Grid_Collision Range 150", default(ReadOnlySpan<(string, object)>));
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "wp.Runtime.OverrideGridLoadingRanges Grid_StaticMesh_3m=35;Grid_StaticMesh_6m=50;Grid_StaticMesh_12m=50;Grid_Collision=150;Grid_HLOD_6400=0;Grid_CustomSSSuperFar=1500;Grid_CustomSSuperFar=500;Grid_CustomSuperFar=200;Grid_Imposter_400=10;Grid_Imposter_800=10;Grid_Imposter_1600=10;", (APlayerController)null);
			}
			else
			{
				Log.Instance.Info((ELogModule)81, (ELogAuthor)37, "Leave MengZhouMap Resume Grid_Collision Range", default(ReadOnlySpan<(string, object)>));
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "wp.Runtime.OverrideGridLoadingRanges Grid_StaticMesh_3m=35;Grid_StaticMesh_6m=50;Grid_StaticMesh_12m=50;", (APlayerController)null);
			}
		}
	}

	private void OnDataLayerStateUpdated()
	{
		RefreshChaoYueHuiQuality();
	}

	private void RefreshChaoYueHuiQuality()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (!bCanRefreshChaoYueHuiQuality || !ModelManager.Instance.IsInit)
		{
			return;
		}
		UWorld? world = GlobalData.World;
		if (world == null || !((UnrealObject)world).IsValid() || !AreaModel.Instance.AreaInfo.HasValue)
		{
			return;
		}
		if (!GameModeModel.Instance.UseWorldPartition || !IsMengZhouMap() || !UKuroRenderingRuntimeBPPluginBPLibrary.IsWorldPartitionDataLayerEnable((UObject)(object)GlobalData.World, FNameUtil.GetDynamicFName("DataLayerRuntime_DLTask_37ZCZYH01") ?? FName.NAME_None))
		{
			RestoreChaoYueHuiQuality();
		}
		else if (QualityValuesBeforeChaoYueHui == null && GameSettingsManager.Instance.IsGameSettingsAppliedOnOpenLoading)
		{
			Dictionary<string, float> dictionary = new Dictionary<string, float>();
			string[] chaoYueHuiQualityCVars = ChaoYueHuiQualityCVars;
			foreach (string text in chaoYueHuiQualityCVars)
			{
				dictionary.Add(text, UKismetSystemLibrary.GetConsoleVariableFloatValue(text));
			}
			QualityValuesBeforeChaoYueHui = dictionary;
			chaoYueHuiQualityCVars = ChaoYueHuiQualityCVars;
			foreach (string text2 in chaoYueHuiQualityCVars)
			{
				float num = ((text2 == "r.ScreenPercentage") ? 60f : 0f);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, text2 + " " + num.ToString(CultureInfo.InvariantCulture), (APlayerController)null);
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("dataLayer", "DataLayerRuntime_DLTask_37ZCZYH01");
			buffer[1] = ("originalValues", string.Join(", ", dictionary));
			buffer[2] = ("targetResolution", 60f);
			instance.Info((ELogModule)81, (ELogAuthor)95, "朝月会低内存设置：应用主画质与独立画质组降级", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void RestoreChaoYueHuiQuality()
	{
		if (QualityValuesBeforeChaoYueHui == null)
		{
			return;
		}
		UWorld? world = GlobalData.World;
		if (world != null && ((UnrealObject)world).IsValid())
		{
			Dictionary<string, float> qualityValuesBeforeChaoYueHui = QualityValuesBeforeChaoYueHui;
			string[] chaoYueHuiQualityCVars = ChaoYueHuiQualityCVars;
			foreach (string text in chaoYueHuiQualityCVars)
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, text + " " + qualityValuesBeforeChaoYueHui[text].ToString(CultureInfo.InvariantCulture), (APlayerController)null);
			}
			QualityValuesBeforeChaoYueHui = null;
			Log.Instance.Info((ELogModule)81, (ELogAuthor)95, "朝月会低内存设置：恢复主画质与独立画质组", new ReadOnlySpan<(string, object)>(("originalValues", (object)string.Join(", ", qualityValuesBeforeChaoYueHui))));
		}
	}

	private void OnClearChaoYueHuiWorld()
	{
		bCanRefreshChaoYueHuiQuality = false;
		RestoreChaoYueHuiQuality();
	}

	private void OnChaoYueHuiMapReady()
	{
		RestoreChaoYueHuiQuality();
		bCanRefreshChaoYueHuiQuality = true;
	}

	private void OnManuallyClearStreamingPool()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		if (IsSpecialLowMemoryMap() && IsMobileLowMemoryDevice && (int)Info.Instance.PlatformType == 1)
		{
			Log.Instance.Info((ELogModule)81, (ELogAuthor)61, "ManuallyClearStreamingPool In IOS Low Memory for Special Map", default(ReadOnlySpan<(string, object)>));
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Streaming.PoolSize {50}", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Streaming.PoolSizeForMeshes {20}", (APlayerController)null);
		}
	}

	private void OnManuallyResetStreamingPool()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		if (IsSpecialLowMemoryMap() && IsMobileLowMemoryDevice && (int)Info.Instance.PlatformType == 1)
		{
			Log.Instance.Info((ELogModule)81, (ELogAuthor)61, "ManuallyResetStreamingPool In IOS Low Memory for Special Map", default(ReadOnlySpan<(string, object)>));
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Streaming.PoolSize {100}", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Streaming.PoolSizeForMeshes {50}", (APlayerController)null);
		}
	}

	private void ApplyLowMemoryPlannedLoadingRange()
	{
		UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_Float("wp.Runtime.PlannedLoadingRangeScaleExtra", 0f);
	}

	public static LowMemoryScalabilityController GetOrCreateInstance()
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
		_Instance = new LowMemoryScalabilityController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LowMemoryScalabilityController()
	{
		LowMemoryMapAreas = new Dictionary<int, HashSet<int>>
		{
			{ 906, null },
			{ 912, null },
			{
				8,
				new HashSet<int> { 44001, 44002, 44003, 44004 }
			}
		};
		ChaoYueHuiQualityCVars = new string[5] { "sg.KuroRenderQuality", "sg.PostProcessQuality", "sg.EffectsQuality", "sg.ShadowQuality", "r.ScreenPercentage" };
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
