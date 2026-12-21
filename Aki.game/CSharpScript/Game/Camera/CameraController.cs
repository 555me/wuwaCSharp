using System;
using System.Collections.Generic;
using System.Globalization;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using AkiClient.Game.Aki.Data.Camera;
using CSharpScript.Core.Common;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Gamepad;
using CSharpScript.Game.Module.SeamlessTravel;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

[TickController(0)]
public class CameraController : ControllerBase
{
	private class PendingCameraModeRequest
	{
		public bool IsEnter;

		public ECustomCameraMode Mode;

		public float BlendTime;

		public EViewTargetBlendFunction BlendFunction;

		public float BlendExp;

		public Action? Callback;

		public bool BMustCallback;

		public string CameraName = "MainCamera";

		public UCurveFloat? BlendCurve;
	}

	private const int SECOND_TO_MILLISECOND = 1000;

	private const double CONSTRAIN_ASPECT_RATIO = 1.76;

	private static readonly int ConstrainAspectRatioGameplayTag;

	[StaticVariableRuleIgnore]
	private static readonly (string Cvar, string SplitScreenValue)[] SeparateCameraDisabledCvars;

	[StaticVariableRuleIgnore]
	private static readonly (string Cvar, string SplitScreenValue)[] SeparateCameraDisabledCvarsMobileOnly;

	[StaticVariableRuleIgnore]
	private static readonly (string Cvar, string SplitScreenValue)[] SeparateCameraAnimationCvars;

	[StaticVariableRuleIgnore]
	public static readonly FViewTargetTransitionParams ViewTargetTransitionParams;

	private const bool CameraModeDebug = true;

	[StaticVariableRuleIgnore]
	private static readonly Vector2D TmpVector2D1;

	[StaticVariableRuleIgnore]
	private static readonly Vector2D TmpVector2D2;

	[StaticVariableRuleIgnore]
	private static readonly Vector2D TmpVector2D3;

	[StaticVariableRuleIgnore]
	private static readonly Vector2D TmpVector2D4;

	private readonly Dictionary<string, string> CachedFrameGenCvarValues = new Dictionary<string, string>();

	private readonly Dictionary<string, string> CachedAnimationCvarValues = new Dictionary<string, string>();

	private int BlendingSeparateCameraCount;

	private bool CameraModeMutex;

	private List<PendingCameraModeRequest> PendingCameraModeRequests = new List<PendingCameraModeRequest>();

	private const int CAMERA_MODE_MAX_PENDING_COUNT = 5;

	private bool IsDrainingCameraModeRequests;

	private const string EDITOR_PREVIEW_MAIN_CAMERA = "__EditorPreviewMainCamera";

	private static string? ActiveEditorPreviewOwner;

	private static Dictionary<string, EditorPreviewCameraOwnership>? _editorPreviewCameraOwnerships;

	private static HashSet<string>? _rejectedEditorPreviewOwners;

	private static bool IsEditorPreviewMainCameraActive;

	private static EditorPreviewMainCameraLayoutSnapshot? MainCameraLayoutSnapshot;

	private static CameraController? _Instance;

	public CameraModelInstance MainModel => CameraModel.Instance.MainModel;

	private static Dictionary<string, EditorPreviewCameraOwnership> EditorPreviewCameraOwnerships => _editorPreviewCameraOwnerships;

	private static HashSet<string> RejectedEditorPreviewOwners => _rejectedEditorPreviewOwners;

	public static CameraController Instance => _Instance;

	protected override bool OnInit()
	{
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add(EEventName.BeforeLoadMap, (Action)BeforeLoadMap);
		EventSystem.Instance.Add(EEventName.AfterLoadMap, (Action)AfterLoadMap);
		return ((ControllerBase)this).OnInit();
	}

	public void OnPossess(APawn? pawn, string cameraName = "MainCamera")
	{
		CameraModel instance = CameraModel.Instance;
		if (instance != null)
		{
			CameraModelInstance separateCameraModel = instance.GetSeparateCameraModel(cameraName);
			if (separateCameraModel != null)
			{
				separateCameraModel.FightCamera?.LogicComponent.SetPawn(pawn);
				separateCameraModel.SequenceCamera?.PlayerComponent.SetPawn(pawn);
			}
		}
	}

	private void CacheAndDisableAnimationCvars()
	{
		if (CachedAnimationCvarValues.Count <= 0)
		{
			(string, string)[] separateCameraAnimationCvars = SeparateCameraAnimationCvars;
			for (int i = 0; i < separateCameraAnimationCvars.Length; i++)
			{
				(string, string) tuple = separateCameraAnimationCvars[i];
				string item = tuple.Item1;
				string item2 = tuple.Item2;
				string text = UKismetSystemLibrary.GetConsoleVariableFloatValue(item).ToString("0.######", CultureInfo.InvariantCulture);
				CachedAnimationCvarValues[item] = text;
				Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[分屏相机]缓存动画期CVar", new ReadOnlySpan<(string, object)>((item, (object)text)));
				UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_String(item, item2);
			}
		}
	}

	private void RestoreAnimationCvars()
	{
		if (CachedAnimationCvarValues.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, string> cachedAnimationCvarValue in CachedAnimationCvarValues)
		{
			UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_String(cachedAnimationCvarValue.Key, cachedAnimationCvarValue.Value);
		}
		CachedAnimationCvarValues.Clear();
		Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[分屏相机]还原动画期CVar", default(ReadOnlySpan<(string, object)>));
	}

	private void EndAnimationCvarReservation(CameraModelInstance? model)
	{
		if (model != null && model.HasAnimationCvarReservation)
		{
			model.HasAnimationCvarReservation = false;
			if (--BlendingSeparateCameraCount <= 0)
			{
				BlendingSeparateCameraCount = 0;
				RestoreAnimationCvars();
			}
		}
	}

	private void CacheAndDisableFrameGenCvars()
	{
		if (CachedFrameGenCvarValues.Count > 0)
		{
			return;
		}
		(string, string)[] separateCameraDisabledCvars = SeparateCameraDisabledCvars;
		for (int i = 0; i < separateCameraDisabledCvars.Length; i++)
		{
			(string, string) tuple = separateCameraDisabledCvars[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			string text = UKismetSystemLibrary.GetConsoleVariableFloatValue(item).ToString("0.######", CultureInfo.InvariantCulture);
			CachedFrameGenCvarValues[item] = text;
			Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[分屏相机]缓存帧生成CVar", new ReadOnlySpan<(string, object)>((item, (object)text)));
			UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_String(item, item2);
		}
		if (Info.Instance.IsMobilePlatform())
		{
			separateCameraDisabledCvars = SeparateCameraDisabledCvarsMobileOnly;
			for (int i = 0; i < separateCameraDisabledCvars.Length; i++)
			{
				(string, string) tuple2 = separateCameraDisabledCvars[i];
				string item3 = tuple2.Item1;
				string item4 = tuple2.Item2;
				string text2 = UKismetSystemLibrary.GetConsoleVariableFloatValue(item3).ToString("0.######", CultureInfo.InvariantCulture);
				CachedFrameGenCvarValues[item3] = text2;
				Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[分屏相机]缓存帧生成CVar", new ReadOnlySpan<(string, object)>((item3, (object)text2)));
				UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_String(item3, item4);
			}
		}
		GameSettingsDeviceRender.Instance.TemporaryDisableDLSSG("Separate_Camera");
	}

	private void RestoreFrameGenCvars()
	{
		if (CachedFrameGenCvarValues.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, string> cachedFrameGenCvarValue in CachedFrameGenCvarValues)
		{
			UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_String(cachedFrameGenCvarValue.Key, cachedFrameGenCvarValue.Value);
		}
		CachedFrameGenCvarValues.Clear();
		GameSettingsDeviceRender.Instance.CancelTemporaryDisableDLSSG("Separate_Camera");
		Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[分屏相机]还原帧生成CVar", default(ReadOnlySpan<(string, object)>));
	}

	public CameraModelInstance InitSeparateCamera(string cameraName, Vector2D? initLocation = null, Vector2D? initSize = null, bool enableScissorOffset = false, bool enableLog = false)
	{
		CameraModelInstance cameraModelInstance = CameraModel.Instance.CreateSeparateCameraModel(cameraName);
		if (cameraName != "MainCamera")
		{
			CacheAndDisableFrameGenCvars();
		}
		if (enableLog)
		{
			Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[分屏相机]初始化分屏", default(ReadOnlySpan<(string, object)>));
		}
		Vector2D viewLocation = initLocation ?? Vector2D.Create();
		Vector2D viewSize = initSize ?? Vector2D.Create();
		cameraModelInstance.SetViewInfo(viewLocation, viewSize, enableScissorOffset);
		return cameraModelInstance;
	}

	public CameraModelInstance? GetSeparateCameraModel(string cameraName)
	{
		return CameraModel.Instance.GetSeparateCameraModel(cameraName);
	}

	public void FadeSeparateCamera(string cameraName, float fadeTime, Vector2D? targetViewLocation = null, Vector2D? targetViewSize = null, bool enableScissorOffset = false, UCurveFloat? curveFloat = null, Action? callback = null, bool enableLog = false)
	{
		CameraModelInstance mode = CameraModel.Instance.CreateSeparateCameraModel(cameraName);
		Vector2D targetViewLocation2 = targetViewLocation ?? Vector2D.Create();
		Vector2D targetViewSize2 = targetViewSize ?? Vector2D.Create();
		if (enableLog)
		{
			Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[分屏相机]开始调整分屏", default(ReadOnlySpan<(string, object)>));
		}
		if (!mode.HasAnimationCvarReservation)
		{
			mode.HasAnimationCvarReservation = true;
			if (++BlendingSeparateCameraCount == 1)
			{
				CacheAndDisableAnimationCvars();
			}
		}
		mode.OnBlendStopped = () =>
		{
			EndAnimationCvarReservation(mode);
		};
		mode.SetTargetViewInfo(fadeTime, targetViewLocation2, targetViewSize2, enableScissorOffset, curveFloat, () =>
		{
			if (enableLog)
			{
				Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[分屏相机]副屏调整结束", default(ReadOnlySpan<(string, object)>));
			}
			callback?.Invoke();
		});
	}

	public void DestroySeparateCameraModel(string cameraName, float fadeTime = 0f, Vector2D? targetViewLocation = null, Vector2D? targetViewSize = null, bool enableScissorOffset = false, UCurveFloat? curveFloat = null, Action? callback = null)
	{
		Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[分屏相机]开始离开分屏", new ReadOnlySpan<(string, object)>(("cameraName", (object)cameraName)));
		FadeSeparateCamera(cameraName, fadeTime, targetViewLocation, targetViewSize, enableScissorOffset, curveFloat, () =>
		{
			CameraModel.Instance.DestroySeparateCameraModel(cameraName);
			if (!CameraModel.Instance.HasSeparateCamera())
			{
				RestoreFrameGenCvars();
			}
			Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[分屏相机]结束离开分屏", new ReadOnlySpan<(string, object)>(("cameraName", (object)cameraName)));
			callback?.Invoke();
		});
	}

	public CameraModelInstance? DetachSeparateCameraModel(string cameraName)
	{
		return CameraModel.Instance.DetachSeparateCameraModel(cameraName);
	}

	public void DestroyDetachedSeparateCameraModel(CameraModelInstance cameraModel)
	{
		cameraModel.Clear();
		CameraModel instance = CameraModel.Instance;
		if (instance != null && !instance.HasSeparateCamera())
		{
			RestoreFrameGenCvars();
		}
	}

	public void DestroySeparateCameraModelImmediately(string cameraName)
	{
		if (!(cameraName == "MainCamera"))
		{
			CameraModel.Instance.DestroySeparateCameraModel(cameraName);
			if (!CameraModel.Instance.HasSeparateCamera())
			{
				RestoreFrameGenCvars();
			}
		}
	}

	public void SetViewTarget(AActor? newViewTarget, string reason, float blendTime = 0f, EViewTargetBlendFunction blendFunction = (EViewTargetBlendFunction)0, float blendExp = 0f, bool? bLockOutgoing = null, bool? bKuroEnableBlend = null, string cameraName = "MainCamera", Action? callback = null, UCurveFloat? blendCurve = null)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Expected Obj, but got Unknown
		if (newViewTarget == null || !((UnrealObject)newViewTarget).IsValid())
		{
			Log.Instance.Warn((ELogModule)28, (ELogAuthor)6, "Camera not valid", default(ReadOnlySpan<(string, object)>));
			return;
		}
		APlayerController playerController = GetPlayerController();
		if (playerController == null)
		{
			return;
		}
		playerController.bShouldPerformFullTickWhenPaused = true;
		APlayerCameraManager playerCameraManager = GetPlayerCameraManager(cameraName);
		if (playerCameraManager == null || !((UnrealObject)playerCameraManager).IsValid())
		{
			return;
		}
		CameraModelInstance model = CameraModel.Instance.GetSeparateCameraModel(cameraName);
		if (model == null)
		{
			return;
		}
		model.CurrentCameraActor = newViewTarget;
		CameraModelInstance cameraModelInstance = model;
		UActorComponent componentByClass = newViewTarget.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UCameraComponent.StaticClass()));
		cameraModelInstance.CurrentCameraComponent = (UCameraComponent?)(object)((componentByClass is UCameraComponent) ? componentByClass : null);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("name", ((UnrealUObject)newViewTarget).GetName());
		buffer[1] = ("blendTime", blendTime);
		buffer[2] = ("reason", reason);
		instance.Info((ELogModule)28, (ELogAuthor)58, "绑定相机 SetViewTarget", (ReadOnlySpan<(string, object)>)buffer);
		ViewTargetTransitionParams.BlendTime = (CameraUtility.CharacterMovementBaseIsMoving() ? 0f : blendTime);
		ViewTargetTransitionParams.BlendFunction = TEnumAsByte<EViewTargetBlendFunction>.op_Implicit(blendFunction);
		ViewTargetTransitionParams.BlendExp = blendExp;
		ViewTargetTransitionParams.bLockOutgoing = bLockOutgoing == true;
		ViewTargetTransitionParams.bKuroEnableBlend = bKuroEnableBlend == true;
		ViewTargetTransitionParams.BlendCurve = blendCurve;
		playerCameraManager.ResetViewTarget(newViewTarget, ref ViewTargetTransitionParams);
		model.CurrentCameraComponent.bEnableScissorOffCenter = model.IsEnableScissorOffsetCenter();
		EventSystem.Instance.Emit(EEventName.CameraViewTargetChanged, CameraUtility.CharacterMovementBaseIsMoving() ? 0f : blendTime, cameraName);
		if (blendTime > 0f)
		{
			model.IsInCameraModeBlending = true;
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				model.IsInCameraModeBlending = false;
				callback?.Invoke();
			}), blendTime * 1000f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			model.IsInCameraModeBlending = false;
			callback?.Invoke();
		}
	}

	public void ResetViewTarget(float blendTime = 0f, EViewTargetBlendFunction blendFunction = (EViewTargetBlendFunction)0, float blendExp = 0f, string cameraName = "MainCamera", UCurveFloat? blendCurve = null)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		CameraModelInstance separateCameraModel = CameraModel.Instance.GetSeparateCameraModel(cameraName);
		if (separateCameraModel != null)
		{
			ViewTargetTransitionParams.BlendTime = blendTime;
			ViewTargetTransitionParams.BlendFunction = TEnumAsByte<EViewTargetBlendFunction>.op_Implicit(blendFunction);
			ViewTargetTransitionParams.BlendExp = blendExp;
			ViewTargetTransitionParams.bLockOutgoing = true;
			ViewTargetTransitionParams.bKuroEnableBlend = true;
			ViewTargetTransitionParams.BlendCurve = blendCurve;
			separateCameraModel.PlayerCameraManager.ResetViewTarget(separateCameraModel.CurrentCameraActor, ref ViewTargetTransitionParams);
			separateCameraModel.CurrentCameraComponent.bEnableScissorOffCenter = separateCameraModel.IsEnableScissorOffsetCenter();
		}
	}

	protected override void OnTick(float delta)
	{
		UpdateCameraLayout(delta);
		UpdateCameraTransform();
		UpdateCameraDitherRadius();
	}

	public bool EnterCameraMode(ECustomCameraMode mode, float blendTime = 0f, EViewTargetBlendFunction blendFunction = (EViewTargetBlendFunction)0, float blendExp = 0f, Action? callback = null, bool bMustCallback = false, string cameraName = "MainCamera", UCurveFloat? blendCurve = null)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("mode", mode);
		buffer[1] = ("blendTime", blendTime);
		buffer[2] = ("blendFunction", blendFunction);
		buffer[3] = ("blendExp", blendExp);
		buffer[4] = ("bMustCallback", bMustCallback);
		buffer[5] = ("cameraName", cameraName);
		instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraMode]EnterCameraMode", (ReadOnlySpan<(string, object)>)buffer);
		if (CameraModeMutex)
		{
			return PushPendingCameraModeRequest(isEnter: true, mode, blendTime, blendFunction, blendExp, callback, bMustCallback, cameraName, blendCurve);
		}
		CameraModeMutex = true;
		bool result;
		try
		{
			result = EnterCameraModeInternal(mode, blendTime, blendFunction, blendExp, callback, bMustCallback, cameraName, blendCurve);
		}
		finally
		{
			CameraModeMutex = false;
		}
		DrainPendingCameraModeRequests();
		return result;
	}

	private bool EnterCameraModeInternal(ECustomCameraMode mode, float blendTime, EViewTargetBlendFunction blendFunction, float blendExp, Action? callback, bool bMustCallback, string cameraName, UCurveFloat? blendCurve)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		if (mode == ECustomCameraMode.LockOn)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[CameraMode]战斗镜头不应主动切换，应由其他镜头退出时被动切换", new ReadOnlySpan<(string, object)>(("cameraName", (object)cameraName)));
			return false;
		}
		CameraModelInstance separateCameraModel = CameraModel.Instance.GetSeparateCameraModel(cameraName);
		if (separateCameraModel == null)
		{
			return false;
		}
		separateCameraModel.EnableMode(mode);
		if (separateCameraModel.IsInHigherMode(mode))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CurrentMode", separateCameraModel.CameraMode);
			buffer[1] = ("NewMode", mode);
			buffer[2] = ("Index", cameraName);
			instance.Warn((ELogModule)28, (ELogAuthor)58, "[CameraMode]意图进入较低优先级的镜头", (ReadOnlySpan<(string, object)>)buffer);
			if (bMustCallback)
			{
				callback?.Invoke();
			}
			return false;
		}
		return SwitchCameraMode(mode, blendTime, blendFunction, blendExp, callback, cameraName, blendCurve);
	}

	public bool ExitCameraMode(ECustomCameraMode mode, float blendTime = 0f, EViewTargetBlendFunction blendFunction = (EViewTargetBlendFunction)0, float blendExp = 0f, Action? callback = null, string cameraName = "MainCamera", UCurveFloat? blendCurve = null)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("mode", mode);
		buffer[1] = ("blendTime", blendTime);
		buffer[2] = ("blendFunction", blendFunction);
		buffer[3] = ("blendExp", blendExp);
		buffer[4] = ("cameraName", cameraName);
		instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraMode]ExitCameraMode", (ReadOnlySpan<(string, object)>)buffer);
		if (CameraModeMutex)
		{
			return PushPendingCameraModeRequest(isEnter: false, mode, blendTime, blendFunction, blendExp, callback, bMustCallback: true, cameraName, blendCurve);
		}
		CameraModeMutex = true;
		bool result;
		try
		{
			result = ExitCameraModeInternal(mode, blendTime, blendFunction, blendExp, callback, cameraName, blendCurve);
		}
		finally
		{
			CameraModeMutex = false;
		}
		DrainPendingCameraModeRequests();
		return result;
	}

	private bool ExitCameraModeInternal(ECustomCameraMode mode, float blendTime, EViewTargetBlendFunction blendFunction, float blendExp, Action? callback, string cameraName, UCurveFloat? blendCurve)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		CameraModelInstance separateCameraModel = CameraModel.Instance.GetSeparateCameraModel(cameraName);
		if (separateCameraModel == null)
		{
			return false;
		}
		if (mode == ECustomCameraMode.LockOn)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)14, "战斗镜头不应主动切换，应由其他镜头退出时被动切换", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		separateCameraModel.DisableMode(mode);
		return SwitchCameraMode(separateCameraModel.GetNextMode(), blendTime, blendFunction, blendExp, callback, cameraName, blendCurve);
	}

	private bool PushPendingCameraModeRequest(bool isEnter, ECustomCameraMode mode, float blendTime, EViewTargetBlendFunction blendFunction, float blendExp, Action? callback, bool bMustCallback, string cameraName, UCurveFloat? blendCurve)
	{
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		if (PendingCameraModeRequests.Count >= 5)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("IsEnter", isEnter);
			buffer[1] = ("Mode", mode);
			buffer[2] = ("CameraName", cameraName);
			instance.Error((ELogModule)28, (ELogAuthor)58, "[CameraMode]镜头模式切换嵌套请求过多，疑似循环调用，丢弃本次请求", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer2 = default;
		buffer2[0] = ("IsEnter", isEnter);
		buffer2[1] = ("mode", mode);
		buffer2[2] = ("blendTime", blendTime);
		buffer2[3] = ("blendFunction", blendFunction);
		buffer2[4] = ("blendExp", blendExp);
		buffer2[5] = ("bMustCallback", bMustCallback);
		buffer2[6] = ("cameraName", cameraName);
		instance2.Info((ELogModule)28, (ELogAuthor)58, "[CameraMode]PushPendingCameraModeRequest 镜头模式切换产生嵌套，加入队列待当前切换完成后执行", (ReadOnlySpan<(string, object)>)buffer2);
		PendingCameraModeRequests.Add(new PendingCameraModeRequest
		{
			IsEnter = isEnter,
			Mode = mode,
			BlendTime = blendTime,
			BlendFunction = blendFunction,
			BlendExp = blendExp,
			Callback = callback,
			BMustCallback = bMustCallback,
			CameraName = cameraName,
			BlendCurve = blendCurve
		});
		return true;
	}

	private void DrainPendingCameraModeRequests()
	{
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		if (IsDrainingCameraModeRequests)
		{
			return;
		}
		IsDrainingCameraModeRequests = true;
		try
		{
			Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraMode]PushPendingCameraModeRequest 开始处理等待", default(ReadOnlySpan<(string, object)>));
			int num = 0;
			while (PendingCameraModeRequests.Count > 0)
			{
				if (++num > 5)
				{
					Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[CameraMode]DrainPendingCameraModeRequests 镜头模式切换产生循环调用，丢弃剩余请求", new ReadOnlySpan<(string, object)>(("Remaining", (object)PendingCameraModeRequests.Count)));
					PendingCameraModeRequests.Clear();
					break;
				}
				PendingCameraModeRequest pendingCameraModeRequest = PendingCameraModeRequests[0];
				PendingCameraModeRequests.RemoveAt(0);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray9<(string, object)> buffer = default;
				buffer[0] = ("index", num - 1);
				buffer[1] = ("isEnter", pendingCameraModeRequest.IsEnter);
				buffer[2] = ("Mode", pendingCameraModeRequest.Mode);
				buffer[3] = ("isEnter", pendingCameraModeRequest.IsEnter);
				buffer[4] = ("BlendTime", pendingCameraModeRequest.BlendTime);
				buffer[5] = ("BlendFunction", pendingCameraModeRequest.BlendFunction);
				buffer[6] = ("BlendExp", pendingCameraModeRequest.BlendExp);
				buffer[7] = ("MustCallback", pendingCameraModeRequest.BMustCallback);
				buffer[8] = ("CameraName", pendingCameraModeRequest.CameraName);
				instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraMode]PushPendingCameraModeRequest 处理", (ReadOnlySpan<(string, object)>)buffer);
				if (pendingCameraModeRequest.IsEnter)
				{
					EnterCameraMode(pendingCameraModeRequest.Mode, pendingCameraModeRequest.BlendTime, pendingCameraModeRequest.BlendFunction, pendingCameraModeRequest.BlendExp, pendingCameraModeRequest.Callback, pendingCameraModeRequest.BMustCallback, pendingCameraModeRequest.CameraName, pendingCameraModeRequest.BlendCurve);
				}
				else
				{
					ExitCameraMode(pendingCameraModeRequest.Mode, pendingCameraModeRequest.BlendTime, pendingCameraModeRequest.BlendFunction, pendingCameraModeRequest.BlendExp, pendingCameraModeRequest.Callback, pendingCameraModeRequest.CameraName, pendingCameraModeRequest.BlendCurve);
				}
			}
		}
		finally
		{
			Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraMode]PushPendingCameraModeRequest 结束处理等待", default(ReadOnlySpan<(string, object)>));
			IsDrainingCameraModeRequests = false;
		}
	}

	public Rotator GetCameraRotation(Rotator outRotator, string cameraName = "MainCamera")
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		outRotator.Reset();
		CameraModelInstance separateCameraModel = CameraModel.Instance.GetSeparateCameraModel(cameraName);
		if (separateCameraModel == null)
		{
			return outRotator;
		}
		FightCameraLogicComponent fightCameraLogicComponent = separateCameraModel.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent != null && fightCameraLogicComponent.CameraSpecialGameplayController?.CheckIsInSpecialGameplay(5) == true)
		{
			FRotator cameraRotation = separateCameraModel.PlayerCameraManager.GetCameraRotation();
			outRotator.FromUeRotator(ref cameraRotation);
			return outRotator;
		}
		if (separateCameraModel.CameraMode == ECustomCameraMode.LockOn && !separateCameraModel.IsInCameraModeBlending && fightCameraLogicComponent != null)
		{
			outRotator.FromUeRotator(fightCameraLogicComponent.CameraRotation);
		}
		else
		{
			FRotator cameraRotation = separateCameraModel.PlayerCameraManager.GetCameraRotation();
			outRotator.FromUeRotator(ref cameraRotation);
		}
		return outRotator;
	}

	private bool SwitchCameraMode(ECustomCameraMode mode, float blendTime = 0f, EViewTargetBlendFunction blendFunction = (EViewTargetBlendFunction)0, float blendExp = 0f, Action? callback = null, string cameraName = "MainCamera", UCurveFloat? blendCurve = null)
	{
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		CameraModelInstance separateCameraModel = CameraModel.Instance.GetSeparateCameraModel(cameraName);
		if (separateCameraModel == null)
		{
			return false;
		}
		if (separateCameraModel.CameraMode == mode)
		{
			return false;
		}
		Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraMode]CameraManager.SwitchCameraMode:切换镜头模式", new ReadOnlySpan<(string, object)>(("mode", (object)mode)));
		separateCameraModel.SetCameraMode(mode);
		if (mode == ECustomCameraMode.Sequence || mode == ECustomCameraMode.Scene)
		{
			Global.CharacterCameraManager.StopAllCameraShakes(true);
		}
		ACameraActor newViewTarget;
		switch (mode)
		{
		case ECustomCameraMode.LockOn:
			newViewTarget = separateCameraModel.FightCamera.DisplayComponent.CameraActor;
			break;
		case ECustomCameraMode.Sequence:
			newViewTarget = (ACameraActor)(object)separateCameraModel.SequenceCamera.DisplayComponent.CineCamera;
			break;
		case ECustomCameraMode.Widget:
			newViewTarget = (ACameraActor)(object)separateCameraModel.WidgetCamera.DisplayComponent.CineCamera;
			break;
		case ECustomCameraMode.Scene:
			newViewTarget = (ACameraActor)(object)separateCameraModel.SceneCamera.DisplayComponent.CineCamera;
			break;
		case ECustomCameraMode.Orbital:
			newViewTarget = (ACameraActor)(object)separateCameraModel.OrbitalCamera.DisplayComponent.CineCamera;
			break;
		case ECustomCameraMode.Free:
			newViewTarget = separateCameraModel.FreeCamera.DisplayComponent.CameraActor;
			break;
		default:
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "CameraManager.SwitchCameraMode: 错误的镜头模式 ", new ReadOnlySpan<(string, object)>(("mode", (object)mode)));
			return false;
		}
		float blendTime2 = blendTime * CharacterModel.Instance.SelfCenteredTimeDilation;
		SetViewTarget((AActor?)(object)newViewTarget, "SwitchMode", blendTime2, blendFunction, blendExp, true, true, cameraName, callback, blendCurve);
		return true;
	}

	public void RefreshSequenceCamera(string cameraName = "MainCamera")
	{
		CameraModelInstance separateCameraModel = CameraModel.Instance.GetSeparateCameraModel(cameraName);
		if (separateCameraModel != null && separateCameraModel.CameraMode == ECustomCameraMode.Sequence)
		{
			SetViewTarget((AActor?)(object)separateCameraModel.SequenceCamera.DisplayComponent.CineCamera, "RefreshMode", 0f, (EViewTargetBlendFunction)0, 0f, false, false, cameraName);
		}
	}

	public void EnterDialogueMode(Vector interactPoint, bool delayBlendInDialogueCamera = false, float? specificOffsetRate = null, float? specificHeightOffset = null, string cameraName = "MainCamera")
	{
		CameraModel.Instance.GetSeparateCameraModel(cameraName)?.FightCamera.LogicComponent.EnterSequenceDialogue(interactPoint, delayBlendInDialogueCamera, specificOffsetRate, specificHeightOffset);
	}

	public void ExitDialogMode(string cameraName = "MainCamera")
	{
		CameraModel.Instance.GetSeparateCameraModel(cameraName)?.FightCamera.LogicComponent.ExitSequenceDialogue();
	}

	public void EnterCameraExplore(int id, Nullable lookAt1, Nullable lookAt2, float prepTime, float fadeDistance, float armLengthMin, float armLengthMax, string cameraName = "MainCamera")
	{
		CameraModel.Instance.GetSeparateCameraModel(cameraName)?.FightCamera.LogicComponent.EnterCameraExplore(id, lookAt1, lookAt2, prepTime, fadeDistance, armLengthMin, armLengthMax);
	}

	public void ExitCameraExplore(int id, string cameraName = "MainCamera")
	{
		CameraModel.Instance.GetSeparateCameraModel(cameraName)?.FightCamera.LogicComponent.ExitCameraExplore(id);
	}

	public ACameraActor SpawnCameraActor()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ACameraActor val = this.SpawnActor<ACameraActor>(ACameraActor.StaticClass());
		val.CameraComponent.bConstrainAspectRatio = false;
		return val;
	}

	public void SetInputEnable(object handler, bool bVisible, string cameraName = "MainCamera")
	{
		CameraModel.Instance.GetSeparateCameraModel(cameraName)?.FightCamera.LogicComponent.CameraInputController.SetInputEnable(handler, bVisible);
	}

	public BP_CineCamera_C SpawnCineCamera()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return this.SpawnActor<BP_CineCamera_C>(BP_CineCamera_C.StaticClass());
	}

	public T SpawnActor<T>(UClassStackOnlyPtr type) where T : AActor
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return (T)(object)ActorSystem.Instance.Get(type, MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
	}

	public ACharacter? GetCharacter()
	{
		return (ACharacter?)(object)Global.BaseCharacter;
	}

	public APlayerController? GetPlayerController()
	{
		return Global.PlayerController;
	}

	public TArray<SCamera_Setting> GetCameraConfigs(UDataTable? dataTable = null)
	{
		TArray<SCamera_Setting> CameraSettings = new TArray<SCamera_Setting>();
		BPL_CameraUtility_C.DtGetCameraConfigs(ref CameraSettings, dataTable, (UObject?)(object)GlobalData.World);
		return CameraSettings;
	}

	public TArray<SCameraConfig> GetCameraConfigList(UDataTable? dataTable = null)
	{
		TArray<SCameraConfig> CameraSettings = new TArray<SCameraConfig>();
		BPL_CameraUtility_C.DtGetCameraConfigList(ref CameraSettings, dataTable, (UObject?)(object)GlobalData.World);
		return CameraSettings;
	}

	public APlayerCameraManager GetMainPlayerCameraManager()
	{
		return Global.CharacterCameraManager;
	}

	public APlayerCameraManager? GetPlayerCameraManager(string cameraName = "MainCamera")
	{
		return CameraModel.Instance.GetSeparateCameraModel(cameraName)?.PlayerCameraManager;
	}

	public void SetTimeDilation(float timeDilation, string cameraName = "MainCamera")
	{
		CameraModelInstance separateCameraModel = CameraModel.Instance.GetSeparateCameraModel(cameraName);
		if (separateCameraModel != null)
		{
			((Entity)separateCameraModel.FightCamera).SetTimeDilation(timeDilation);
			((Entity)separateCameraModel.SequenceCamera).SetTimeDilation(timeDilation);
			((Entity)separateCameraModel.WidgetCamera).SetTimeDilation(timeDilation);
			((Entity)separateCameraModel.OrbitalCamera).SetTimeDilation(timeDilation);
			FreeCamera? freeCamera = separateCameraModel.FreeCamera;
			if (freeCamera != null)
			{
				((Entity)freeCamera).SetTimeDilation(timeDilation);
			}
			Global.CharacterCameraManager.CameraModifyCustomTimeDilation = timeDilation;
		}
	}

	public void PlayWorldCameraShake(Nullable shakeClass, Nullable location, float innerRadius, float outerRadius, float falloff, bool shakeTowardsEpicenter, string cameraName = "MainCamera")
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		CameraModelInstance separateCameraModel = CameraModel.Instance.GetSeparateCameraModel(cameraName);
		if (separateCameraModel != null && !IsSettlementCamera(cameraName) && !IsSequenceCameraInCinematic(cameraName))
		{
			if (separateCameraModel.ShakeModify > 0f)
			{
				UGameplayStatics.D_PlayWorldCameraShakeWithModifier((UObject)(object)GlobalData.World, shakeClass.GetValueOrDefault(), location.GetValueOrDefault(), innerRadius, outerRadius, falloff, shakeTowardsEpicenter, separateCameraModel.ShakeModify, CharacterModel.Instance.InverseSelfCenteredTimeDilation);
			}
			PlayForceFeedbackFromCameraShake(shakeClass, cameraName);
		}
	}

	public int PlayCameraShake(UClass? shakeClass, float? scale = null, Nullable playSpace = null, Nullable userPlaySpaceRot = null, bool playForceFeedback = false, bool stopManually = false, string cameraName = "MainCamera")
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		CameraModelInstance separateCameraModel = CameraModel.Instance.GetSeparateCameraModel(cameraName);
		if (separateCameraModel == null)
		{
			return -1;
		}
		if (!((UnrealObject)Global.CharacterCameraManager).IsValid())
		{
			return -1;
		}
		if (IsSettlementCamera(cameraName) || IsSequenceCameraInCinematic(cameraName))
		{
			return -1;
		}
		UCameraShakeBase val = Global.CharacterCameraManager.StartCameraShake(TSubclassOf<UCameraShakeBase>.op_Implicit(shakeClass), scale ?? 1f, playSpace.GetValueOrDefault(), userPlaySpaceRot.GetValueOrDefault(), CharacterModel.Instance.InverseSelfCenteredTimeDilation);
		if (playForceFeedback)
		{
			PlayForceFeedbackFromCameraShake(TSubclassOf<UCameraShakeBase>.op_Implicit(shakeClass), cameraName);
		}
		if (stopManually && val != null)
		{
			separateCameraModel.CameraShakeMap.Add(++separateCameraModel.CameraShakeInstanceId, val);
		}
		return separateCameraModel.CameraShakeInstanceId;
	}

	public void StopCameraShake(int cameraShakeInstanceId, bool playForceFeedback = false, string cameraName = "MainCamera")
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		CameraModelInstance separateCameraModel = CameraModel.Instance.GetSeparateCameraModel(cameraName);
		if (separateCameraModel != null && ((UnrealObject)Global.CharacterCameraManager).IsValid() && separateCameraModel.CameraShakeMap.ContainsKey(cameraShakeInstanceId) && separateCameraModel.CameraShakeMap.Remove(cameraShakeInstanceId, out UCameraShakeBase value) && ((UnrealObject)value).IsValid())
		{
			Global.CharacterCameraManager.StopCameraShake(value, true);
			if (playForceFeedback)
			{
				StopForceFeedbackFromCameraShake(TSubclassOf<UCameraShakeBase>.op_Implicit(((UnrealUObject)value).GetClass()), cameraName);
			}
		}
	}

	public void PlayForceFeedbackFromCameraShake(Nullable shakeClass = null, string cameraName = "MainCamera")
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsInGamepad() && shakeClass.HasValue && shakeClass.GetValueOrDefault().IsChildOf(BP_CameraShakeAndForceFeedback_C.StaticClass()))
		{
			UKuroForceFeedbackEffect forceFeedbackEffect = (UKuroStaticLibrary.GetDefaultObject(TSubclassOf<UCameraShakeBase>.op_Implicit(shakeClass.Value)) as BP_CameraShakeAndForceFeedback_C).ForceFeedbackEffect;
			if (forceFeedbackEffect != null && Global.CharacterController != null)
			{
				GamepadController.Instance.PlayKuroForceFeedback(forceFeedbackEffect, null, bLooping: false, bIgnoreTimeDilation: false, bPlayWhilePaused: false, "CameraController");
			}
		}
	}

	public void StopForceFeedbackFromCameraShake(Nullable shakeClass = null, string cameraName = "MainCamera")
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsInGamepad() && shakeClass.HasValue && shakeClass.GetValueOrDefault().IsChildOf(BP_CameraShakeAndForceFeedback_C.StaticClass()))
		{
			UKuroForceFeedbackEffect forceFeedbackEffect = (UKuroStaticLibrary.GetDefaultObject(TSubclassOf<UCameraShakeBase>.op_Implicit(shakeClass.Value)) as BP_CameraShakeAndForceFeedback_C).ForceFeedbackEffect;
			if (forceFeedbackEffect != null && Global.CharacterController != null)
			{
				GamepadController.StopKuroForceFeedback(forceFeedbackEffect, FNameUtil.NONE);
			}
		}
	}

	public void LoadCharacterCameraConfig(UDataTable? dataTable)
	{
		CameraModel.Instance.ModelIterator((CameraModelInstance cameraModelInstance) =>
		{
			cameraModelInstance.FightCamera.LogicComponent.CameraConfigController.LoadCharacterConfig(dataTable);
		});
	}

	public void UnloadCharacterCameraConfig(UDataTable? dataTable, string cameraName = "MainCamera")
	{
		CameraModel.Instance.ModelIterator((CameraModelInstance cameraModelInstance) =>
		{
			cameraModelInstance.FightCamera.LogicComponent.CameraConfigController.UnloadCharacterConfig(dataTable);
		});
	}

	public bool ReturnLockOnCameraMode(float blendTime = 0f, EViewTargetBlendFunction blendFunction = (EViewTargetBlendFunction)0, float blendExp = 0f, Action? callback = null, string cameraName = "MainCamera")
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("blendTime", blendTime);
		buffer[1] = ("blendFunction", blendFunction);
		buffer[2] = ("blendExp", blendExp);
		buffer[3] = ("cameraName", cameraName);
		instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraMode]ReturnLockOnCameraMode", (ReadOnlySpan<(string, object)>)buffer);
		if (CameraModeMutex)
		{
			return PushPendingCameraModeRequest(isEnter: true, ECustomCameraMode.LockOn, blendTime, blendFunction, blendExp, callback, bMustCallback: true, cameraName, null);
		}
		CameraModeMutex = true;
		bool result;
		try
		{
			result = ReturnLockOnCameraModeInternal(blendTime, blendFunction, blendExp, callback, cameraName);
		}
		finally
		{
			CameraModeMutex = false;
		}
		DrainPendingCameraModeRequests();
		return result;
	}

	public bool ReturnLockOnCameraModeInternal(float blendTime = 0f, EViewTargetBlendFunction blendFunction = (EViewTargetBlendFunction)0, float blendExp = 0f, Action? callback = null, string cameraName = "MainCamera")
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		CameraModelInstance separateCameraModel = CameraModel.Instance.GetSeparateCameraModel(cameraName);
		if (separateCameraModel == null)
		{
			return false;
		}
		if (separateCameraModel.CameraMode == ECustomCameraMode.LockOn)
		{
			return false;
		}
		ECustomCameraMode? eCustomCameraMode;
		for (eCustomCameraMode = separateCameraModel.CameraMode; eCustomCameraMode != ECustomCameraMode.LockOn; eCustomCameraMode = separateCameraModel.GetNextMode())
		{
			if (eCustomCameraMode.HasValue)
			{
				separateCameraModel.DisableMode(eCustomCameraMode.Value);
			}
		}
		return SwitchCameraMode(eCustomCameraMode.Value, blendTime, blendFunction, blendExp, callback, cameraName);
	}

	public bool IsSequenceCameraInCinematic(string cameraName = "MainCamera")
	{
		CameraModelInstance? separateCameraModel = CameraModel.Instance.GetSeparateCameraModel(cameraName);
		object obj;
		if (separateCameraModel == null)
		{
			obj = null;
		}
		else
		{
			SequenceCamera? sequenceCamera = separateCameraModel.SequenceCamera;
			obj = ((sequenceCamera != null) ? ((Entity)sequenceCamera).GetComponent<SequenceCameraPlayerComponent>() : null);
		}
		SequenceCameraPlayerComponent sequenceCameraPlayerComponent = (SequenceCameraPlayerComponent)obj;
		if (sequenceCameraPlayerComponent == null || !((EntityComponent)sequenceCameraPlayerComponent).Valid)
		{
			return false;
		}
		return sequenceCameraPlayerComponent.GetIsInCinematic();
	}

	private void UpdateCameraLayout(float deltaTime)
	{
		if (!CameraModel.Instance.HasSeparateCamera())
		{
			SeparateCameraLayout? separateCameraLayout = CameraModel.Instance.MainModel.SeparateCameraLayout;
			if (separateCameraLayout == null || separateCameraLayout.CurrentBlendState != ESeparateBlendState.Blend)
			{
				return;
			}
		}
		CameraModel.Instance.ModelIterator((CameraModelInstance cameraModelInstance) =>
		{
			cameraModelInstance.UpdateCameraLayout(deltaTime);
		});
	}

	private void UpdateCameraTransform()
	{
		CameraModel.Instance.ModelIterator((CameraModelInstance cameraModelInstance) =>
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			AActor? currentCameraActor = cameraModelInstance.CurrentCameraActor;
			if (currentCameraActor != null && ((UnrealObject)currentCameraActor).IsValid())
			{
				Vector cameraLocation = cameraModelInstance.CameraLocation;
				FVectorDouble val = cameraModelInstance.CurrentCameraActor.D_K2_GetActorLocation();
				cameraLocation.FromUeVector(ref val);
				Rotator cameraRotator = cameraModelInstance.CameraRotator;
				FRotator val2 = cameraModelInstance.CurrentCameraActor.K2_GetActorRotation();
				cameraRotator.DeepCopy(ref val2);
				cameraModelInstance.CameraTransform = cameraModelInstance.CurrentCameraActor.D_GetTransform();
			}
		});
	}

	public void UpdateCameraDitherRadius()
	{
		CameraModel.Instance.ModelIterator((CameraModelInstance cameraModelInstance) =>
		{
			cameraModelInstance.UpdateCameraDitherRadius();
		});
	}

	public bool IsSettlementCamera(string cameraName = "MainCamera")
	{
		CameraModelInstance separateCameraModel = CameraModel.Instance.GetSeparateCameraModel(cameraName);
		if (separateCameraModel?.FightCamera?.LogicComponent?.SettlementCamera == null)
		{
			return false;
		}
		return separateCameraModel.FightCamera.LogicComponent.SettlementCamera.IsPlayingSettlementCamera();
	}

	public void StopAllCameraShakes()
	{
		Global.CharacterCameraManager.StopAllCameraShakes(true);
	}

	public void SetHideHeadEnable(bool enable, EHideHeadEnum firstPersonType, string cameraName = "MainCamera")
	{
		CameraModel.Instance.GetSeparateCameraModel(cameraName)?.SetHideHeadEnabled(enable, firstPersonType);
	}

	private void ConstrainAspectRatio(bool bConstrainAspectRatio, string cameraName = "MainCamera")
	{
		CameraModelInstance separateCameraModel = CameraModel.Instance.GetSeparateCameraModel(cameraName);
		if (separateCameraModel == null)
		{
			return;
		}
		ACameraActor val = separateCameraModel.FightCamera?.LogicComponent?.CameraActor;
		if (val != null && ((UnrealObject)val).IsValid() && Global.CharacterController != null && val.CameraComponent.bConstrainAspectRatio != bConstrainAspectRatio)
		{
			int num = 0;
			int num2 = 0;
			((APlayerController)Global.CharacterController).GetViewportSize(ref num, ref num2);
			float num3 = num;
			float num4 = num2;
			if (!((double)(num3 / num4) >= 1.76))
			{
				val.CameraComponent.bConstrainAspectRatio = bConstrainAspectRatio;
			}
		}
	}

	public FViewTargetTransitionParams GetDefaultViewTargetTransitionParams()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		ViewTargetTransitionParams.BlendTime = 0f;
		ViewTargetTransitionParams.BlendFunction = TEnumAsByte<EViewTargetBlendFunction>.op_Implicit((EViewTargetBlendFunction)0);
		ViewTargetTransitionParams.BlendExp = 0f;
		ViewTargetTransitionParams.bLockOutgoing = false;
		ViewTargetTransitionParams.bKuroEnableBlend = false;
		ViewTargetTransitionParams.BlendCurve = null;
		return ViewTargetTransitionParams;
	}

	public void RestoreSeparateCamera(string reason)
	{
		Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[分屏相机]RestoreSeparateCamera", new ReadOnlySpan<(string, object)>(("reason", (object)reason)));
		InitSeparateCamera("MainCamera", Vector2D.Create(0.0, 0.0), Vector2D.Create(1.0, 1.0), enableScissorOffset: false, enableLog: true);
		CameraModel.Instance.ModelIterator((CameraModelInstance cameraModelInstance) =>
		{
			CameraModel.Instance.DestroySeparateCameraModel(cameraModelInstance.CameraName);
		});
		RestoreFrameGenCvars();
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		if (oldEntity != null && oldEntity.Valid)
		{
			BaseTagComponent component = ((Entity)oldEntity.Entity).GetComponent<BaseTagComponent>();
			if (component != null && ((EntityComponent)component).Valid)
			{
				component.RemoveTagAddOrRemoveListener(ConstrainAspectRatioGameplayTag, OnConstrainAspectRatioGameplayTagChanged);
			}
		}
		if (newEntity.Valid)
		{
			BaseTagComponent component2 = ((Entity)newEntity.Entity).GetComponent<BaseTagComponent>();
			if (component2 != null && ((EntityComponent)component2).Valid)
			{
				component2.AddTagAddOrRemoveListener(ConstrainAspectRatioGameplayTag, OnConstrainAspectRatioGameplayTagChanged);
				ConstrainAspectRatio(component2.HasTag(ConstrainAspectRatioGameplayTag));
			}
		}
	}

	private void OnConstrainAspectRatioGameplayTagChanged(int gameplayTagId, bool tagExist)
	{
		ConstrainAspectRatio(tagExist);
	}

	private void BeforeLoadMap()
	{
		APlayerCameraManager? playerCameraManager = GetPlayerCameraManager();
		ACameraActor val = ((playerCameraManager != null) ? playerCameraManager.AnimCameraActor : null);
		if (val != null && ((UnrealObject)val).IsValid())
		{
			SeamlessTravelModel.Instance.AddSeamlessTravelActor((AActor?)(object)val);
		}
		RestoreSeparateCamera("BeforeLoadMap");
	}

	private void AfterLoadMap()
	{
		APlayerCameraManager? playerCameraManager = GetPlayerCameraManager();
		ACameraActor val = ((playerCameraManager != null) ? playerCameraManager.AnimCameraActor : null);
		if (val != null && ((UnrealObject)val).IsValid())
		{
			SeamlessTravelModel.Instance.RemoveSeamlessTravelActor((AActor)(object)val);
		}
		RestoreSeparateCamera("AfterLoadMap");
	}

	protected override bool OnLeaveLevel()
	{
		RestoreSeparateCamera("OnLeaveLevel");
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.BeforeLoadMap, (Action)BeforeLoadMap);
		EventSystem.Instance.Remove(EEventName.AfterLoadMap, (Action)AfterLoadMap);
		return ((ControllerBase)this).OnClear();
	}

	public bool CreateSequenceSeparateCamera(FName cameraNameValue, FName sequenceCameraTag, FKuroSeparateCameraData layout, bool enableSequencePlayerLogic)
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		string text = ((object)cameraNameValue/*cast due to constrained. prefix*/).ToString();
		string text2 = ((object)sequenceCameraTag/*cast due to constrained. prefix*/).ToString();
		if (!IsValidSequenceSeparateCameraName(text))
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)104, "[LevelSequence分屏]CameraName 非法", new ReadOnlySpan<(string, object)>(("cameraName", (object)text)));
			return false;
		}
		if (!IsValidSequenceCameraTag(text2))
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)104, "[LevelSequence分屏]SequenceCameraTag 非法", new ReadOnlySpan<(string, object)>(("sequenceCameraTag", (object)text2)));
			return false;
		}
		if (CameraModel.Instance == null)
		{
			return false;
		}
		SequenceCamera sequenceCamera = Instance.MainModel.SequenceCamera;
		ALevelSequenceActor val = sequenceCamera?.GetLevelSequenceActor();
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return false;
		}
		if (sequenceCamera.HasSeparateCameraTagBinding(sequenceCameraTag))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("cameraName", text);
			buffer[1] = ("sequenceCameraTag", text2);
			instance.Error((ELogModule)28, (ELogAuthor)104, "[LevelSequence分屏]SequenceCameraTag 已被其他副屏占用", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (Instance.GetSeparateCameraModel(text) != null)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)104, "[LevelSequence分屏]CameraName 已存在，拒绝接管", new ReadOnlySpan<(string, object)>(("cameraName", (object)text)));
			return false;
		}
		CameraModelInstance cameraModelInstance = Instance.InitSeparateCamera(text, Vector2D.Create(), Vector2D.Create());
		if (cameraModelInstance == null)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)104, "[LevelSequence分屏]初始化副屏相机失败", new ReadOnlySpan<(string, object)>(("cameraName", (object)text)));
			return false;
		}
		BP_CineCamera_C bP_CineCamera_C = ConfigureSeparateSequenceCameraComponents(cameraModelInstance, text, enableSequencePlayerLogic);
		if (bP_CineCamera_C == null)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)104, "[LevelSequence分屏]配置SequenceCamera组件失败", new ReadOnlySpan<(string, object)>(("cameraName", (object)text)));
			return RollbackSequenceSeparateCameraCreation(text);
		}
		if (!EnterSeparateSequenceCameraMode(cameraModelInstance, text, bP_CineCamera_C))
		{
			return RollbackSequenceSeparateCameraCreation(text);
		}
		if (!BindSequenceCamera(val, text, sequenceCameraTag, bP_CineCamera_C))
		{
			return RollbackSequenceSeparateCameraCreation(text);
		}
		sequenceCamera.RegisterSeparateCameraBinding(text, sequenceCameraTag, bP_CineCamera_C, cameraModelInstance);
		ApplySequenceCameraLayout(text, layout);
		return true;
	}

	public void UpdateSequenceSeparateCamera(FName cameraNameValue, FKuroSeparateCameraData layout)
	{
		if (CameraModel.Instance != null)
		{
			string cameraName = ((object)cameraNameValue/*cast due to constrained. prefix*/).ToString();
			ApplySequenceCameraLayout(cameraName, layout);
		}
	}

	public void DestroySequenceSeparateCamera(FName cameraNameValue)
	{
		string cameraName = ((object)cameraNameValue/*cast due to constrained. prefix*/).ToString();
		if (IsValidSequenceSeparateCameraName(cameraName) && CameraModel.Instance != null && Instance.GetSeparateCameraModel(cameraName) != null)
		{
			Instance.MainModel.SequenceCamera?.RemoveSeparateCameraBinding(cameraName);
			Instance.DestroySeparateCameraModelImmediately(cameraName);
		}
	}

	public void UpdateSequenceMainCamera(FKuroSeparateCameraData layout)
	{
		if (layout.bEnabled && CameraModel.Instance != null)
		{
			ApplySequenceCameraLayout("MainCamera", layout);
			Instance.MainModel.SequenceCamera?.MarkMainCameraLayoutOverridden();
		}
	}

	public void ResetSequenceMainCamera()
	{
		if (CameraModel.Instance != null)
		{
			Instance.MainModel.ResetMainCameraLayout();
			Instance.MainModel.SequenceCamera?.ClearMainCameraLayoutOverride();
		}
	}

	private BP_CineCamera_C? ConfigureSeparateSequenceCameraComponents(CameraModelInstance cameraModel, string cameraName, bool enableSequencePlayerLogic)
	{
		SequenceCamera? sequenceCamera = cameraModel.SequenceCamera;
		BP_CineCamera_C bP_CineCamera_C = sequenceCamera?.DisplayComponent?.CineCamera;
		SequenceCameraPlayerComponent sequenceCameraPlayerComponent = sequenceCamera?.PlayerComponent;
		bool flag = bP_CineCamera_C != null && ((UnrealObject)bP_CineCamera_C).IsValid();
		bool flag2 = sequenceCameraPlayerComponent != null && ((EntityComponent)sequenceCameraPlayerComponent).Valid;
		if (bP_CineCamera_C == null || sequenceCameraPlayerComponent == null || !flag || !flag2)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("cameraName", cameraName);
			buffer[1] = ("isCineCameraValid", flag);
			buffer[2] = ("isPlayerComponentValid", flag2);
			instance.Error((ELogModule)28, (ELogAuthor)104, "[LevelSequence分屏]创建后Sequence相机组件无效，回滚分屏相机", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		sequenceCameraPlayerComponent.SetSeparateSequencePlayerLogicEnabled(enableSequencePlayerLogic);
		return bP_CineCamera_C;
	}

	private bool EnterSeparateSequenceCameraMode(CameraModelInstance cameraModel, string cameraName, BP_CineCamera_C cineCamera)
	{
		Instance.EnterCameraMode(ECustomCameraMode.Sequence, 0f, (EViewTargetBlendFunction)0, 0f, () =>
		{
		}, bMustCallback: false, cameraName);
		if (cameraModel.CameraMode != ECustomCameraMode.Sequence || (object)cameraModel.CurrentCameraActor != cineCamera)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("cameraName", cameraName);
			buffer[1] = ("cameraMode", cameraModel.CameraMode);
			buffer[2] = ("isExpectedViewTarget", (object)cameraModel.CurrentCameraActor == cineCamera);
			instance.Error((ELogModule)28, (ELogAuthor)104, "[LevelSequence分屏]切换SequenceMode失败，回滚分屏相机", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return true;
	}

	private bool BindSequenceCamera(ALevelSequenceActor levelSequenceActor, string cameraName, FName sequenceCameraTag, BP_CineCamera_C cineCamera)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		TArray<AActor> val = new TArray<AActor>();
		val.Empty(true);
		val.Add((AActor)(object)cineCamera);
		levelSequenceActor.SetBindingByTag(sequenceCameraTag, ref val, false, true);
		TArray<UObject> bindingByTag = levelSequenceActor.GetBindingByTag(sequenceCameraTag, true);
		int num = bindingByTag.Num();
		if (num != 1 || (object)bindingByTag.Get(0) != cineCamera)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("cameraName", cameraName);
			buffer[1] = ("sequenceCameraTag", ((object)sequenceCameraTag/*cast due to constrained. prefix*/).ToString());
			buffer[2] = ("bindingCount", num);
			instance.Error((ELogModule)28, (ELogAuthor)104, "[LevelSequence分屏]绑定结果与目标CineCamera不一致，回滚分屏相机", (ReadOnlySpan<(string, object)>)buffer);
			levelSequenceActor.RemoveBindingByTag(sequenceCameraTag, (AActor)(object)cineCamera, true);
			return false;
		}
		return true;
	}

	private bool IsValidSequenceSeparateCameraName(string cameraName)
	{
		if (cameraName.Length > 0 && cameraName != "None")
		{
			return cameraName != "MainCamera";
		}
		return false;
	}

	private bool IsValidSequenceCameraTag(string sequenceCameraTag)
	{
		if (sequenceCameraTag.Length > 0)
		{
			return sequenceCameraTag != "None";
		}
		return false;
	}

	private bool RollbackSequenceSeparateCameraCreation(string cameraName)
	{
		Instance.DestroySeparateCameraModelImmediately(cameraName);
		return false;
	}

	private void ApplySequenceCameraLayout(string cameraName, FKuroSeparateCameraData layout)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Instance.GetSeparateCameraModel(cameraName)?.SetViewInfo(Vector2D.Create((double)layout.Location.X, (double)layout.Location.Y), Vector2D.Create((double)layout.Size.X, (double)layout.Size.Y), layout.bEnableScissorOffset);
	}

	public bool BeginEditorPreview(string ownerId)
	{
		if (string.IsNullOrEmpty(ownerId) || CameraModel.Instance == null || HasRuntimeLevelSequenceActor())
		{
			return false;
		}
		if (!string.IsNullOrEmpty(ActiveEditorPreviewOwner) && ActiveEditorPreviewOwner != ownerId)
		{
			if (!RejectedEditorPreviewOwners.Contains(ownerId))
			{
				RejectedEditorPreviewOwners.Add(ownerId);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("activeOwner", ActiveEditorPreviewOwner);
				buffer[1] = ("rejectedOwner", ownerId);
				instance.Warn((ELogModule)28, (ELogAuthor)104, "[LevelSequence分屏预览]已有其他Sequencer占用预览", (ReadOnlySpan<(string, object)>)buffer);
			}
			return false;
		}
		ActivateEditorPreviewOwner(ownerId);
		return true;
	}

	public ACameraActor? PrepareEditorPreviewMainCamera(string ownerId, FKuroSeparateCameraData layout)
	{
		if (!BeginEditorPreview(ownerId))
		{
			return null;
		}
		CameraModelInstance cameraModelInstance = Instance.GetSeparateCameraModel("__EditorPreviewMainCamera");
		EditorPreviewCameraOwnerships.TryGetValue("__EditorPreviewMainCamera", out EditorPreviewCameraOwnership value);
		if (cameraModelInstance != null && (value?.OwnerId != ownerId || value.CameraModel != cameraModelInstance))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ownerId", ownerId);
			buffer[1] = ("currentOwner", value?.OwnerId ?? "RuntimeOrUnknown");
			instance.Error((ELogModule)28, (ELogAuthor)104, "[LevelSequence分屏预览]预览主屏已被其他流程占用", (ReadOnlySpan<(string, object)>)buffer);
			return FailEditorPreviewMainCameraPreparation("预览主屏被其他流程占用");
		}
		if (cameraModelInstance == null)
		{
			cameraModelInstance = Instance.InitSeparateCamera("__EditorPreviewMainCamera", Vector2D.Create(), Vector2D.Create());
			if (cameraModelInstance == null)
			{
				return FailEditorPreviewMainCameraPreparation("创建预览主屏失败");
			}
			EditorPreviewCameraOwnerships["__EditorPreviewMainCamera"] = new EditorPreviewCameraOwnership(ownerId, cameraModelInstance);
		}
		BP_CineCamera_C bP_CineCamera_C = ConfigureEditorPreviewSequenceCameraComponents(cameraModelInstance, "__EditorPreviewMainCamera", enableSequencePlayerLogic: false);
		if (bP_CineCamera_C == null || !EnterEditorPreviewSequenceCameraMode(cameraModelInstance, "__EditorPreviewMainCamera", bP_CineCamera_C))
		{
			return FailEditorPreviewMainCameraPreparation("配置预览主屏失败");
		}
		if (layout.bEnabled)
		{
			ApplyEditorPreviewLayout("__EditorPreviewMainCamera", layout);
		}
		else
		{
			ResetCameraLayout("__EditorPreviewMainCamera");
		}
		if (!HideRealMainCameraLayout())
		{
			return FailEditorPreviewMainCameraPreparation("隐藏真实主屏失败");
		}
		IsEditorPreviewMainCameraActive = true;
		return (ACameraActor?)(object)bP_CineCamera_C;
	}

	public ACameraActor? PrepareEditorPreviewSeparateCamera(string ownerId, FName cameraNameValue, FKuroSeparateCameraData layout)
	{
		string text = ((object)cameraNameValue/*cast due to constrained. prefix*/).ToString();
		if (!IsValidEditorPreviewSeparateCameraName(text) || !layout.bEnabled)
		{
			return null;
		}
		bool shouldRollbackActivePreview = ActiveEditorPreviewOwner != ownerId;
		if (!BeginEditorPreview(ownerId))
		{
			return null;
		}
		CameraModelInstance cameraModelInstance = Instance.GetSeparateCameraModel(text);
		EditorPreviewCameraOwnerships.TryGetValue(text, out EditorPreviewCameraOwnership value);
		if (cameraModelInstance != null && (value?.OwnerId != ownerId || value.CameraModel != cameraModelInstance))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("ownerId", ownerId);
			buffer[1] = ("cameraName", text);
			buffer[2] = ("currentOwner", value?.OwnerId ?? "RuntimeOrUnknown");
			instance.Error((ELogModule)28, (ELogAuthor)104, "[LevelSequence分屏预览]副屏已被其他流程占用", (ReadOnlySpan<(string, object)>)buffer);
			return FailEditorPreviewSeparateCameraPreparation(ownerId, text, "副屏已被其他流程占用", shouldRollbackActivePreview);
		}
		if (cameraModelInstance == null)
		{
			cameraModelInstance = Instance.InitSeparateCamera(text, Vector2D.Create(), Vector2D.Create());
			if (cameraModelInstance == null)
			{
				return FailEditorPreviewSeparateCameraPreparation(ownerId, text, "创建预览副屏失败", shouldRollbackActivePreview);
			}
			EditorPreviewCameraOwnerships[text] = new EditorPreviewCameraOwnership(ownerId, cameraModelInstance);
		}
		BP_CineCamera_C bP_CineCamera_C = ConfigureEditorPreviewSequenceCameraComponents(cameraModelInstance, text, enableSequencePlayerLogic: false);
		if (bP_CineCamera_C == null || !EnterEditorPreviewSequenceCameraMode(cameraModelInstance, text, bP_CineCamera_C))
		{
			return FailEditorPreviewSeparateCameraPreparation(ownerId, text, "配置预览副屏失败", shouldRollbackActivePreview);
		}
		ApplyEditorPreviewLayout(text, layout);
		return (ACameraActor?)(object)bP_CineCamera_C;
	}

	public void EndEditorPreview(string ownerId, bool deferCameraModelDestruction = false)
	{
		if (!string.IsNullOrEmpty(ownerId) && !(ActiveEditorPreviewOwner != ownerId))
		{
			ReleaseActiveEditorPreview("Sequencer预览结束", deferCameraModelDestruction);
		}
	}

	public void RequestRuntimeTakeover(string reason)
	{
		AKuroSplitScreenPreviewController.RequestRuntimeTakeover(reason);
		ReleaseActiveEditorPreview(reason);
	}

	private void ActivateEditorPreviewOwner(string ownerId)
	{
		if (!(ActiveEditorPreviewOwner == ownerId))
		{
			ReleaseActiveEditorPreview("新的Sequencer预览接管");
			ActiveEditorPreviewOwner = ownerId;
			Log.Instance.Info((ELogModule)28, (ELogAuthor)104, "[LevelSequence分屏预览]激活预览Owner", new ReadOnlySpan<(string, object)>(("ownerId", (object)ownerId)));
		}
	}

	private ACameraActor? FailEditorPreviewMainCameraPreparation(string reason)
	{
		ReleaseActiveEditorPreview(reason);
		return null;
	}

	private ACameraActor? FailEditorPreviewSeparateCameraPreparation(string ownerId, string cameraName, string reason, bool shouldRollbackActivePreview)
	{
		if (shouldRollbackActivePreview)
		{
			ReleaseActiveEditorPreview(reason);
		}
		else
		{
			ReleaseEditorPreviewCamera(ownerId, cameraName);
		}
		return null;
	}

	private void ReleaseActiveEditorPreview(string reason, bool deferCameraModelDestruction = false)
	{
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected Obj, but got Unknown
		string activeEditorPreviewOwner = ActiveEditorPreviewOwner;
		if (string.IsNullOrEmpty(activeEditorPreviewOwner))
		{
			return;
		}
		List<EditorPreviewOwnedCamera> list = new List<EditorPreviewOwnedCamera>();
		foreach (var (text2, editorPreviewCameraOwnership2) in new List<KeyValuePair<string, EditorPreviewCameraOwnership>>(EditorPreviewCameraOwnerships))
		{
			if (editorPreviewCameraOwnership2.OwnerId == activeEditorPreviewOwner)
			{
				list.Add(new EditorPreviewOwnedCamera(text2, editorPreviewCameraOwnership2.CameraModel));
				EditorPreviewCameraOwnerships.Remove(text2);
			}
		}
		bool isEditorPreviewMainCameraActive = IsEditorPreviewMainCameraActive;
		EditorPreviewMainCameraLayoutSnapshot mainCameraLayoutSnapshot = MainCameraLayoutSnapshot;
		IsEditorPreviewMainCameraActive = false;
		MainCameraLayoutSnapshot = null;
		RejectedEditorPreviewOwners.Clear();
		ActiveEditorPreviewOwner = null;
		if (CameraModel.Instance != null)
		{
			if (isEditorPreviewMainCameraActive)
			{
				RestoreRealMainCameraLayout(mainCameraLayoutSnapshot);
			}
			if (deferCameraModelDestruction)
			{
				List<CameraModelInstance> detachedCameraModels = new List<CameraModelInstance>();
				foreach (EditorPreviewOwnedCamera item in list)
				{
					CameraModelInstance cameraModelInstance = item.CameraModel;
					if (Instance.GetSeparateCameraModel(item.CameraName) == item.CameraModel)
					{
						cameraModelInstance = Instance.DetachSeparateCameraModel(item.CameraName) ?? item.CameraModel;
					}
					cameraModelInstance.SetViewInfo(Vector2D.Create(1.0, 0.0), Vector2D.Create(0.0, 1.0), enableScissorOffset: false);
					detachedCameraModels.Add(cameraModelInstance);
				}
				if (detachedCameraModels.Count > 0)
				{
					TimerSystem.Instance.Next((TTimerAction)((float _) =>
					{
						foreach (CameraModelInstance item2 in detachedCameraModels)
						{
							Instance.DestroyDetachedSeparateCameraModel(item2);
						}
					}), (Stat)null, (string)null);
				}
			}
			else
			{
				foreach (EditorPreviewOwnedCamera item3 in list)
				{
					if (Instance.GetSeparateCameraModel(item3.CameraName) == item3.CameraModel)
					{
						Instance.DestroySeparateCameraModelImmediately(item3.CameraName);
					}
					else
					{
						Instance.DestroyDetachedSeparateCameraModel(item3.CameraModel);
					}
				}
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("ownerId", activeEditorPreviewOwner);
		buffer[1] = ("reason", reason);
		instance.Info((ELogModule)28, (ELogAuthor)104, "[LevelSequence分屏预览]释放预览Owner", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void ReleaseEditorPreviewCamera(string ownerId, string cameraName)
	{
		EditorPreviewCameraOwnerships.TryGetValue(cameraName, out EditorPreviewCameraOwnership value);
		if (value?.OwnerId != ownerId)
		{
			return;
		}
		EditorPreviewCameraOwnerships.Remove(cameraName);
		if (CameraModel.Instance != null)
		{
			if (Instance.GetSeparateCameraModel(cameraName) == value.CameraModel)
			{
				Instance.DestroySeparateCameraModelImmediately(cameraName);
			}
			else
			{
				Instance.DestroyDetachedSeparateCameraModel(value.CameraModel);
			}
		}
	}

	private bool HasRuntimeLevelSequenceActor()
	{
		return Instance.MainModel.SequenceCamera?.GetLevelSequenceActor() != null;
	}

	private BP_CineCamera_C? ConfigureEditorPreviewSequenceCameraComponents(CameraModelInstance cameraModel, string cameraName, bool enableSequencePlayerLogic)
	{
		SequenceCamera? sequenceCamera = cameraModel.SequenceCamera;
		BP_CineCamera_C bP_CineCamera_C = sequenceCamera?.DisplayComponent?.CineCamera;
		SequenceCameraPlayerComponent sequenceCameraPlayerComponent = sequenceCamera?.PlayerComponent;
		bool flag = bP_CineCamera_C != null && ((UnrealObject)bP_CineCamera_C).IsValid();
		bool flag2 = sequenceCameraPlayerComponent != null && ((EntityComponent)sequenceCameraPlayerComponent).Valid;
		if (bP_CineCamera_C == null || sequenceCameraPlayerComponent == null || !flag || !flag2)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("cameraName", cameraName);
			buffer[1] = ("isCineCameraValid", flag);
			buffer[2] = ("isPlayerComponentValid", flag2);
			instance.Error((ELogModule)28, (ELogAuthor)104, "[LevelSequence分屏预览]创建后Sequence相机组件无效，回滚分屏相机", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		sequenceCameraPlayerComponent.SetSeparateSequencePlayerLogicEnabled(enableSequencePlayerLogic);
		return bP_CineCamera_C;
	}

	private bool EnterEditorPreviewSequenceCameraMode(CameraModelInstance cameraModel, string cameraName, BP_CineCamera_C cineCamera)
	{
		if (cameraModel.CameraMode == ECustomCameraMode.Sequence && (object)cameraModel.CurrentCameraActor == cineCamera)
		{
			return true;
		}
		Instance.EnterCameraMode(ECustomCameraMode.Sequence, 0f, (EViewTargetBlendFunction)0, 0f, () =>
		{
		}, bMustCallback: false, cameraName);
		if (cameraModel.CameraMode != ECustomCameraMode.Sequence || (object)cameraModel.CurrentCameraActor != cineCamera)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("cameraName", cameraName);
			buffer[1] = ("cameraMode", cameraModel.CameraMode);
			buffer[2] = ("isExpectedViewTarget", (object)cameraModel.CurrentCameraActor == cineCamera);
			instance.Error((ELogModule)28, (ELogAuthor)104, "[LevelSequence分屏预览]切换SequenceMode失败，回滚分屏相机", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return true;
	}

	private bool IsValidEditorPreviewSeparateCameraName(string cameraName)
	{
		if (cameraName.Length > 0 && cameraName != "None" && cameraName != "MainCamera")
		{
			return cameraName != "__EditorPreviewMainCamera";
		}
		return false;
	}

	private void ApplyEditorPreviewLayout(string cameraName, FKuroSeparateCameraData layout)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Instance.GetSeparateCameraModel(cameraName)?.SetViewInfo(Vector2D.Create((double)layout.Location.X, (double)layout.Location.Y), Vector2D.Create((double)layout.Size.X, (double)layout.Size.Y), layout.bEnableScissorOffset);
	}

	private void ResetCameraLayout(string cameraName)
	{
		if (CameraModel.Instance != null)
		{
			Instance.GetSeparateCameraModel(cameraName)?.SetViewInfo(Vector2D.Create(0.0, 0.0), Vector2D.Create(1.0, 1.0), enableScissorOffset: false);
		}
	}

	private bool HideRealMainCameraLayout()
	{
		CameraModelInstance separateCameraModel = Instance.GetSeparateCameraModel("MainCamera");
		SeparateCameraLayout separateCameraLayout = separateCameraModel?.SeparateCameraLayout;
		if (separateCameraModel == null || separateCameraLayout == null)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)104, "[LevelSequence分屏预览]隐藏真实主屏前无法读取布局", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (separateCameraLayout.CurrentBlendState != ESeparateBlendState.Stay)
		{
			Log.Instance.Warn((ELogModule)28, (ELogAuthor)104, "[LevelSequence分屏预览]真实主屏布局过渡期间拒绝启动预览", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (!IsEditorPreviewMainCameraActive)
		{
			MainCameraLayoutSnapshot = new EditorPreviewMainCameraLayoutSnapshot(Vector2D.Create(separateCameraLayout.CurrentViewLocation.X, separateCameraLayout.CurrentViewLocation.Y), Vector2D.Create(separateCameraLayout.CurrentViewSize.X, separateCameraLayout.CurrentViewSize.Y), separateCameraLayout.EnableScissorOffset);
		}
		separateCameraModel.SetViewInfo(Vector2D.Create(1.0, 0.0), Vector2D.Create(0.0, 1.0), enableScissorOffset: false);
		return true;
	}

	private void RestoreRealMainCameraLayout(EditorPreviewMainCameraLayoutSnapshot? layoutSnapshot)
	{
		if (layoutSnapshot == null)
		{
			ResetCameraLayout("MainCamera");
		}
		else
		{
			Instance.GetSeparateCameraModel("MainCamera")?.SetViewInfo(layoutSnapshot.ViewLocation, layoutSnapshot.ViewSize, layoutSnapshot.EnableScissorOffset);
		}
	}

	public static CameraController GetOrCreateInstance()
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
		_Instance = new CameraController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
		OnCreateStaticDefaultValue();
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
		OnResetStaticDefaultValue();
	}

	private static void OnCreateStaticDefaultValue()
	{
		ActiveEditorPreviewOwner = null;
		_editorPreviewCameraOwnerships = new Dictionary<string, EditorPreviewCameraOwnership>();
		_rejectedEditorPreviewOwners = new HashSet<string>();
		IsEditorPreviewMainCameraActive = false;
		MainCameraLayoutSnapshot = null;
	}

	private static void OnResetStaticDefaultValue()
	{
		ActiveEditorPreviewOwner = null;
		_editorPreviewCameraOwnerships = null;
		_rejectedEditorPreviewOwners = null;
		IsEditorPreviewMainCameraActive = false;
		MainCameraLayoutSnapshot = null;
	}

	static CameraController()
	{
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Expected Obj, but got Unknown
		ConstrainAspectRatioGameplayTag = GameplayTagDefine.EGameplayTagId["关卡.副本.跑酷副本.调节长宽比专用"];
		SeparateCameraDisabledCvars = new (string, string)[8]
		{
			("r.Streamline.DLSSG.Enable", "0"),
			("r.FidelityFX.FSR.PrimaryUpscale", "0"),
			("r.FidelityFX.FSR3.Enabled", "0"),
			("r.FidelityFX.FI.Enabled", "0"),
			("r.Xess.Enabled", "0"),
			("r.XeFG.Enabled", "0"),
			("r.VolumetricCloud.MinMaxDepth", "0"),
			("r.AmbientOcclusion.HalfRes", "0")
		};
		SeparateCameraDisabledCvarsMobileOnly = new (string, string)[1] { ("r.DefaultFeature.AntiAliasing", "0") };
		SeparateCameraAnimationCvars = new (string, string)[7]
		{
			("r.NGX.DLSS.Enable", "0"),
			("r.Kuro.Underwater.Enable", "0"),
			("r.ninjafluidsimC.enable", "0"),
			("r.MotionBlurQuality", "0"),
			("r.KuroBakedCloud.Enable", "0"),
			("r.Kuro.StamFluidGPU3D.Enable", "0"),
			("r.Bloom.CacheKernelResizeTolerance", "0.05")
		};
		ViewTargetTransitionParams = new FViewTargetTransitionParams();
		TmpVector2D1 = Vector2D.Create();
		TmpVector2D2 = Vector2D.Create();
		TmpVector2D3 = Vector2D.Create();
		TmpVector2D4 = Vector2D.Create();
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
