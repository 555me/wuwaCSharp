using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.DataLayerSwitch;
using UnrealEngine;

[Model(0)]
public class GameModeModel : ModelBase
{
	public const ETimeDilationType PAUSE_TYPE = ETimeDilationType.PhantomBattleArena;

	public bool IsSilentLogin;

	private bool HasGameModeDataInternal;

	private Nullable ModeInternal;

	private Dictionary<string, int>? LoadMapHandleMap;

	private bool NavMeshDoneInternal;

	private bool WorldDoneInternal;

	private bool WorldDoneAndLoadingClosedInternal;

	private bool ChangeModeStateInternal;

	private string MapPathInternal = "";

	private string LastMapPathInternal = "";

	private readonly List<APlayerStart> PlayerStartsInternal = new List<APlayerStart>();

	private readonly FName PlayerStreamingSourceTag = FNameUtil.GetCheckDynamicFName("Player");

	private AActor? VoxelStreamingSourceInternal;

	private AActor? StreamingSourceInternal;

	private Nullable MapConfigInternal;

	private Nullable InstanceDungeonInternal;

	private int MapIdInternal;

	private Nullable InstanceTypeInternal;

	private InstanceType LastInstanceTypeInternal;

	private bool IsMultiInternal;

	private bool UseWorldPartitionInternal;

	private bool IsTeleportInternal;

	private bool PlayTravelMp4Internal;

	private string? TravelMp4PathInternal;

	private bool TravelMp4PlayingInternal;

	private bool UseShowCenterTextInternal;

	private bool UseAsBlackScreenInternal;

	private EFadeInScreenShowType BlackScreenColorInternal = (EFadeInScreenShowType)1;

	public TransitionFlowPb? ShowCenterTextFlow;

	private readonly DataLayerSwitchContext switchDataLayerContext = new DataLayerSwitchContext();

	private Nullable Mp4FadeInScreenColorInternal;

	private Nullable Mp4FadeOutScreenColorInternal;

	private bool NeedOpenBlackScreenWhenTeleportDungeonInternal;

	private CustomPromise<bool>? ChangeSceneModePromiseInternal;

	private CustomPromise<bool>? ChangeSceneModeVoxelPromiseInternal;

	private CustomPromise<bool>? ChangeSceneModeStreamingPromiseInternal;

	public bool ForceDisableGamePaused;

	public bool PreAwakeEntityDuringLoad = true;

	public readonly HashSet<string> GamePausedReasons = new HashSet<string>();

	public readonly HashSet<string> DataLayerSet = new HashSet<string>();

	public readonly List<string> TempDataLayer = new List<string>();

	public readonly Dictionary<string, bool> MaterialParameterCollectionMap = new Dictionary<string, bool>();

	public readonly Dictionary<ETimeDilationType, float> TimeDilationMap = new Dictionary<ETimeDilationType, float>();

	private SceneInformation? JoinSceneInfoInternal;

	private bool IndependentStreaming;

	private readonly Dictionary<EStreamingSourceScaleType, float> StreamingSourceScalingTypes = new Dictionary<EStreamingSourceScaleType, float>();

	private bool SeparateCameraStreamingShapeOverridden;

	private int SeparateCameraStreamingAngle;

	private float SeparateCameraStreamingRadiusCm;

	private readonly Dictionary<EDisableHLODStreamingType, int> DisableHLODStreamingTypes = new Dictionary<EDisableHLODStreamingType, int>();

	private TransitionWithSpineLoadingPb? SpecialTransitionPbInternal;

	private TransitionPlayFlowPb? PlayFlowPbInternal;

	private ELoadingPhase LoadingPhaseInternal;

	public bool IsSameMapTraveling;

	public readonly LogProfiler LoadWorldProfiler = new LogProfiler("加载世界", false);

	public readonly LogProfiler OpenLoadingProfiler;

	public readonly LogProfiler OpenLevelProfiler;

	public readonly LogProfiler PreloadProfiler;

	public readonly LogProfiler PreloadApplyMaterialParameterCollectionProfiler;

	public readonly LogProfiler PreloadCommonAndEntityProfiler;

	public readonly LogProfiler PreloadControllerProfiler;

	public readonly LogProfiler PreloadCommonProfiler;

	public readonly LogProfiler PreloadEntitiesProfiler;

	public readonly LogProfiler PreloadDangoAbyssMonsterProfiler = new LogProfiler("子房间预加载团子深渊怪物实体", false);

	public readonly LogProfiler LoadDataLayerAndSubLevelProfiler;

	public readonly LogProfiler LoadSubLevelProfiler;

	public readonly LogProfiler LoadDataLayerProfiler;

	public readonly LogProfiler CheckVoxelStreamingSourceProfiler;

	public readonly LogProfiler CheckStreamingSourceProfiler;

	public readonly LogProfiler CreateEntitiesProfiler;

	public readonly LogProfiler WaitRenderAssetsProfiler;

	public readonly LogProfiler WorldDoneProfiler;

	public readonly LogProfiler OpenBattleViewProfiler;

	public readonly LogProfiler CloseLoadingProfiler;

	public readonly LogProfiler CloseLoadingPhaseOpenBattleViewProfiler;

	private Nullable BornLocationInternal;

	private Nullable BornRotatorInternal;

	private Vector? RoleLocationInternal;

	private GameModePromise? BeginLoadMapPromiseInternal;

	private GameModePromise? AfterJoinSceneNotifyPromiseInternal;

	private GameModePromise? OpenLevelPromiseInternal;

	private GameModePromise? StreamingCompletedInternal;

	private GameModePromise? VoxelStreamingCompletedInternal;

	private GameModePromise? LoadMultiFormationPromiseInternal;

	private GameModePromise? PreloadPromiseInternal;

	private GameModePromise? ApplyMaterialParameterCollectionPromiseInternal;

	private GameModePromise? ChangeSceneModeEndNotifyPromiseInternal;

	private TimerHandle? CheckStreamingCompletedTimerIdInternal;

	private TimerHandle? CheckRenderAssetsStreamingCompletedTimerIdInternal;

	private TimerHandle? CheckRenderAssetsTimeoutIdInternal;

	private GameModePromise? VideoStartPromiseInternal;

	private GameModePromise? OpenLoadingEndPromiseInternal;

	private GameModePromise? PlayFlowEndPromiseInternal;

	private bool RenderAssetDoneInternal;

	public bool EnableLoadMapMode = true;

	private ELoadMapMode LoadMapModeInternal;

	private bool ForceClientTravelInternal;

	public bool LoadMapControllerEnableWorldPartition;

	private Dictionary<string, HashSet<ULevelStreamingDynamic>>? LoadMapControllerDynamicStreamingLevelsInternal;

	private ITimeDilationData? CacheTimeDilationData;

	private static GameModeModel? _Instance;

	public SceneInformation? JoinSceneInfo
	{
		get
		{
			return JoinSceneInfoInternal;
		}
		set
		{
			JoinSceneInfoInternal = value;
		}
	}

	public ELoadingPhase LoadingPhase
	{
		get
		{
			return LoadingPhaseInternal;
		}
		set
		{
			LoadingPhaseInternal = value;
		}
	}

	public bool Loading => LoadingPhaseInternal > ELoadingPhase.Finished;

	public bool HasGameModeData
	{
		get
		{
			return HasGameModeDataInternal;
		}
		set
		{
			HasGameModeDataInternal = value;
		}
	}

	public Nullable Mode
	{
		get
		{
			return ModeInternal;
		}
		set
		{
			ModeInternal = value;
		}
	}

	public string MapPath
	{
		get
		{
			return MapPathInternal;
		}
		set
		{
			MapPathInternal = value;
		}
	}

	public string LastMapPath => LastMapPathInternal;

	public bool MapDone
	{
		get
		{
			if (LoadMapHandleMap != null)
			{
				return LoadMapHandleMap.Count == 0;
			}
			return false;
		}
	}

	public bool NavMeshDone
	{
		get
		{
			return NavMeshDoneInternal;
		}
		set
		{
			NavMeshDoneInternal = value;
		}
	}

	public bool WorldDone
	{
		get
		{
			return WorldDoneInternal;
		}
		set
		{
			WorldDoneInternal = value;
		}
	}

	public bool WorldDoneAndLoadingClosed
	{
		get
		{
			return WorldDoneAndLoadingClosedInternal;
		}
		set
		{
			WorldDoneAndLoadingClosedInternal = value;
		}
	}

	public APlayerStart[] PlayerStarts => PlayerStartsInternal.ToArray();

	public AkiMapSource MapConfig
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return MapConfigInternal.Value;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			MapConfigInternal = value;
		}
	}

	public Nullable InstanceDungeon => InstanceDungeonInternal;

	public int MapId
	{
		get
		{
			return MapIdInternal;
		}
		set
		{
			MapIdInternal = value;
		}
	}

	public InstanceType InstanceType
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			if (!InstanceTypeInternal.HasValue)
			{
				return (InstanceType)0;
			}
			return InstanceTypeInternal.Value;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			InstanceTypeInternal = value;
		}
	}

	public InstanceType LastInstanceType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return LastInstanceTypeInternal;
		}
	}

	public bool IsMulti
	{
		get
		{
			return IsMultiInternal;
		}
		set
		{
			IsMultiInternal = value;
		}
	}

	public bool ChangeModeState
	{
		get
		{
			return ChangeModeStateInternal;
		}
		set
		{
			ChangeModeStateInternal = value;
		}
	}

	public bool PlayTravelMp4
	{
		get
		{
			return PlayTravelMp4Internal;
		}
		set
		{
			PlayTravelMp4Internal = value;
		}
	}

	public string? TravelMp4Path
	{
		get
		{
			return TravelMp4PathInternal;
		}
		set
		{
			TravelMp4PathInternal = value;
		}
	}

	public bool UseShowCenterText
	{
		get
		{
			return UseShowCenterTextInternal;
		}
		set
		{
			UseShowCenterTextInternal = value;
		}
	}

	public bool UseAsBlackScreen
	{
		get
		{
			return UseAsBlackScreenInternal;
		}
		set
		{
			UseAsBlackScreenInternal = value;
		}
	}

	public EFadeInScreenShowType BlackScreenColor
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return BlackScreenColorInternal;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			BlackScreenColorInternal = value;
		}
	}

	public bool TravelMp4Playing
	{
		get
		{
			return TravelMp4PlayingInternal;
		}
		set
		{
			TravelMp4PlayingInternal = value;
		}
	}

	public DataLayerSwitchContext SwitchDataLayerContext => switchDataLayerContext;

	public bool DataLayerSwitching => switchDataLayerContext.DataLayerSwitching;

	public Nullable Mp4FadeInScreenColor
	{
		get
		{
			return Mp4FadeInScreenColorInternal;
		}
		set
		{
			Mp4FadeInScreenColorInternal = value;
		}
	}

	public Nullable Mp4FadeOutScreenColor
	{
		get
		{
			return Mp4FadeOutScreenColorInternal;
		}
		set
		{
			Mp4FadeOutScreenColorInternal = value;
		}
	}

	public bool NeedOpenBlackScreenWhenTeleportDungeon
	{
		get
		{
			return NeedOpenBlackScreenWhenTeleportDungeonInternal;
		}
		set
		{
			NeedOpenBlackScreenWhenTeleportDungeonInternal = value;
		}
	}

	public CustomPromise<bool>? ChangeSceneModePromise => ChangeSceneModePromiseInternal;

	public CustomPromise<bool>? ChangeSceneModeVoxelPromise => ChangeSceneModeVoxelPromiseInternal;

	public CustomPromise<bool>? ChangeSceneModeStreamingPromise => ChangeSceneModeStreamingPromiseInternal;

	public AActor? VoxelStreamingSource => VoxelStreamingSourceInternal;

	public AActor? StreamingSource => StreamingSourceInternal;

	public bool UseWorldPartition
	{
		get
		{
			return UseWorldPartitionInternal;
		}
		set
		{
			UseWorldPartitionInternal = value;
		}
	}

	public bool IsTeleport
	{
		get
		{
			return IsTeleportInternal;
		}
		set
		{
			IsTeleportInternal = value;
		}
	}

	public Nullable BornLocation => BornLocationInternal;

	public Nullable BornRotator => BornRotatorInternal;

	public Vector? RoleLocation => RoleLocationInternal;

	public TransitionWithSpineLoadingPb? SpecialTransitionPb
	{
		get
		{
			return SpecialTransitionPbInternal;
		}
		set
		{
			SpecialTransitionPbInternal = value;
		}
	}

	public TransitionPlayFlowPb? PlayFlowPb
	{
		get
		{
			return PlayFlowPbInternal;
		}
		set
		{
			PlayFlowPbInternal = value;
		}
	}

	public GameModePromise? BeginLoadMapPromise => BeginLoadMapPromiseInternal;

	public GameModePromise? AfterJoinSceneNotifyPromise => AfterJoinSceneNotifyPromiseInternal;

	public GameModePromise? OpenLevelPromise => OpenLevelPromiseInternal;

	public GameModePromise? StreamingCompleted => StreamingCompletedInternal;

	public GameModePromise? VoxelStreamingCompleted => VoxelStreamingCompletedInternal;

	public GameModePromise? LoadMultiFormationPromise
	{
		get
		{
			return LoadMultiFormationPromiseInternal;
		}
		set
		{
			LoadMultiFormationPromiseInternal = value;
		}
	}

	public GameModePromise? PreloadPromise => PreloadPromiseInternal;

	public GameModePromise? ApplyMaterialParameterCollectionPromise => ApplyMaterialParameterCollectionPromiseInternal;

	public GameModePromise? ChangeSceneModeEndNotifyPromise => ChangeSceneModeEndNotifyPromiseInternal;

	public TimerHandle? CheckStreamingCompletedTimerId
	{
		get
		{
			return CheckStreamingCompletedTimerIdInternal;
		}
		set
		{
			CheckStreamingCompletedTimerIdInternal = value;
		}
	}

	public TimerHandle? CheckRenderAssetsStreamingCompletedTimerId
	{
		get
		{
			return CheckRenderAssetsStreamingCompletedTimerIdInternal;
		}
		set
		{
			CheckRenderAssetsStreamingCompletedTimerIdInternal = value;
		}
	}

	public TimerHandle? CheckRenderAssetsTimeoutId
	{
		get
		{
			return CheckRenderAssetsTimeoutIdInternal;
		}
		set
		{
			CheckRenderAssetsTimeoutIdInternal = value;
		}
	}

	public GameModePromise? VideoStartPromise => VideoStartPromiseInternal;

	public GameModePromise? OpenLoadingEnd => OpenLoadingEndPromiseInternal;

	public GameModePromise? PlayFlowEndPromise => PlayFlowEndPromiseInternal;

	public bool RenderAssetDone
	{
		get
		{
			return RenderAssetDoneInternal;
		}
		set
		{
			RenderAssetDoneInternal = value;
		}
	}

	public ELoadMapMode LoadMapMode
	{
		get
		{
			return LoadMapModeInternal;
		}
		set
		{
			if (value >= ELoadMapMode.Max || value < ELoadMapMode.ClientTravel)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("loadMapMode", value);
				buffer[1] = ("MapPath", MapPath);
				instance.Error((ELogModule)83, (ELogAuthor)73, "f.副本.xlsx表AkiMapSource Sheet 填错LoadMapMode值", (ReadOnlySpan<(string, object)>)buffer);
				LoadMapModeInternal = ELoadMapMode.ClientTravel;
			}
			else
			{
				LoadMapModeInternal = value;
			}
		}
	}

	public bool ForceClientTravel
	{
		get
		{
			return ForceClientTravelInternal;
		}
		set
		{
			bool forceClientTravelInternal = ForceClientTravelInternal;
			ForceClientTravelInternal = value;
			EventSystem.Instance.Emit(EEventName.ForceClientTravelModify, forceClientTravelInternal, value);
		}
	}

	public Dictionary<string, HashSet<ULevelStreamingDynamic>> LoadMapControllerDynamicStreamingLevels
	{
		get
		{
			if (LoadMapControllerDynamicStreamingLevelsInternal == null)
			{
				LoadMapControllerDynamicStreamingLevelsInternal = new Dictionary<string, HashSet<ULevelStreamingDynamic>>();
			}
			return LoadMapControllerDynamicStreamingLevelsInternal;
		}
	}

	public static GameModeModel Instance => _Instance;

	public bool AddLoadMapHandle(string handle)
	{
		if (LoadMapHandleMap == null)
		{
			LoadMapHandleMap = new Dictionary<string, int>();
		}
		int valueOrDefault = LoadMapHandleMap.GetValueOrDefault(handle, 0);
		if (valueOrDefault != 0)
		{
			valueOrDefault = (LoadMapHandleMap[handle] = valueOrDefault + 1);
		}
		else
		{
			LoadMapHandleMap[handle] = 1;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("添加的Handle", handle);
		buffer[1] = ("Size", LoadMapHandleMap.Count);
		instance.Info((ELogModule)83, (ELogAuthor)3, "添加LoadMapHandle", (ReadOnlySpan<(string, object)>)buffer);
		return true;
	}

	public bool RemoveLoadMapHandle(string handle)
	{
		Dictionary<string, int>? loadMapHandleMap = LoadMapHandleMap;
		if (loadMapHandleMap == null || !loadMapHandleMap.ContainsKey(handle))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Handle", handle);
			buffer[1] = ("Size", LoadMapHandleMap?.Count);
			instance.Error((ELogModule)83, (ELogAuthor)3, "删除LoadMapHandle失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		int num = LoadMapHandleMap[handle];
		num--;
		if (num == 0)
		{
			LoadMapHandleMap.Remove(handle);
		}
		else
		{
			LoadMapHandleMap[handle] = num;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("删除的Handle", handle);
		buffer2[1] = ("Size", LoadMapHandleMap.Count);
		instance2.Info((ELogModule)83, (ELogAuthor)3, "删除LoadMapHandle", (ReadOnlySpan<(string, object)>)buffer2);
		return true;
	}

	public void SetInstanceDungeon(int value)
	{
		InstanceDungeonInternal = ConfigInstanceDungeonById.GetConfig(value, true);
	}

	public GameModeModel()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected Obj, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		OpenLoadingProfiler = LoadWorldProfiler.CreateChild("打开Loading", false);
		OpenLevelProfiler = LoadWorldProfiler.CreateChild("加载主Level", false);
		PreloadProfiler = LoadWorldProfiler.CreateChild("Preload阶段", false);
		PreloadApplyMaterialParameterCollectionProfiler = PreloadProfiler.CreateChild("应用MPC", false);
		PreloadCommonAndEntityProfiler = PreloadProfiler.CreateChild("预加载公共资源、实体资源", false);
		PreloadControllerProfiler = PreloadProfiler.CreateChild("预加载Controller资源", false);
		PreloadCommonProfiler = PreloadCommonAndEntityProfiler.CreateChild("预加载公共资源", false);
		PreloadEntitiesProfiler = PreloadCommonAndEntityProfiler.CreateChild("预加载实体", false);
		LoadDataLayerAndSubLevelProfiler = LoadWorldProfiler.CreateChild("加载DataLayer、加载子关卡", false);
		LoadSubLevelProfiler = LoadDataLayerAndSubLevelProfiler.CreateChild("加载子Level", false);
		LoadDataLayerProfiler = LoadDataLayerAndSubLevelProfiler.CreateChild("加载DataLayer", false);
		CheckVoxelStreamingSourceProfiler = LoadWorldProfiler.CreateChild("等待体素流送", false);
		CheckStreamingSourceProfiler = LoadWorldProfiler.CreateChild("等待场景流送", false);
		CreateEntitiesProfiler = LoadWorldProfiler.CreateChild("创建实体", false);
		WaitRenderAssetsProfiler = LoadWorldProfiler.CreateChild("等待渲染资源", false);
		WorldDoneProfiler = LoadWorldProfiler.CreateChild("WorldDone", false);
		OpenBattleViewProfiler = WorldDoneProfiler.CreateChild("打开主界面(WorldDone阶段)", false);
		CloseLoadingProfiler = LoadWorldProfiler.CreateChild("关闭Loading界面", false);
		CloseLoadingPhaseOpenBattleViewProfiler = CloseLoadingProfiler.CreateChild("打开主界面(关闭Loading阶段)", false);
	}

	public void AddPlayerStart(APlayerStart value)
	{
		PlayerStartsInternal.Add(value);
	}

	public void ClearPlayerStart()
	{
		PlayerStartsInternal.Clear();
	}

	public AActor CreateShapedStreamingSource(int sectorAngle = 100, float loadingRangeScale = 1f, float? radius = null)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		FStreamingSourceShape[] shapes = new FStreamingSourceShape[1]
		{
			new FStreamingSourceShape
			{
				bUseGridLoadingRange = !radius.HasValue,
				LoadingRangeScale = loadingRangeScale,
				Radius = radius.GetValueOrDefault(),
				bIsSector = true,
				SectorAngle = sectorAngle,
				Location = Vector.ZeroVector,
				Rotation = Rotator.ZeroRotator
			}
		};
		return CreateStreamingSource(MathUtils.Instance.DefaultTransformDouble, (EStreamingSourcePriority)128, (EStreamingSourceTargetBehavior)0, null, shapes);
	}

	public static AActor CreateIndependentStreamingSource(FName[] targetGrids, float loadingRange, EStreamingSourcePriority priority)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		FStreamingSourceShape[] shapes = new FStreamingSourceShape[1]
		{
			new FStreamingSourceShape
			{
				bUseGridLoadingRange = false,
				LoadingRangeScale = 1f,
				Radius = loadingRange,
				bIsSector = false,
				SectorAngle = 360f,
				Location = Vector.ZeroVector,
				Rotation = Rotator.ZeroRotator
			}
		};
		AActor val = CreateStreamingSource(FTransformDouble.Identity, priority, (EStreamingSourceTargetBehavior)0, targetGrids, shapes);
		if (((UnrealObject)val).IsValid())
		{
			UActorComponent componentByClass = val.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldPartitionStreamingSourceComponent.StaticClass()));
			UWorldPartitionStreamingSourceComponent val2 = (UWorldPartitionStreamingSourceComponent)(object)((componentByClass is UWorldPartitionStreamingSourceComponent) ? componentByClass : null);
			if (val2 != null && ((UnrealObject)val2).IsValid())
			{
				val2.EnableStreamingSource();
			}
		}
		return val;
	}

	private static AActor CreateStreamingSource(FTransformDouble transform, EStreamingSourcePriority priority, EStreamingSourceTargetBehavior targetBehavior, FName[]? targetGrids = null, FStreamingSourceShape[]? shapes = null)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		AActor val = ActorSystem.Instance.Get(AActor.StaticClass(), transform, (AActor)null, true);
		val.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USceneComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
		val.D_K2_SetActorLocation(transform.GetLocation(), false, ref WorldGlobal.SweepHitResult, false);
		UActorComponent val2 = val.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldPartitionStreamingSourceComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
		UWorldPartitionStreamingSourceComponent val3 = (UWorldPartitionStreamingSourceComponent)(object)((val2 is UWorldPartitionStreamingSourceComponent) ? val2 : null);
		val3.Priority = priority;
		val3.TargetBehavior = targetBehavior;
		if (targetGrids != null)
		{
			foreach (FName val4 in targetGrids)
			{
				val3.TargetGrids.Add(val4);
			}
		}
		if (shapes != null)
		{
			foreach (FStreamingSourceShape val5 in shapes)
			{
				val3.Shapes.Add(val5);
			}
		}
		val3.bStreamingSourceShouldBlockOnSlowStreaming = true;
		val3.DisableStreamingSource();
		return val;
	}

	public void ScaleStreamingSource(EStreamingSourceScaleType type, float scale)
	{
		if ((UKuroStaticLibrary.IsLowMemoryDevice() || type != EStreamingSourceScaleType.Plot) && (!StreamingSourceScalingTypes.TryGetValue(type, out var value) || value != scale))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Type", type);
			buffer[1] = ("Scale", scale);
			instance.Info((ELogModule)84, (ELogAuthor)61, "缩放流送源", (ReadOnlySpan<(string, object)>)buffer);
			StreamingSourceScalingTypes[type] = scale;
			UpdateStreamingSourceScale();
		}
	}

	public void CleanScaleStreamingSource(EStreamingSourceScaleType type)
	{
		if ((UKuroStaticLibrary.IsLowMemoryDevice() || type != EStreamingSourceScaleType.Plot) && StreamingSourceScalingTypes.Remove(type))
		{
			Log.Instance.Info((ELogModule)84, (ELogAuthor)61, "清理缩放流送源", new ReadOnlySpan<(string, object)>(("Type", (object)type)));
			UpdateStreamingSourceScale(forceUpdate: true);
		}
	}

	private float GetStreamingSourceScale()
	{
		float result = 1f;
		EStreamingSourceScaleType? eStreamingSourceScaleType = null;
		foreach (KeyValuePair<EStreamingSourceScaleType, float> streamingSourceScalingType in StreamingSourceScalingTypes)
		{
			if (!eStreamingSourceScaleType.HasValue || streamingSourceScalingType.Key <= eStreamingSourceScaleType.Value)
			{
				result = streamingSourceScalingType.Value;
				eStreamingSourceScaleType = streamingSourceScalingType.Key;
			}
		}
		return result;
	}

	public void SetSeparateCameraStreamingShapeOverride(bool enable, int angle, float radiusCm)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (enable)
		{
			if (!SeparateCameraStreamingShapeOverridden || SeparateCameraStreamingAngle != angle || SeparateCameraStreamingRadiusCm != radiusCm)
			{
				SeparateCameraStreamingShapeOverridden = true;
				SeparateCameraStreamingAngle = angle;
				SeparateCameraStreamingRadiusCm = radiusCm;
				ApplySeparateCameraStreamingShapeOverride();
			}
		}
		else
		{
			if (!SeparateCameraStreamingShapeOverridden)
			{
				return;
			}
			SeparateCameraStreamingShapeOverridden = false;
			AActor? streamingSourceInternal = StreamingSourceInternal;
			if (streamingSourceInternal != null && ((UnrealObject)streamingSourceInternal).IsValid())
			{
				UActorComponent componentByClass = StreamingSourceInternal.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldPartitionStreamingSourceComponent.StaticClass()));
				UWorldPartitionStreamingSourceComponent val = (UWorldPartitionStreamingSourceComponent)(object)((componentByClass is UWorldPartitionStreamingSourceComponent) ? componentByClass : null);
				if (val != null && ((UnrealObject)val).IsValid())
				{
					WpSlowStreamingControl.Instance.BeforeRestoreMainStreamingSource();
					val.Shapes.Empty(true);
				}
			}
			UpdateStreamingSourceScale(forceUpdate: true);
			Log.Instance.Info((ELogModule)84, (ELogAuthor)10, "恢复分屏主流送源配置", new ReadOnlySpan<(string, object)>(("scale", (object)GetStreamingSourceScale())));
		}
	}

	private void ApplySeparateCameraStreamingShapeOverride()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		if (!SeparateCameraStreamingShapeOverridden)
		{
			return;
		}
		AActor? streamingSourceInternal = StreamingSourceInternal;
		if (streamingSourceInternal != null && ((UnrealObject)streamingSourceInternal).IsValid())
		{
			UActorComponent componentByClass = StreamingSourceInternal.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldPartitionStreamingSourceComponent.StaticClass()));
			UWorldPartitionStreamingSourceComponent val = (UWorldPartitionStreamingSourceComponent)(object)((componentByClass is UWorldPartitionStreamingSourceComponent) ? componentByClass : null);
			if (val != null && ((UnrealObject)val).IsValid())
			{
				val.Shapes.Empty(true);
				val.Shapes.Add(new FStreamingSourceShape
				{
					bUseGridLoadingRange = false,
					LoadingRangeScale = 1f,
					Radius = SeparateCameraStreamingRadiusCm,
					bIsSector = true,
					SectorAngle = SeparateCameraStreamingAngle
				});
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("source", ((UnrealUObject)StreamingSourceInternal).GetName());
				buffer[1] = ("angle", SeparateCameraStreamingAngle);
				buffer[2] = ("radiusMeters", SeparateCameraStreamingRadiusCm / 100f);
				instance.Info((ELogModule)84, (ELogAuthor)10, "修改分屏主流送源配置", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	private void UpdateStreamingSourceScale(bool forceUpdate = false)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected Obj, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected Obj, but got Unknown
		if (SeparateCameraStreamingShapeOverridden || (!forceUpdate && StreamingSourceScalingTypes.Count == 0))
		{
			return;
		}
		AActor? streamingSourceInternal = StreamingSourceInternal;
		if (streamingSourceInternal == null || !((UnrealObject)streamingSourceInternal).IsValid())
		{
			return;
		}
		UActorComponent componentByClass = StreamingSourceInternal.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldPartitionStreamingSourceComponent.StaticClass()));
		UWorldPartitionStreamingSourceComponent val = (UWorldPartitionStreamingSourceComponent)(object)((componentByClass is UWorldPartitionStreamingSourceComponent) ? componentByClass : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return;
		}
		if (StreamingSourceScalingTypes.Count > 0)
		{
			float streamingSourceScale = GetStreamingSourceScale();
			Log.Instance.Info((ELogModule)84, (ELogAuthor)61, "更新流送源缩放", new ReadOnlySpan<(string, object)>(("Scale", (object)streamingSourceScale)));
			int num = val.Shapes.Num();
			FStreamingSourceShape val2 = null;
			FStreamingSourceShape val3 = null;
			if (num > 0)
			{
				val2 = val.Shapes.Get(0);
			}
			if (num > 1)
			{
				val3 = val.Shapes.Get(1);
			}
			if ((UnrealScriptStructProxy)(object)val2 == (UnrealScriptStructProxy)null)
			{
				val2 = new FStreamingSourceShape
				{
					bUseGridLoadingRange = true,
					LoadingRangeScale = streamingSourceScale,
					Radius = 0f,
					bIsSector = false,
					SectorAngle = 360f,
					Location = Vector.ZeroVector,
					Rotation = Rotator.ZeroRotator
				};
				val.Shapes.Add(val2);
			}
			else
			{
				val2.LoadingRangeScale = streamingSourceScale;
			}
			if ((UnrealScriptStructProxy)(object)val3 == (UnrealScriptStructProxy)null)
			{
				val3 = new FStreamingSourceShape
				{
					bUseGridLoadingRange = false,
					LoadingRangeScale = 1f,
					Radius = 7000f,
					bIsSector = false,
					SectorAngle = 360f,
					Location = Vector.ZeroVector,
					Rotation = Rotator.ZeroRotator
				};
				val.Shapes.Add(val3);
			}
		}
		else
		{
			Log.Instance.Info((ELogModule)84, (ELogAuthor)61, "重置流送源缩放", default(ReadOnlySpan<(string, object)>));
			val.Shapes.Empty(true);
		}
	}

	public void DisableHLODStreaming(EDisableHLODStreamingType type, int level = 0)
	{
		if (!DisableHLODStreamingTypes.TryGetValue(type, out var value) || value != level)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Type", type);
			buffer[1] = ("Level", level);
			instance.Info((ELogModule)84, (ELogAuthor)61, "禁用流送HLOD", (ReadOnlySpan<(string, object)>)buffer);
			DisableHLODStreamingTypes[type] = level;
			UpdateHLODStreamingToggle();
		}
	}

	public void EnableHLODStreaming(EDisableHLODStreamingType type)
	{
		if (DisableHLODStreamingTypes.Remove(type))
		{
			Log.Instance.Info((ELogModule)84, (ELogAuthor)61, "开启流送HLOD", new ReadOnlySpan<(string, object)>(("Type", (object)type)));
			UpdateHLODStreamingToggle(forceUpdate: true);
		}
	}

	private int GetHLODStreamingToggleLevel()
	{
		int num = 2;
		foreach (KeyValuePair<EDisableHLODStreamingType, int> disableHLODStreamingType in DisableHLODStreamingTypes)
		{
			if (disableHLODStreamingType.Value < num)
			{
				num = disableHLODStreamingType.Value;
			}
		}
		return num;
	}

	private void UpdateHLODStreamingToggle(bool forceUpdate = false)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		if (!forceUpdate && DisableHLODStreamingTypes.Count == 0)
		{
			return;
		}
		AActor? streamingSourceInternal = StreamingSourceInternal;
		if (streamingSourceInternal == null || !((UnrealObject)streamingSourceInternal).IsValid())
		{
			return;
		}
		UActorComponent componentByClass = StreamingSourceInternal.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldPartitionStreamingSourceComponent.StaticClass()));
		UWorldPartitionStreamingSourceComponent val = (UWorldPartitionStreamingSourceComponent)(object)((componentByClass is UWorldPartitionStreamingSourceComponent) ? componentByClass : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return;
		}
		HashSet<FName> hashSet = new HashSet<FName>();
		for (int i = 0; i < val.TargetGrids.Num(); i++)
		{
			hashSet.Add(FNameUtil.GetDynamicFName(((object)val.TargetGrids.Get(i)/*cast due to constrained. prefix*/).ToString()).Value);
		}
		int hLODStreamingToggleLevel = GetHLODStreamingToggleLevel();
		if (hLODStreamingToggleLevel > 1)
		{
			Log.Instance.Info((ELogModule)84, (ELogAuthor)61, "重置HLOD流送", new ReadOnlySpan<(string, object)>(("Level", (object)hLODStreamingToggleLevel)));
			FName[] firstHLODGridNames = WorldDefine.firstHLODGridNames;
			foreach (FName item in firstHLODGridNames)
			{
				hashSet.Remove(item);
			}
			firstHLODGridNames = WorldDefine.secondHLODGridNames;
			foreach (FName item2 in firstHLODGridNames)
			{
				hashSet.Remove(item2);
			}
		}
		else
		{
			Log.Instance.Info((ELogModule)84, (ELogAuthor)61, "更新HLOD流送", new ReadOnlySpan<(string, object)>(("Level", (object)hLODStreamingToggleLevel)));
			FName[] firstHLODGridNames = WorldDefine.secondHLODGridNames;
			foreach (FName item3 in firstHLODGridNames)
			{
				hashSet.Add(item3);
			}
			if (hLODStreamingToggleLevel == 1)
			{
				firstHLODGridNames = WorldDefine.firstHLODGridNames;
				foreach (FName item4 in firstHLODGridNames)
				{
					hashSet.Remove(item4);
				}
			}
			else
			{
				firstHLODGridNames = WorldDefine.firstHLODGridNames;
				foreach (FName item5 in firstHLODGridNames)
				{
					hashSet.Add(item5);
				}
			}
		}
		val.TargetGrids.Empty(true);
		foreach (FName item6 in hashSet)
		{
			val.TargetGrids.Add(item6);
		}
		Log.Instance.Info((ELogModule)84, (ELogAuthor)61, "更新HLOD流送", new ReadOnlySpan<(string, object)>(("Enabled", (object)(DisableHLODStreamingTypes.Count == 0))));
	}

	public void InitStreamingSources()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		FRotator value = BornRotator.Value;
		FVectorDouble value2 = BornLocation.Value;
		FVectorDouble val = new FVectorDouble(1.0, 1.0, 1.0);
		FVector val2 = FVectorDouble.op_Implicit(ref val);
		FTransformDouble transform = new FTransformDouble(ref value, ref value2, ref val2);
		FName[] array = new FName[1] { WorldDefine.voxelGridName };
		AActor? voxelStreamingSourceInternal = VoxelStreamingSourceInternal;
		if (voxelStreamingSourceInternal != null && ((UnrealObject)voxelStreamingSourceInternal).IsValid())
		{
			AActor? voxelStreamingSourceInternal2 = VoxelStreamingSourceInternal;
			if (voxelStreamingSourceInternal2 != null)
			{
				voxelStreamingSourceInternal2.D_K2_SetActorLocation(transform.GetLocation(), false, ref WorldGlobal.SweepHitResult, false);
			}
		}
		else
		{
			VoxelStreamingSourceInternal = CreateStreamingSource(transform, (EStreamingSourcePriority)64, (EStreamingSourceTargetBehavior)0, array);
		}
		if (UKuroStaticLibrary.IsLowMemoryDevice())
		{
			FName[] array2 = new FName[array.Length + WorldDefine.lowMemoryDeviceExcludeGridNames.Length];
			array.CopyTo(array2, 0);
			WorldDefine.lowMemoryDeviceExcludeGridNames.CopyTo(array2, array.Length);
			array = array2;
		}
		AActor? streamingSourceInternal = StreamingSourceInternal;
		if (streamingSourceInternal != null && ((UnrealObject)streamingSourceInternal).IsValid())
		{
			AActor? streamingSourceInternal2 = StreamingSourceInternal;
			if (streamingSourceInternal2 != null)
			{
				streamingSourceInternal2.D_K2_SetActorLocation(transform.GetLocation(), false, ref WorldGlobal.SweepHitResult, false);
			}
		}
		else
		{
			StreamingSourceInternal = CreateStreamingSource(transform, (EStreamingSourcePriority)128, (EStreamingSourceTargetBehavior)1, array);
			StreamingSourceInternal.Tags.Add(PlayerStreamingSourceTag);
			UpdateStreamingSourceScale();
			UpdateHLODStreamingToggle();
		}
		ApplySeparateCameraStreamingShapeOverride();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Location", BornLocation);
		buffer[1] = ("Rotation", BornRotator);
		buffer[2] = ("TargetGrids", string.Join(", ", array));
		instance.Info((ELogModule)33, (ELogAuthor)7, "StreamingSource出生信息", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void DisableStreamingSources()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		AActor? voxelStreamingSourceInternal = VoxelStreamingSourceInternal;
		if (voxelStreamingSourceInternal != null && ((UnrealObject)voxelStreamingSourceInternal).IsValid())
		{
			UActorComponent componentByClass = VoxelStreamingSourceInternal.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldPartitionStreamingSourceComponent.StaticClass()));
			UWorldPartitionStreamingSourceComponent val = (UWorldPartitionStreamingSourceComponent)(object)((componentByClass is UWorldPartitionStreamingSourceComponent) ? componentByClass : null);
			if (val != null && ((UnrealObject)val).IsValid())
			{
				val.DisableStreamingSource();
			}
		}
		AActor? streamingSourceInternal = StreamingSourceInternal;
		if (streamingSourceInternal != null && ((UnrealObject)streamingSourceInternal).IsValid())
		{
			UActorComponent componentByClass2 = StreamingSourceInternal.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldPartitionStreamingSourceComponent.StaticClass()));
			UWorldPartitionStreamingSourceComponent val2 = (UWorldPartitionStreamingSourceComponent)(object)((componentByClass2 is UWorldPartitionStreamingSourceComponent) ? componentByClass2 : null);
			if (val2 != null && ((UnrealObject)val2).IsValid())
			{
				val2.DisableStreamingSource();
			}
		}
	}

	public bool AttachStreamingSourcesToActor(AActor? actor)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (!IndependentStreaming && actor != null)
		{
			AActor? streamingSourceInternal = StreamingSourceInternal;
			if (streamingSourceInternal != null && ((UnrealObject)streamingSourceInternal).IsValid())
			{
				AActor? voxelStreamingSourceInternal = VoxelStreamingSourceInternal;
				if (voxelStreamingSourceInternal != null && ((UnrealObject)voxelStreamingSourceInternal).IsValid())
				{
					StreamingSourceInternal.K2_AttachToActor(actor, FName.NAME_None, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, false, true);
					VoxelStreamingSourceInternal.K2_AttachToActor(actor, FName.NAME_None, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, false, true);
					return true;
				}
			}
		}
		return false;
	}

	public void StartIndependentStreaming(Nullable location = null)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		AActor? streamingSourceInternal = StreamingSourceInternal;
		if (streamingSourceInternal == null || !((UnrealObject)streamingSourceInternal).IsValid())
		{
			return;
		}
		AActor? voxelStreamingSourceInternal = VoxelStreamingSourceInternal;
		if (voxelStreamingSourceInternal == null || !((UnrealObject)voxelStreamingSourceInternal).IsValid())
		{
			return;
		}
		IndependentStreaming = true;
		AActor? streamingSourceInternal2 = StreamingSourceInternal;
		if (streamingSourceInternal2 != null)
		{
			streamingSourceInternal2.K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
		}
		AActor? voxelStreamingSourceInternal2 = VoxelStreamingSourceInternal;
		if (voxelStreamingSourceInternal2 != null)
		{
			voxelStreamingSourceInternal2.K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
		}
		if (location.HasValue)
		{
			AActor? streamingSourceInternal3 = StreamingSourceInternal;
			if (streamingSourceInternal3 != null)
			{
				streamingSourceInternal3.D_K2_SetActorLocation(location.Value, false, ref WorldGlobal.SweepHitResult, false);
			}
			AActor? voxelStreamingSourceInternal3 = VoxelStreamingSourceInternal;
			if (voxelStreamingSourceInternal3 != null)
			{
				voxelStreamingSourceInternal3.D_K2_SetActorLocation(location.Value, false, ref WorldGlobal.SweepHitResult, false);
			}
		}
	}

	public void DetachStreamingSourceFromActor()
	{
		AActor? streamingSourceInternal = StreamingSourceInternal;
		if (streamingSourceInternal != null && ((UnrealObject)streamingSourceInternal).IsValid())
		{
			AActor? voxelStreamingSourceInternal = VoxelStreamingSourceInternal;
			if (voxelStreamingSourceInternal != null && ((UnrealObject)voxelStreamingSourceInternal).IsValid())
			{
				StreamingSourceInternal.K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
				VoxelStreamingSourceInternal.K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
			}
		}
	}

	public void StopIndependentStreaming(AActor? actor = null)
	{
		IndependentStreaming = false;
		AttachStreamingSourcesToActor(actor);
	}

	public void SetBornInfo(IVector? bornLocation, IRotator? bornRotator)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		BornLocationInternal = ((bornLocation != null) ? new Nullable(new FVectorDouble(((IVector2D)bornLocation).X, ((IVector2D)bornLocation).Y, bornLocation.Z)) : ((Nullable)null));
		RoleLocationInternal = ((bornLocation != null) ? Vector.Create(bornLocation) : null);
		BornRotatorInternal = ((bornRotator != null) ? new Nullable(new FRotator(bornRotator.Pitch, bornRotator.Yaw, bornRotator.Roll)) : ((Nullable)null));
	}

	public void UpdateBornLocation(FVectorDouble location)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		RoleLocationInternal.Set(location.X, location.Y, location.Z);
	}

	public void FlushTempDataLayers()
	{
		foreach (string item in TempDataLayer)
		{
			DataLayerSet.Add(item);
		}
	}

	public bool AddDataLayer(string path)
	{
		if (DataLayerSet.Contains(path))
		{
			return false;
		}
		DataLayerSet.Add(path);
		return true;
	}

	public bool RemoveDataLayer(string path)
	{
		if (!HasDataLayer(path))
		{
			return false;
		}
		DataLayerSet.Remove(path);
		return true;
	}

	public bool HasDataLayer(string path)
	{
		return DataLayerSet.Contains(path);
	}

	public HashSet<string> GetAllDataLayers()
	{
		return DataLayerSet;
	}

	public void ClearLoadMapControllerData()
	{
		if (LoadMapControllerDynamicStreamingLevelsInternal != null)
		{
			LoadMapControllerDynamicStreamingLevelsInternal.Clear();
		}
		LoadMapControllerEnableWorldPartition = false;
	}

	public void CreatePromise()
	{
		BeginLoadMapPromiseInternal = new GameModePromise();
		AfterJoinSceneNotifyPromiseInternal = new GameModePromise();
		OpenLevelPromiseInternal = new GameModePromise();
		StreamingCompletedInternal = new GameModePromise();
		VoxelStreamingCompletedInternal = new GameModePromise();
		PreloadPromiseInternal = new GameModePromise();
		VideoStartPromiseInternal = new GameModePromise();
		OpenLoadingEndPromiseInternal = new GameModePromise();
		ApplyMaterialParameterCollectionPromiseInternal = new GameModePromise();
		PlayFlowEndPromiseInternal = new GameModePromise();
	}

	public void ResetPromise()
	{
		BeginLoadMapPromiseInternal = null;
		AfterJoinSceneNotifyPromiseInternal = null;
		OpenLevelPromiseInternal = null;
		StreamingCompletedInternal = null;
		VoxelStreamingCompletedInternal = null;
		PreloadPromiseInternal = null;
		LoadMultiFormationPromiseInternal = null;
		VideoStartPromiseInternal = null;
		OpenLoadingEndPromiseInternal = null;
		ApplyMaterialParameterCollectionPromiseInternal = null;
		PlayFlowEndPromiseInternal = null;
	}

	public void CreateChangeModePromise()
	{
		ChangeSceneModeEndNotifyPromiseInternal = new GameModePromise();
		ChangeSceneModePromiseInternal = new CustomPromise<bool>();
		ChangeSceneModeVoxelPromiseInternal = new CustomPromise<bool>();
		ChangeSceneModeStreamingPromiseInternal = new CustomPromise<bool>();
	}

	public void ResetChangeModePromise()
	{
		ChangeSceneModeEndNotifyPromiseInternal = null;
		ChangeSceneModePromiseInternal = null;
		ChangeSceneModeVoxelPromiseInternal = null;
		ChangeSceneModeStreamingPromiseInternal = null;
	}

	public void SkipChangeSceneModeWait()
	{
		ChangeSceneModePromiseInternal?.SetResult(true);
		ChangeSceneModeVoxelPromiseInternal?.SetResult(true);
		ChangeSceneModeStreamingPromiseInternal?.SetResult(true);
	}

	protected override bool OnLeaveLevel()
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		WpSlowStreamingControl.Instance.Reset();
		TempDataLayer.Clear();
		foreach (string item in DataLayerSet)
		{
			TempDataLayer.Add(item);
		}
		DataLayerSet.Clear();
		MaterialParameterCollectionMap.Clear();
		if (CheckStreamingCompletedTimerId != null)
		{
			TimerSystem.Instance.Remove(CheckStreamingCompletedTimerId);
			CheckStreamingCompletedTimerId = null;
		}
		LoadMapHandleMap = null;
		NavMeshDoneInternal = false;
		WorldDoneInternal = false;
		WorldDoneAndLoadingClosedInternal = false;
		LastMapPathInternal = MapPathInternal;
		MapPathInternal = "";
		MapIdInternal = 0;
		IsMultiInternal = false;
		LastInstanceTypeInternal = InstanceTypeInternal.GetValueOrDefault();
		InstanceTypeInternal = (InstanceType)0;
		MapConfigInternal = null;
		InstanceDungeonInternal = null;
		UseWorldPartitionInternal = false;
		IsTeleportInternal = false;
		RenderAssetDone = false;
		ResetPromise();
		CheckStreamingCompletedTimerIdInternal = null;
		CheckRenderAssetsStreamingCompletedTimerIdInternal = null;
		CheckRenderAssetsTimeoutIdInternal = null;
		return true;
	}

	protected override bool OnClear()
	{
		WpSlowStreamingControl.Instance.Reset();
		return ((ModelBase)this).OnClear();
	}

	protected override bool OnChangeMode()
	{
		ResetPromise();
		return true;
	}

	public void SetCacheTimeDilationValue(float value)
	{
		CacheTimeDilationData = new TimeDilationDataImpl
		{
			TimeDilation = value
		};
	}

	public ITimeDilationData? GetCacheTimeDilationValue()
	{
		return CacheTimeDilationData;
	}

	public void ClearCacheTimeDilationValue()
	{
		CacheTimeDilationData = null;
	}

	public static GameModeModel GetOrCreateInstance()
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
		_Instance = new GameModeModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GameModeModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
