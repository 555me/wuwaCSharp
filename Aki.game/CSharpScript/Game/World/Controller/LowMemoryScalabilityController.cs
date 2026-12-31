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

	private const int NEW_FEDERATION_ROOT_AREA_ID = 4000;

	private const int MAX_AREA_PARENT_DEPTH = 50;

	[StaticVariableRuleIgnore]
	private static readonly int[] MengZhouAreas;

	[StaticVariableRuleIgnore]
	private static readonly HashSet<int> NewFederationRootAreas;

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

	private const int IOS_STREAMING_POOL_SIZE_LOW_MEMORY = 50;

	private const int IOS_STREAMING_POOL_SIZE_FOR_MESHES_LOW_MEMORY = 50;

	private const int IOS_STREAMING_POOL_SIZE_IN_LOADING_LOW_MEMORY = 10;

	private const int IOS_STREAMING_POOL_SIZE_FOR_MESHES_IN_LOADING_LOW_MEMORY = 10;

	private const int IOS_STREAMING_POOL_SIZE_LOW_MEMORY_NEW_FEDERATION = 40;

	private const int IOS_STREAMING_POOL_SIZE_FOR_MESHES_LOW_MEMORY_NEW_FEDERATION = 40;

	private const int LOW_MEMORY_DUNGEON_ID = 1640;

	private const int IOS_DUNGEON_STREAMING_POOL_SIZE_LOW_MEMORY = 20;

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
		Log.Instance.Info((ELogModule)83, (ELogAuthor)61, "Init Mobile Low Memory Settings", default(ReadOnlySpan<(string, object)>));
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "wp.Runtime.UnloadHLODCellWhenAllHLODActorHidden 1", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "wp.Runtime.EnableHLODCellMappingOptimization 1", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.KuroSurfaceRipple.Enable 0", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.KuroInstanceGrassInteraction.Enabled 0", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.KuroWeaponEnvInteraction.Enabled 0", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "kuro.NiagaraFish.CountScale 0.5", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "kuro.NiagaraFish.MaxSimulationRate 15", (APlayerController)null);
	}

	private void OnEndTravelMap()
	{
		ScaleStreamingTextureOnEndTravelMap();
		OptimizeStreamingOnEndTravelMap();
		OptimizeStreamingGridRangeOnEndTravelMap();
	}

	public bool IsSpecialLowMemoryMap()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (IsMobileLowMemoryDevice && IsLowMemoryDungeon())
		{
			return true;
		}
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
		return IsInAreaHierarchy(value);
	}

	private static bool IsLowMemoryDungeon()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		if (!instanceDungeon.HasValue)
		{
			return false;
		}
		InstanceDungeon valueOrDefault = instanceDungeon.GetValueOrDefault();
		return valueOrDefault.Id == 1640;
	}

	private static bool IsNewFederationArea()
	{
		if (GameModeModel.Instance.MapId == 8)
		{
			return IsInAreaHierarchy(NewFederationRootAreas);
		}
		return false;
	}

	private static bool IsInAreaHierarchy(HashSet<int> areas)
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
			if (areas.Contains(num2))
			{
				return true;
			}
			num2 = instance.GetParentAreaId(num2);
			num3++;
		}
		return false;
	}

	public static bool IsMengZhouMap()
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
			if (IsNewFederationArea())
			{
				Log.Instance.Info((ELogModule)83, (ELogAuthor)37, "Apply Reduced Grid Loading Ranges In New Federation", default(ReadOnlySpan<(string, object)>));
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "wp.Runtime.OverrideGridLoadingRanges Grid_StaticMesh_3m=35;Grid_StaticMesh_6m=50;Grid_StaticMesh_12m=50;Grid_Collision=150;Grid_HLOD_12800=0;Grid_CustomSSSuperFar=1500;Grid_CustomSSuperFar=500;Grid_CustomSuperFar=200;Grid_Imposter_400=10;Grid_Imposter_800=10;Grid_Imposter_1600=10;", (APlayerController)null);
			}
			else if (IsMengZhouMap())
			{
				Log.Instance.Info((ELogModule)83, (ELogAuthor)37, "Apply Reduced Grid Loading Ranges In MengZhou", default(ReadOnlySpan<(string, object)>));
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "wp.Runtime.OverrideGridLoadingRanges Grid_StaticMesh_3m=35;Grid_StaticMesh_6m=50;Grid_StaticMesh_12m=50;Grid_Collision=150;Grid_HLOD_6400=0;Grid_CustomSSSuperFar=1500;Grid_CustomSSuperFar=500;Grid_CustomSuperFar=200;Grid_Imposter_400=10;Grid_Imposter_800=10;Grid_Imposter_1600=10;", (APlayerController)null);
			}
			else
			{
				Log.Instance.Info((ELogModule)83, (ELogAuthor)37, "Restore Default Low Memory Grid Loading Ranges", default(ReadOnlySpan<(string, object)>));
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
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		bool flag = IsLowMemoryDungeon();
		if (!bCanRefreshChaoYueHuiQuality || !ModelManager.Instance.IsInit)
		{
			return;
		}
		UWorld? world = GlobalData.World;
		if (world == null || !((UnrealObject)world).IsValid() || (!flag && !AreaModel.Instance.AreaInfo.HasValue))
		{
			return;
		}
		bool flag2 = IsNewFederationArea();
		if (!(flag | flag2) && (!GameModeModel.Instance.UseWorldPartition || !IsMengZhouMap() || !UKuroRenderingRuntimeBPPluginBPLibrary.IsWorldPartitionDataLayerEnable((UObject)(object)GlobalData.World, FNameUtil.GetDynamicFName("DataLayerRuntime_DLTask_37ZCZYH01") ?? FName.NAME_None)))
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
			ref(string, object) reference = ref buffer[0];
			object item;
			if (flag)
			{
				item = $"副本 {1640}";
			}
			else
			{
				item = (flag2 ? "新联邦" : "朝月会");
			}
			reference = ("scene", item);
			buffer[1] = ("originalValues", string.Join(", ", dictionary));
			buffer[2] = ("targetResolution", 60f);
			instance.Info((ELogModule)83, (ELogAuthor)95, "低内存场景画质：应用主画质与独立画质组降级", (ReadOnlySpan<(string, object)>)buffer);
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
			Log.Instance.Info((ELogModule)83, (ELogAuthor)95, "低内存场景画质：恢复主画质与独立画质组", new ReadOnlySpan<(string, object)>(("originalValues", (object)string.Join(", ", qualityValuesBeforeChaoYueHui))));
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
			Log.Instance.Info((ELogModule)83, (ELogAuthor)61, "ManuallyClearStreamingPool In IOS Low Memory for Special Map", default(ReadOnlySpan<(string, object)>));
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Streaming.PoolSize {10}", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Streaming.PoolSizeForMeshes {10}", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Streaming.MaxTempMemoryAllowed 5", (APlayerController)null);
		}
	}

	private void OnManuallyResetStreamingPool()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		if (IsSpecialLowMemoryMap() && IsMobileLowMemoryDevice && (int)Info.Instance.PlatformType == 1)
		{
			Log.Instance.Info((ELogModule)83, (ELogAuthor)61, "ManuallyResetStreamingPool In IOS Low Memory for Special Map", default(ReadOnlySpan<(string, object)>));
			var (value, value2) = GetLowMemoryPoolSizes();
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Streaming.PoolSize {value}", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Streaming.PoolSizeForMeshes {value2}", (APlayerController)null);
		}
	}

	private static (int PoolSize, int PoolSizeForMeshes) GetLowMemoryPoolSizes()
	{
		if (IsLowMemoryDungeon())
		{
			return (PoolSize: 20, PoolSizeForMeshes: 20);
		}
		if (IsNewFederationArea())
		{
			return (PoolSize: 40, PoolSizeForMeshes: 40);
		}
		return (PoolSize: 50, PoolSizeForMeshes: 50);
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
		MengZhouAreas = new int[4] { 44001, 44002, 44003, 44004 };
		NewFederationRootAreas = new HashSet<int> { 4000 };
		Dictionary<int, HashSet<int>> dictionary = new Dictionary<int, HashSet<int>>
		{
			{ 906, null },
			{ 912, null }
		};
		Dictionary<int, HashSet<int>> dictionary2 = dictionary;
		HashSet<int> hashSet = new HashSet<int>();
		int[] mengZhouAreas = MengZhouAreas;
		foreach (int item in mengZhouAreas)
		{
			hashSet.Add(item);
		}
		hashSet.Add(4000);
		dictionary2.Add(8, hashSet);
		LowMemoryMapAreas = dictionary;
		ChaoYueHuiQualityCVars = new string[5] { "sg.KuroRenderQuality", "sg.PostProcessQuality", "sg.EffectsQuality", "sg.ShadowQuality", "r.ScreenPercentage" };
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
