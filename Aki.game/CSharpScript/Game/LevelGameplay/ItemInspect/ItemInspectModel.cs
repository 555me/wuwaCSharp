using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Data.Level.ItemInspect;
using CSharpScript.Game.LevelGamePlay.ItemInspect.Effect;
using CSharpScript.Game.LevelGamePlay.ItemInspect.Point;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ItemInspect;

[Model(0)]
public class ItemInspectModel : ModelBase
{
	private const int GAME_PAD_SENSITIVITY = 20;

	private bool IsInitGlobal;

	private float InputSeedLimit;

	private float RotateInterpSpeed;

	private float ResetItemRotationSpeed;

	private string DarkStageMeshPath = "";

	private string DarkStageMaterialPath = "";

	private float DarkStageScreenDepth;

	private float DarkStageAlpha;

	private float DarkStageBlendTime;

	private float DarkStageBlendInterval;

	private readonly Dictionary<ETextUiType, EUiViewName> UiTypeToViewMap = new Dictionary<ETextUiType, EUiViewName>();

	private readonly ItemInspectEffectCenter EffectCenter = new ItemInspectEffectCenter();

	public bool CloseSkipConfirmBox;

	public bool OpenRangeDebug;

	public AActor? OriginItemActor;

	public AStaticMeshActor? DarkStageActor;

	public UMaterialInstanceDynamic? DarkStageMaterial;

	public TimerHandle? DarkStageBlendTimer;

	public int CurItemId;

	public bool ResettingItem;

	public Action? OnResetItemRotationFinish;

	public bool FocusRotating;

	public Action? OnFocusRotationFinish;

	public readonly Quat FocusTargetQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public float FocusRotationSpeed = 5f;

	public UCurveFloat? FocusRotationSpeedCurve;

	public float FocusRotationElapsedTime;

	public readonly Vector2D InputDirect = Vector2D.Create();

	public readonly Rotator TempRotator = Rotator.Create();

	public readonly Rotator TempRotator2 = Rotator.Create();

	public readonly Quat TargetQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public readonly Quat TempQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public readonly Vector TempVector = Vector.Create();

	public readonly List<IItemInspectVisiblePointData> VisiblePoints = new List<IItemInspectVisiblePointData>();

	public readonly List<IItemInspectVisiblePointData> VisiblePointsPool = new List<IItemInspectVisiblePointData>();

	public bool IsDragging;

	public bool IsDragSucceed;

	public bool IsDragSnapping;

	public float DragSnapElapsedSecond;

	public readonly Vector DragSnapStartLocation = Vector.Create();

	public AActor? DragItemActor;

	public AActor? DragTargetActor;

	public int DragTargetTagId;

	public float DragCheckDistance;

	public float DragPlaneDepth;

	public readonly Vector DragStartLocation = Vector.Create();

	public readonly Vector2D DragScreenPos = Vector2D.Create();

	public readonly Vector2D DragTargetScreenPos = Vector2D.Create();

	public readonly Vector2D DragGamepadInput = Vector2D.Create();

	public Action<int>? OnDragInteractSuccess;

	private bool IsItemPrefabReady;

	private bool IsOpenViewReady;

	private ItemInspectRangeChecker? RangeChecker;

	private EUiViewName? CurrentViewName;

	private ItemInspectPointManager? PointManager;

	private bool StageLifecycleLocked = true;

	private bool PendingEnterInitialStage;

	private Action? OnEnterInitialStageFinish;

	private float DragSensitivity;

	private float GamePadSensitivity;

	private IItemInspectFinishEffect? FinishEffect;

	private UTraceLineElement? LineElement;

	private Action<bool>? OnFinishItemInspect;

	private static ItemInspectModel? _Instance;

	public static ItemInspectModel Instance => _Instance;

	protected override bool OnInit()
	{
		UiTypeToViewMap[(ETextUiType)0] = EUiViewName.AstrologyItemInspectView;
		EffectCenter.Init();
		return true;
	}

	public void InitGlobalConfig(BP_ItemInspectGlobalConfig_C config)
	{
		InputSeedLimit = config.输入速度限制;
		RotateInterpSpeed = config.平滑插值旋转速度;
		ResetItemRotationSpeed = config.重置旋转速度;
		DarkStageMeshPath = ((FSoftObjectPtr)config.压暗网格体).ToAssetPathName();
		DarkStageMaterialPath = ((FSoftObjectPtr)config.压暗材质).ToAssetPathName();
		DarkStageScreenDepth = config.压暗屏幕深度;
		DarkStageAlpha = config.压暗不透明度;
		DarkStageBlendTime = config.压暗过渡时间;
		DarkStageBlendInterval = config.压暗过渡间隔;
		IsInitGlobal = true;
	}

	public bool IsInitGlobalConfig()
	{
		return IsInitGlobal;
	}

	public float GetInputSeedLimit()
	{
		return InputSeedLimit;
	}

	public float GetRotateInterpSpeed()
	{
		return RotateInterpSpeed;
	}

	public float GetResetItemRotationSpeed()
	{
		return ResetItemRotationSpeed;
	}

	public string GetDarkStageMeshPath()
	{
		return DarkStageMeshPath;
	}

	public string GetDarkStageMaterialPath()
	{
		return DarkStageMaterialPath;
	}

	public float GetDarkStageScreenDepth()
	{
		return DarkStageScreenDepth;
	}

	public float GetDarkStageAlpha()
	{
		return DarkStageAlpha;
	}

	public float GetDarkStageBlendTime()
	{
		return DarkStageBlendTime;
	}

	public float GetDarkStageBlendInterval()
	{
		return DarkStageBlendInterval;
	}

	public void InitData(ETextUiType uiType, float inputSensitivity, ItemInspectRangeChecker rangeChecker, ItemInspectPointManager pointManager, IItemInspectFinishEffect? finishEffect, UTraceLineElement lineElement, Action<bool>? onFinish = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (UiTypeToViewMap.TryGetValue(uiType, out var value))
		{
			CurrentViewName = value;
		}
		else
		{
			CurrentViewName = null;
		}
		DragSensitivity = inputSensitivity;
		GamePadSensitivity = inputSensitivity * 20f;
		RangeChecker = rangeChecker;
		PointManager = pointManager;
		StageLifecycleLocked = true;
		PendingEnterInitialStage = false;
		OnEnterInitialStageFinish = null;
		FinishEffect = finishEffect;
		LineElement = lineElement;
		OnFinishItemInspect = onFinish;
	}

	public void ClearData()
	{
		CurItemId = 0;
		InputDirect.Reset();
		ResetDragRuntime();
		OnDragInteractSuccess = null;
		EffectCenter.ClearEffects();
		VisiblePoints.Clear();
		VisiblePointsPool.Clear();
		IsItemPrefabReady = false;
		IsOpenViewReady = false;
		RangeChecker = null;
		CurrentViewName = null;
		PointManager = null;
		StageLifecycleLocked = true;
		PendingEnterInitialStage = false;
		OnEnterInitialStageFinish = null;
		FinishEffect = null;
		LineElement = null;
		DragSensitivity = 0f;
		GamePadSensitivity = 0f;
		OnFinishItemInspect = null;
		ResettingItem = false;
		OnResetItemRotationFinish = null;
		FocusRotating = false;
		OnFocusRotationFinish = null;
		FocusRotationSpeedCurve = null;
		FocusRotationElapsedTime = 0f;
		OriginItemActor = null;
		AStaticMeshActor? darkStageActor = DarkStageActor;
		if (darkStageActor != null && ((UnrealObject)darkStageActor).IsValid())
		{
			ActorSystem.Instance.Put("ItemInspect Clear", (AActor)(object)DarkStageActor, (TClearFunction)null);
		}
		DarkStageActor = null;
		DarkStageMaterial = null;
		TimerHandle? darkStageBlendTimer = DarkStageBlendTimer;
		if (darkStageBlendTimer != null)
		{
			darkStageBlendTimer.Remove();
		}
		DarkStageBlendTimer = null;
	}

	public void LoadPrefabReady()
	{
		IsItemPrefabReady = true;
	}

	public void OpenViewReady()
	{
		IsOpenViewReady = true;
	}

	public bool IsInspectReady()
	{
		if (IsItemPrefabReady)
		{
			return IsOpenViewReady;
		}
		return false;
	}

	public EUiViewName? GetViewName()
	{
		return CurrentViewName;
	}

	public ItemInspectRangeChecker? GetRangeChecker()
	{
		return RangeChecker;
	}

	public ItemInspectPointManager? GetPointManager()
	{
		return PointManager;
	}

	public bool IsStageLifecycleLocked()
	{
		return StageLifecycleLocked;
	}

	public void SetStageLifecycleLocked(bool locked)
	{
		StageLifecycleLocked = locked;
	}

	public bool IsPendingEnterInitialStage()
	{
		return PendingEnterInitialStage;
	}

	public void RequestEnterInitialStage(Action onFinish)
	{
		PendingEnterInitialStage = true;
		OnEnterInitialStageFinish = onFinish;
	}

	public Action? ConsumeEnterInitialStageRequest()
	{
		PendingEnterInitialStage = false;
		Action? onEnterInitialStageFinish = OnEnterInitialStageFinish;
		OnEnterInitialStageFinish = null;
		return onEnterInitialStageFinish;
	}

	public ItemInspectEffectCenter GetEffectCenter()
	{
		return EffectCenter;
	}

	public float GetDragSensitivity()
	{
		return DragSensitivity;
	}

	public float GetGamePadSensitivity()
	{
		return GamePadSensitivity;
	}

	public int GetMaxValidPointCount()
	{
		return PointManager?.GetMaxValidCount() ?? 0;
	}

	public int GetCheckedValidPointCount()
	{
		return PointManager?.GetCheckedValidCount() ?? 0;
	}

	public IItemInspectFinishEffect? GetFinishEffect()
	{
		return FinishEffect;
	}

	public UTraceLineElement? GetLineElement()
	{
		return LineElement;
	}

	public Action<bool>? GetFinishCallback()
	{
		return OnFinishItemInspect;
	}

	public void ResetDragRuntime()
	{
		IsDragging = false;
		IsDragSucceed = false;
		IsDragSnapping = false;
		DragSnapElapsedSecond = 0f;
		DragSnapStartLocation.Reset();
		DragItemActor = null;
		DragTargetActor = null;
		DragTargetTagId = 0;
		DragCheckDistance = 0f;
		DragPlaneDepth = 0f;
		DragScreenPos.Reset();
		DragTargetScreenPos.Reset();
		DragGamepadInput.Reset();
	}

	public static ItemInspectModel GetOrCreateInstance()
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
		_Instance = new ItemInspectModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ItemInspectModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
