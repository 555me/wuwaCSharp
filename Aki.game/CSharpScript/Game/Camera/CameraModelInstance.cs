using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using CSharpScript.Game.Camera.CameraSubModeController;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class CameraModelInstance
{
	private enum ECameraHidePlayerMode
	{
		None,
		Instant,
		Dither
	}

	private const int CAMERA_TICK_PRIORITY = -100;

	private const int CAMERA_DEFAULT_SENSITIVITY = 50;

	private const int CAMERA_MAX_SENSITIVITY = 100;

	private const int CAMERA_MIN_SENSITIVITY = 0;

	private const int CAMERA_DEFAULT_SENSITIVITY_MODIFIER = 1;

	private const int CAMERA_MAX_SENSITIVITY_MODIFIER = 2;

	private const float CAMERA_MIN_SENSITIVITY_MODIFIER = 0.1f;

	private const int MOTION_BLUR_DEFAULT_VALUE = 50;

	private const int MOTION_BLUR_MAX_VALUE = 100;

	private const int MOTION_BLUR_MIN_VALUE = 0;

	private const float MOTION_BLUR_DEFAULT_MODIFIER = 0.25f;

	private const float MOTION_BLUR_MAX_MODIFIER = 0.4f;

	private const float MOTION_BLUR_MIN_MODIFIER = 0.1f;

	private const bool CAMERA_DEFAULT_REVERSE = false;

	private const int CAMERA_ADDITION_ARM_LENGTH_VALUE_MAX = 100;

	private const int CAMERA_ADDITION_ARM_LENGTH_VALUE_DEFAULT = 50;

	private const int CAMERA_ADDITION_ARM_LENGTH_VALUE_MIN = 0;

	private const int CAMERA_SHAKE_MODIFIER_MIN = 0;

	private const int CAMERA_SHAKE_MODIFIER_MAX = 2;

	private const float HIDE_PLAYER_DITHER_SPEED_RATE = 2f;

	public bool AimAssistDebugDraw;

	public bool CameraDebugToolEnabled;

	public bool CameraDebugToolDrawRotator;

	public bool CameraDebugToolDrawCameraCollision;

	public bool CameraDebugToolDrawSpringArm;

	public bool CameraDebugToolDrawFocusTargetLine;

	public bool CameraDebugToolDrawSpringArmEdgeRange;

	public bool CameraDebugToolDrawLockCameraMoveLine;

	public bool CameraDebugToolDrawSettlementCamera;

	public bool CameraDebugToolDrawCameraZone;

	public bool CameraDebugToolDrawCameraRotator;

	public bool UiCameraDebugToolEnabled;

	private APlayerCameraManager? PlayerCameraManagerInternal;

	public AActor? CurrentCameraActor;

	public UCameraComponent? CurrentCameraComponent;

	public Vector CameraLocation = Vector.Create();

	public Rotator CameraRotator = Rotator.Create();

	public Nullable CameraTransform;

	public float CameraDitherStartHideDistance;

	public float NextFindStartHideDistanceTime;

	private FightCamera? FightCameraInternal;

	private SequenceCamera? SequenceCameraInternal;

	private WidgetCamera? WidgetCameraInternal;

	private SceneCamera? SceneCameraInternal;

	private OrbitalCamera? OrbitalCameraInternal;

	private FreeCamera? FreeCameraInternal;

	private ECustomCameraMode? CameraModeInternal;

	private readonly List<bool> CameraModeEnabledArray = new List<bool>();

	private readonly List<int> CameraModeSequence = new List<int>();

	private readonly List<int> CameraModePriorityValues = new List<int>();

	public CameraMovieModeController? CameraMovieModeController;

	public bool IsInCameraModeBlending;

	private bool BlendingInternal;

	private TimerHandle? BlendTimerIdInternal;

	private float ShakeModifyInternal = 1f;

	private EAimAssistMode DefaultAimAssistModeInternal = EAimAssistMode.OpenOnStart;

	private readonly Dictionary<string, EAimAssistMode> AimAssistModeMap = new Dictionary<string, EAimAssistMode>();

	private EAimAssistMode CurrentAimAssistMode;

	public int CameraShakeInstanceId = -1;

	public readonly Dictionary<int, UCameraShakeBase> CameraShakeMap = new Dictionary<int, UCameraShakeBase>();

	public SeparateCameraLayout? SeparateCameraLayout;

	private readonly HashSet<int> BoundScreenEffectHandleIds = new HashSet<int>();

	private double CameraBaseYawSensitivityInternal = 50.0;

	private double CameraBasePitchSensitivityInternal = 50.0;

	private double CameraAimingYawSensitivityInternal = 50.0;

	private double CameraAimingPitchSensitivityInternal = 50.0;

	public bool IsEnableSpecificCameraSensitivity;

	public float SpecificCameraBaseYawSensitivity = 1f;

	public float SpecificCameraBasePitchSensitivity = 1f;

	public float SpecificCameraAimingYawSensitivity = 1f;

	public float SpecificCameraAimingPitchSensitivity = 1f;

	private bool CameraBaseYawReverseInternal;

	private bool CameraBasePitchReverseInternal;

	private bool CameraAimingYawReverseInternal;

	private bool CameraAimingPitchReverseInternal;

	private bool IsCameraResetPitchInternal = true;

	private float MotionBlurValueInternal = 50f;

	public bool IsEnableResetFocus = true;

	public bool IsEnableSidestepCamera = true;

	private bool IsEnableSoftLockCamera = true;

	public double CameraSettingFightAdditionArmLength = 50.0;

	public double CameraSettingNormalAdditionArmLength = 50.0;

	private SeqCameraThings? SavedSeqCameraThings;

	private bool IsAimAssistEnable = true;

	private readonly HashSet<int> SoftLockEnableHandleSet = new HashSet<int>();

	private int SoftLockEnableHandle;

	private int CameraLockId;

	private readonly Dictionary<int, CameraSpecificLockTarget> CameraSpecificLockTargetMap = new Dictionary<int, CameraSpecificLockTarget>();

	private readonly PriorityQueue<CameraSpecificLockTarget> CameraSpecificLockTargetList = new PriorityQueue<CameraSpecificLockTarget>((Comparison<CameraSpecificLockTarget>)CompareCameraSpecificLockIdPriority);

	public readonly DisjointSet<long> DitherEntityGroups = new DisjointSet<long>();

	private readonly HashSet<EHideHeadEnum> HideHeadEnabledInternal = new HashSet<EHideHeadEnum>();

	private readonly HashSet<EHideHeadDisabledEnum> HideHeadDisabledInternal = new HashSet<EHideHeadDisabledEnum>();

	private int HidePlayerHandle = -1;

	private int HidePlayerEntityId;

	private ECameraHidePlayerMode HidePlayerMode;

	public int CurSeqCameraIndex;

	public bool HasAnimationCvarReservation;

	public string CameraName { get; }

	public APlayerCameraManager? PlayerCameraManager
	{
		get
		{
			if (CameraName == "MainCamera")
			{
				return Global.CharacterCameraManager;
			}
			return PlayerCameraManagerInternal;
		}
	}

	public double CameraBaseYawSensitivity => CameraBaseYawSensitivityInternal;

	public double CameraBasePitchSensitivity => CameraBasePitchSensitivityInternal;

	public double CameraAimingYawSensitivity => CameraAimingYawSensitivityInternal;

	public double CameraAimingPitchSensitivity => CameraAimingPitchSensitivityInternal;

	public bool IsEnableSoftLockCameraExternal => IsEnableSoftLockCamera;

	public float CameraBaseYawSensitivityInputModifier
	{
		get
		{
			if (IsEnableSpecificCameraSensitivity)
			{
				return SpecificCameraBaseYawSensitivity;
			}
			if ((FightCamera?.LogicComponent?.CameraInputController.SpecificCameraBaseYawSensitivity ?? (-1f)) > 0f)
			{
				return FightCamera.LogicComponent.CameraInputController.SpecificCameraBaseYawSensitivity;
			}
			double cameraBaseYawSensitivityInternal = CameraBaseYawSensitivityInternal;
			double num = ((cameraBaseYawSensitivityInternal < 50.0) ? MathUtils.Instance.RangeClamp(cameraBaseYawSensitivityInternal, 0.0, 50.0, 0.10000000149011612, 1.0) : MathUtils.Instance.RangeClamp(cameraBaseYawSensitivityInternal, 50.0, 100.0, 1.0, 2.0));
			return (float)(CameraBaseYawReverseInternal ? (0.0 - num) : num);
		}
	}

	public float CameraBasePitchSensitivityInputModifier
	{
		get
		{
			if (IsEnableSpecificCameraSensitivity)
			{
				return SpecificCameraBasePitchSensitivity;
			}
			if ((FightCamera?.LogicComponent?.CameraInputController.SpecificCameraBasePitchSensitivity ?? (-1f)) > 0f)
			{
				return FightCamera.LogicComponent.CameraInputController.SpecificCameraBasePitchSensitivity;
			}
			double cameraBasePitchSensitivityInternal = CameraBasePitchSensitivityInternal;
			double num = ((cameraBasePitchSensitivityInternal < 50.0) ? MathUtils.Instance.RangeClamp(cameraBasePitchSensitivityInternal, 0.0, 50.0, 0.10000000149011612, 1.0) : MathUtils.Instance.RangeClamp(cameraBasePitchSensitivityInternal, 50.0, 100.0, 1.0, 2.0));
			return (float)(CameraBasePitchReverseInternal ? (0.0 - num) : num);
		}
	}

	public float CameraAimingYawSensitivityInputModifier
	{
		get
		{
			if (IsEnableSpecificCameraSensitivity)
			{
				return SpecificCameraAimingYawSensitivity;
			}
			if ((FightCamera?.LogicComponent?.CameraInputController.SpecificCameraAimingYawSensitivity ?? (-1f)) > 0f)
			{
				return FightCamera.LogicComponent.CameraInputController.SpecificCameraAimingYawSensitivity;
			}
			double cameraAimingYawSensitivityInternal = CameraAimingYawSensitivityInternal;
			double num = ((cameraAimingYawSensitivityInternal < 50.0) ? MathUtils.Instance.RangeClamp(cameraAimingYawSensitivityInternal, 0.0, 50.0, 0.10000000149011612, 1.0) : MathUtils.Instance.RangeClamp(cameraAimingYawSensitivityInternal, 50.0, 100.0, 1.0, 2.0));
			return (float)(CameraAimingYawReverseInternal ? (0.0 - num) : num);
		}
	}

	public float CameraAimingPitchSensitivityInputModifier
	{
		get
		{
			if (IsEnableSpecificCameraSensitivity)
			{
				return SpecificCameraAimingPitchSensitivity;
			}
			if ((FightCamera?.LogicComponent?.CameraInputController.SpecificCameraAimingPitchSensitivity ?? (-1f)) > 0f)
			{
				return FightCamera.LogicComponent.CameraInputController.SpecificCameraAimingPitchSensitivity;
			}
			double cameraAimingPitchSensitivityInternal = CameraAimingPitchSensitivityInternal;
			double num = ((cameraAimingPitchSensitivityInternal < 50.0) ? MathUtils.Instance.RangeClamp(cameraAimingPitchSensitivityInternal, 0.0, 50.0, 0.10000000149011612, 1.0) : MathUtils.Instance.RangeClamp(cameraAimingPitchSensitivityInternal, 50.0, 100.0, 1.0, 2.0));
			return (float)(CameraAimingPitchReverseInternal ? (0.0 - num) : num);
		}
	}

	public bool IsCameraResetPitch => IsCameraResetPitchInternal;

	public double MotionBlurModifier => (MotionBlurValueInternal < 50f) ? MathUtils.Instance.RangeClamp(MotionBlurValueInternal, 0f, 50f, 0.1f, 0.25f) : MathUtils.Instance.RangeClamp(MotionBlurValueInternal, 50f, 100f, 0.25f, 0.4f);

	public double CameraSettingArmLengthPercentage
	{
		get
		{
			if (!FightCamera.LogicComponent.ContainsTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]))
			{
				return MathUtils.Instance.RangeClamp(CameraSettingNormalAdditionArmLength, 0.0, 100.0, 0.0, 1.0);
			}
			return MathUtils.Instance.RangeClamp(CameraSettingFightAdditionArmLength, 0.0, 100.0, 0.0, 1.0);
		}
	}

	public EAimAssistMode AimAssistMode => CurrentAimAssistMode;

	public FightCamera? FightCamera => FightCameraInternal;

	public SequenceCamera? SequenceCamera => SequenceCameraInternal;

	public WidgetCamera? WidgetCamera => WidgetCameraInternal;

	public SceneCamera? SceneCamera => SceneCameraInternal;

	public OrbitalCamera? OrbitalCamera => OrbitalCameraInternal;

	public FreeCamera? FreeCamera => FreeCameraInternal;

	public ECustomCameraMode? CameraMode => CameraModeInternal;

	public float ShakeModify => ShakeModifyInternal;

	public double FightCameraFinalDistance => (FightCamera?.LogicComponent?.FinalCameraDistance).GetValueOrDefault();

	public bool ViewHideHeadEnabled
	{
		get
		{
			if (HideHeadDisabledInternal.Count <= 0)
			{
				return HideHeadEnabledInternal.Count > 0;
			}
			return false;
		}
	}

	public bool LogicHideHeadEnabled => HideHeadEnabledInternal.Count > 0;

	public bool Blending => BlendingInternal;

	public TimerHandle? BlendTimerId => BlendTimerIdInternal;

	public Action? OnBlendStopped
	{
		get
		{
			return SeparateCameraLayout?.OnBlendStopped;
		}
		set
		{
			if (SeparateCameraLayout != null)
			{
				SeparateCameraLayout.OnBlendStopped = value;
			}
		}
	}

	public CameraModelInstance(string cameraName)
	{
		CameraName = cameraName;
		CurrentAimAssistMode = DefaultAimAssistModeInternal;
	}

	public void SetHideHeadEnabled(bool v, EHideHeadEnum firstPersonType)
	{
		bool flag = HideHeadEnabledInternal.Contains(firstPersonType);
		if ((v & flag) || (!v && !flag))
		{
			return;
		}
		if (v)
		{
			HideHeadEnabledInternal.Add(firstPersonType);
		}
		else
		{
			HideHeadEnabledInternal.Remove(firstPersonType);
			foreach (EHideHeadDisabledEnum value in Enum.GetValues(typeof(EHideHeadDisabledEnum)))
			{
				SetHideHeadDisabled(v: false, value);
			}
		}
		UpdateHeadState();
	}

	public void SetHideHeadDisabled(bool v, EHideHeadDisabledEnum firstPersonDisableType)
	{
		bool flag = HideHeadDisabledInternal.Contains(firstPersonDisableType);
		if (!(v & flag) && (v || flag))
		{
			if (v)
			{
				HideHeadDisabledInternal.Add(firstPersonDisableType);
			}
			else
			{
				HideHeadDisabledInternal.Remove(firstPersonDisableType);
			}
			UpdateHeadState();
		}
	}

	private void UpdateHeadState()
	{
		if (ViewHideHeadEnabled)
		{
			FightCamera? fightCamera = FightCamera;
			if (fightCamera == null || fightCamera.LogicComponent?.ContainsTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托骑乘状态"]) != true)
			{
				FightCamera? fightCamera2 = FightCamera;
				if (fightCamera2 == null || fightCamera2.LogicComponent?.ContainsTag(GameplayTagDefine.EGameplayTagId["功能.第一人称.隐藏头部配置.基于头骨"]) != true)
				{
					FightCamera?.LogicComponent?.Character?.CharRenderingComponent?.SetDitherApplyHeadsOnly();
					goto IL_0107;
				}
			}
			FightCamera?.LogicComponent?.Character?.CharRenderingComponent?.SetDitherUseHeadMaskHideEffect(enable: true);
			UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_Int("r.Shadow.EnableCSMStable", 0);
			goto IL_0107;
		}
		FightCamera? fightCamera3 = FightCamera;
		if (fightCamera3 == null || fightCamera3.LogicComponent?.ContainsTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托骑乘状态"]) != true)
		{
			FightCamera? fightCamera4 = FightCamera;
			if (fightCamera4 == null || fightCamera4.LogicComponent?.ContainsTag(GameplayTagDefine.EGameplayTagId["功能.第一人称.隐藏头部配置.基于头骨"]) != true)
			{
				FightCamera?.LogicComponent?.Character?.CharRenderingComponent?.SetDitherApplyAll();
				goto IL_0292;
			}
		}
		FightCamera?.LogicComponent?.Character?.CharRenderingComponent?.SetDitherUseHeadMaskHideEffect(enable: false);
		UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_Int("r.Shadow.EnableCSMStable", 1);
		goto IL_0292;
		IL_0107:
		FightCamera?.LogicComponent?.Character?.CharRenderingComponent?.SetDitherEffect(0f, ECharacterDitherType.Fight);
		FightCamera?.LogicComponent?.Character?.CharRenderingComponent?.UpdateMaterialEffectsOnly();
		FightCamera?.LogicComponent?.VehicleActorComponent?.EnterFirstPersonMode();
		return;
		IL_0292:
		FightCamera?.LogicComponent?.Character?.CharRenderingComponent?.SetDitherEffect(1f, ECharacterDitherType.Fight);
		FightCamera?.LogicComponent?.Character?.CharRenderingComponent?.UpdateMaterialEffectsOnly();
		FightCamera?.LogicComponent?.VehicleActorComponent?.ExitFirstPersonMode();
	}

	public void SetHidePlayer(bool v, bool useDither = false)
	{
		if (v)
		{
			if (HidePlayerEntityId != 0)
			{
				Log.Instance.Info((ELogModule)28, (ELogAuthor)27, "[CameraHidePlayer] 隐藏玩家失败，已经隐藏过一次", default(ReadOnlySpan<(string, object)>));
				return;
			}
			EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
			if (getCurrentEntity == null || !getCurrentEntity.Valid || getCurrentEntity.Entity == null)
			{
				Log.Instance.Info((ELogModule)28, (ELogAuthor)27, "[CameraHidePlayer] 显隐玩家失败，当前操控角色不存在", default(ReadOnlySpan<(string, object)>));
				return;
			}
			CharacterActorComponent component = ((Entity)getCurrentEntity.Entity).GetComponent<CharacterActorComponent>();
			if (component?.Actor == null)
			{
				Log.Instance.Info((ELogModule)28, (ELogAuthor)27, "[CameraHidePlayer] 显隐玩家失败，角色Actor不存在", default(ReadOnlySpan<(string, object)>));
				return;
			}
			HidePlayerEntityId = getCurrentEntity.Id;
			if (useDither)
			{
				CharacterDitherEffectController ditherEffectController = component.Actor.DitherEffectController;
				if (ditherEffectController == null)
				{
					Log.Instance.Info((ELogModule)28, (ELogAuthor)27, "[CameraHidePlayer] 渐隐玩家失败，Dither组件不存在", default(ReadOnlySpan<(string, object)>));
					HidePlayerEntityId = 0;
				}
				else
				{
					HidePlayerMode = ECameraHidePlayerMode.Dither;
					ditherEffectController.EnterDisappearEffect(2f);
					Log.Instance.Info((ELogModule)28, (ELogAuthor)27, "[CameraHidePlayer] 渐隐隐藏玩家", new ReadOnlySpan<(string, object)>(("Id", (object)HidePlayerEntityId)));
				}
			}
			else
			{
				HidePlayerMode = ECameraHidePlayerMode.Instant;
				HidePlayerHandle = component.DisableActor("LevelEventAdjustPlayerCamera.HidePlayer");
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Id", HidePlayerEntityId);
				buffer[1] = ("Handle", HidePlayerHandle);
				instance.Info((ELogModule)28, (ELogAuthor)27, "[CameraHidePlayer] 第一人称隐藏玩家", (ReadOnlySpan<(string, object)>)buffer);
			}
			return;
		}
		if (HidePlayerEntityId != 0)
		{
			EntityHandle? entityById = CreatureModel.Instance.GetEntityById(HidePlayerEntityId);
			object obj;
			if (entityById == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityById.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
			}
			CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
			if (characterActorComponent != null)
			{
				if (HidePlayerMode == ECameraHidePlayerMode.Dither)
				{
					characterActorComponent.Actor.DitherEffectController?.EnterAppearEffect(2f);
					Log.Instance.Info((ELogModule)28, (ELogAuthor)27, "[CameraHidePlayer] 渐显恢复玩家", new ReadOnlySpan<(string, object)>(("Id", (object)HidePlayerEntityId)));
				}
				else if (HidePlayerHandle != -1)
				{
					characterActorComponent.EnableActor(HidePlayerHandle);
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("Id", HidePlayerEntityId);
					buffer2[1] = ("Handle", HidePlayerHandle);
					instance2.Info((ELogModule)28, (ELogAuthor)27, "[CameraHidePlayer] 恢复第一人称隐藏玩家", (ReadOnlySpan<(string, object)>)buffer2);
				}
			}
			else if (HidePlayerMode == ECameraHidePlayerMode.Instant && HidePlayerHandle != -1)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("Id", HidePlayerEntityId);
				buffer3[1] = ("Handle", HidePlayerHandle);
				instance3.Info((ELogModule)28, (ELogAuthor)27, "[CameraHidePlayer] 恢复第一人称隐藏玩家失败，隐藏实体不存在", (ReadOnlySpan<(string, object)>)buffer3);
			}
		}
		HidePlayerHandle = -1;
		HidePlayerEntityId = 0;
		HidePlayerMode = ECameraHidePlayerMode.None;
	}

	public void SetCameraShakeModify(double modify)
	{
		ShakeModifyInternal = (float)MathUtils.Instance.Clamp(modify, 0.0, 2.0);
	}

	public void SetCameraMode(ECustomCameraMode mode)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Emit(EEventName.CameraModeChanged, mode, CameraModeInternal, CameraName);
		CameraModeInternal = mode;
		Global.PlayerController.ClientSetCameraMode(CameraUtility.GetCameraMode(mode));
	}

	private void RefreshAimAssetMode()
	{
		if (AimAssistModeMap.Count == 0)
		{
			CurrentAimAssistMode = DefaultAimAssistModeInternal;
			return;
		}
		CurrentAimAssistMode = EAimAssistMode.Closed;
		foreach (KeyValuePair<string, EAimAssistMode> item in AimAssistModeMap)
		{
			CurrentAimAssistMode = (EAimAssistMode)Math.Max((int)CurrentAimAssistMode, (int)item.Value);
		}
	}

	public void SetAimAssistMode(EAimAssistMode mode)
	{
		DefaultAimAssistModeInternal = mode;
		RefreshAimAssetMode();
	}

	public void SetAimAssistModeWithKey(string key, EAimAssistMode mode)
	{
		AimAssistModeMap[key] = mode;
		RefreshAimAssetMode();
	}

	public void ClearAimAssistModeWithKey(string key)
	{
		AimAssistModeMap.Remove(key);
		RefreshAimAssetMode();
	}

	public void SetIsCameraResetPitch(bool isReset)
	{
		IsCameraResetPitchInternal = isReset;
	}

	public void SetCameraBaseYawSensitivity(double sensitivity)
	{
		CameraBaseYawSensitivityInternal = MathUtils.Instance.Clamp(sensitivity, 0.0, 100.0);
	}

	public void SetCameraBasePitchSensitivity(double sensitivity)
	{
		CameraBasePitchSensitivityInternal = MathUtils.Instance.Clamp(sensitivity, 0.0, 100.0);
	}

	public void SetCameraAimingYawSensitivity(double sensitivity)
	{
		CameraAimingYawSensitivityInternal = MathUtils.Instance.Clamp(sensitivity, 0.0, 100.0);
	}

	public void SetCameraAimingPitchSensitivity(double sensitivity)
	{
		CameraAimingPitchSensitivityInternal = MathUtils.Instance.Clamp(sensitivity, 0.0, 100.0);
	}

	public void SetCameraBaseYawReverse(bool bIsReverse)
	{
		CameraBaseYawReverseInternal = bIsReverse;
	}

	public void SetCameraBasePitchReverse(bool bIsReverse)
	{
		CameraBasePitchReverseInternal = bIsReverse;
	}

	public void SetCameraAimingYawReverse(bool bIsReverse)
	{
		CameraAimingYawReverseInternal = bIsReverse;
	}

	public void SetCameraAimingPitchReverse(bool bIsReverse)
	{
		CameraAimingPitchReverseInternal = bIsReverse;
	}

	public void SetMotionBlurValue(double value)
	{
		MotionBlurValueInternal = (float)MathUtils.Instance.Clamp(value, 0.0, 100.0);
		GameSettingsManager.Instance.HandleValueChange(EFunction.MOTIONBLUR, (int)MotionBlurValueInternal, EGameSettingsApplyReason.AnyTime);
	}

	public void SetBlending(bool blending)
	{
		BlendingInternal = blending;
	}

	public void SetBlendTimerId(TimerHandle? timerId)
	{
		BlendTimerIdInternal = timerId;
	}

	public void EnableMode(ECustomCameraMode mode)
	{
		CameraModeEnabledArray[(int)mode] = true;
	}

	public void DisableMode(ECustomCameraMode mode)
	{
		CameraModeEnabledArray[(int)mode] = false;
	}

	public bool IsModeEnabled(ECustomCameraMode mode)
	{
		return CameraModeEnabledArray[(int)mode];
	}

	public ECustomCameraMode GetNextMode()
	{
		foreach (int item in CameraModeSequence)
		{
			if (CameraModeEnabledArray[item])
			{
				return (ECustomCameraMode)item;
			}
		}
		return ECustomCameraMode.LockOn;
	}

	public bool IsInHigherMode(ECustomCameraMode mode)
	{
		if (!CameraMode.HasValue)
		{
			return false;
		}
		return CameraModePriorityValues[(int)CameraMode.Value] > CameraModePriorityValues[(int)mode];
	}

	public void SetAimAssistEnable(bool isEnable)
	{
		IsAimAssistEnable = isEnable;
	}

	public bool GetAimAssistEnable()
	{
		return IsAimAssistEnable;
	}

	public int EnableSoftLock(string reason)
	{
		SoftLockEnableHandleSet.Add(++SoftLockEnableHandle);
		return SoftLockEnableHandle;
	}

	public void DisableSoftLock(int enableHandle, string reason)
	{
		if (SoftLockEnableHandleSet.Contains(enableHandle))
		{
			SoftLockEnableHandleSet.Remove(enableHandle);
		}
	}

	public void SetSettingSoftLockState(bool isEnable)
	{
		IsEnableSoftLockCamera = isEnable;
	}

	public bool IsSoftLockEnable()
	{
		if (!IsEnableSoftLockCamera)
		{
			return SoftLockEnableHandleSet.Count > 0;
		}
		return true;
	}

	public int EnableCameraSpecificLockEntity(int entityId, int priority, ECameraSpecificLockGroup group = ECameraSpecificLockGroup.Normal)
	{
		CameraSpecificLockEntity cameraSpecificLockEntity = new CameraSpecificLockEntity(entityId, priority, ++CameraLockId, group);
		CameraSpecificLockTargetList.Push((CameraSpecificLockTarget)cameraSpecificLockEntity);
		CameraSpecificLockTargetMap[cameraSpecificLockEntity.Id] = cameraSpecificLockEntity;
		return cameraSpecificLockEntity.Id;
	}

	public int EnableCameraSpecificLockLocation(Vector location, int priority, ECameraSpecificLockGroup group = ECameraSpecificLockGroup.Normal, bool IsEnableSoftLock = true)
	{
		CameraSpecificLocLocation cameraSpecificLocLocation = new CameraSpecificLocLocation(location, priority, ++CameraLockId, group, IsEnableSoftLock);
		CameraSpecificLockTargetList.Push((CameraSpecificLockTarget)cameraSpecificLocLocation);
		CameraSpecificLockTargetMap[cameraSpecificLocLocation.Id] = cameraSpecificLocLocation;
		return cameraSpecificLocLocation.Id;
	}

	public void DisableCameraSpecificLockTarget(int id)
	{
		if (CameraSpecificLockTargetMap.TryGetValue(id, out CameraSpecificLockTarget value))
		{
			value.MarkDelete = true;
		}
	}

	public CameraSpecificLockTarget? GetCameraSpecificLockTarget()
	{
		while (!CameraSpecificLockTargetList.Empty)
		{
			CameraSpecificLockTarget top = CameraSpecificLockTargetList.Top;
			if (top == null)
			{
				return null;
			}
			if (top.MarkDelete || !top.IsValid())
			{
				CameraSpecificLockTargetList.Pop();
				CameraSpecificLockTargetMap.Remove(top.Id);
				continue;
			}
			return top;
		}
		return null;
	}

	public void PlaySpecialMovieCamera(string movieCameraConfigRowName, Action<bool>? callback = null, EntityHandle? targetEntity = null)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (CameraMovieModeController != null)
		{
			UniTaskExtensions.Forget(CameraMovieModeController.PlaySpecialMovieCamera(movieCameraConfigRowName, callback, targetEntity));
		}
	}

	public bool IsPlayingSpecialMovieCamera(string specialMovieCameraConfigKey)
	{
		if (CameraMovieModeController == null)
		{
			return false;
		}
		return CameraMovieModeController.IsPlayingSpecialMovieCamera(specialMovieCameraConfigKey);
	}

	public void PlayMovieCamera(string movieCameraConfigRowName, int initialPlayCameraIndex = -1, Action<bool>? callback = null, EntityHandle? targetEntity = null)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (CameraMovieModeController != null)
		{
			UniTaskExtensions.Forget(CameraMovieModeController.PlayMovieCamera(movieCameraConfigRowName, initialPlayCameraIndex, callback, targetEntity));
		}
	}

	public void PauseMovieCamera()
	{
		if (CameraMovieModeController != null)
		{
			CameraMovieModeController.PauseMovieCamera();
		}
	}

	public void ResumeMovieCamera()
	{
		if (CameraMovieModeController != null)
		{
			CameraMovieModeController.ResumeMovieCamera();
		}
	}

	public void StopMovieCamera(Action<bool>? callback = null, string reason = "外部调用,停止播放")
	{
		if (CameraMovieModeController != null)
		{
			CameraMovieModeController.StopMovieCamera(callback, reason);
		}
	}

	public bool HasLockTarget()
	{
		if (FightCamera?.LogicComponent == null)
		{
			return false;
		}
		EntityHandle? targetEntity = FightCamera.LogicComponent.TargetEntity;
		if (targetEntity != null && targetEntity.Valid)
		{
			return FightCamera.LogicComponent.IsTargetLocationValid;
		}
		return false;
	}

	public bool GetLockTargetLocation(Vector outVector)
	{
		outVector.Reset();
		if (!HasLockTarget())
		{
			return false;
		}
		outVector.DeepCopy(FightCamera.LogicComponent.TargetLocation);
		return true;
	}

	public void SaveSeqCamera()
	{
		SavedSeqCameraThings = SequenceCamera?.PlayerComponent?.SaveSeqCamera();
	}

	public SeqCameraThings? GetSavedSeqCameraThings()
	{
		return SavedSeqCameraThings;
	}

	public void ResetSavedSeqCameraThings()
	{
		SavedSeqCameraThings = null;
	}

	public bool IsToLockOnCameraMode()
	{
		return CameraMode == ECustomCameraMode.LockOn;
	}

	public bool IsToSceneCameraMode()
	{
		return CameraMode == ECustomCameraMode.Scene;
	}

	public void SetViewInfo(Vector2D viewLocation, Vector2D viewSize, bool enableScissorOffset)
	{
		SeparateCameraLayout.SetViewInfo(viewLocation, viewSize, enableScissorOffset);
	}

	public void ReleaseOwnedSequenceSeparateCamera(string cameraName)
	{
		if (CameraController.Instance.GetSeparateCameraModel(cameraName) == this)
		{
			CameraController.Instance.DestroySeparateCameraModelImmediately(cameraName);
		}
	}

	public void ResetMainCameraLayout()
	{
		SetViewInfo(Vector2D.Create(0.0, 0.0), Vector2D.Create(1.0, 1.0), enableScissorOffset: false);
	}

	public void SetTargetViewInfo(float blendTime, Vector2D targetViewLocation, Vector2D targetViewSize, bool enableScissorOffset = false, UCurveFloat? blendCurve = null, Action? callback = null)
	{
		SeparateCameraLayout.SetTargetViewInfo(blendTime, targetViewLocation, targetViewSize, enableScissorOffset, blendCurve, callback);
	}

	public void UpdateCameraLayout(float deltaTime)
	{
		SeparateCameraLayout.BlendToTarget(deltaTime);
		UpdateBoundScreenEffectsPosition();
	}

	public void BindScreenEffect(int handleId)
	{
		BoundScreenEffectHandleIds.Add(handleId);
	}

	public void UnbindScreenEffect(int handleId)
	{
		BoundScreenEffectHandleIds.Remove(handleId);
	}

	private void UpdateBoundScreenEffectsPosition()
	{
		if (BoundScreenEffectHandleIds.Count == 0)
		{
			return;
		}
		SeparateCameraLayout separateCameraLayout = SeparateCameraLayout;
		if (separateCameraLayout == null)
		{
			return;
		}
		ScreenEffectModel instance = ScreenEffectModel.Instance;
		double num = separateCameraLayout.CurrentViewLocation.X + separateCameraLayout.CurrentViewSize.X;
		double num2 = (double.IsFinite(num) ? MathUtils.Instance.Clamp(num, 0.0, 1.0) : 0.0);
		int[] array = new int[BoundScreenEffectHandleIds.Count];
		BoundScreenEffectHandleIds.CopyTo(array);
		int[] array2 = array;
		foreach (int num3 in array2)
		{
			if (!instance.TrySetScreenEffectPosition(num3, (float)num2))
			{
				BoundScreenEffectHandleIds.Remove(num3);
			}
		}
	}

	public bool IsEnableScissorOffsetCenter()
	{
		return SeparateCameraLayout?.EnableScissorOffset ?? false;
	}

	public void UpdateCameraDitherRadius()
	{
		if (Time.Instance.Now < (double)NextFindStartHideDistanceTime)
		{
			return;
		}
		NextFindStartHideDistanceTime = (float)(Time.Instance.Now + 1000.0);
		List<EntityHandle> list = new List<EntityHandle>();
		CreatureModel.Instance.GetEntitiesInRange(2000f, (EEntityTypeQuery)496, list);
		CameraDitherStartHideDistance = FightCamera.LogicComponent.StartHideDistance;
		foreach (EntityHandle item in list)
		{
			WorldEntity? entity = item.Entity;
			if (entity != null && ((Entity)entity).Active)
			{
				CharacterActorComponent component = ((Entity)item.Entity).GetComponent<CharacterActorComponent>();
				if (component != null && !(component.StartHideDistance <= CameraDitherStartHideDistance))
				{
					CameraDitherStartHideDistance = component.StartHideDistance;
				}
			}
		}
	}

	public bool Init()
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (CameraName != "MainCamera")
		{
			APlayerController? playerController = Global.PlayerController;
			PlayerCameraManagerInternal = ((playerController != null) ? playerController.SpawnPlayerCameraManager() : null);
			if (PlayerCameraManagerInternal != null)
			{
				UActorComponent componentByClass = ((AActor)PlayerCameraManagerInternal).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UAkComponent.StaticClass()));
				((AActor)PlayerCameraManagerInternal).K2_DestroyComponent(componentByClass);
			}
		}
		SeparateCameraLayout = new SeparateCameraLayout(this);
		if (CameraName == "MainCamera")
		{
			SeparateCameraLayout.SetViewInfo(Vector2D.Create(0.0, 0.0), Vector2D.Create(1.0, 1.0), enableScissorOffset: false);
		}
		else
		{
			SeparateCameraLayout.SetViewInfo(Vector2D.Create(1.0, 0.0), Vector2D.Create(0.0, 1.0), enableScissorOffset: false);
		}
		SequenceCameraInternal = EntitySystem.Instance.Create<SequenceCamera>(-100, (IEntityArgs)(object)new EntityArgs<CameraModelInstance>(this));
		EntitySystem.Instance.Init((Entity)(object)SequenceCameraInternal);
		EntitySystem.Instance.Start((Entity)(object)SequenceCameraInternal);
		EntitySystem.Instance.Activate((Entity)(object)SequenceCameraInternal);
		EntitySystem.Instance.PostActive((Entity)(object)SequenceCameraInternal);
		((Entity)SequenceCameraInternal).SetTimeDilation(Time.Instance.TimeDilation);
		FightCameraInternal = EntitySystem.Instance.Create<FightCamera>(-100, (IEntityArgs)(object)new EntityArgs<CameraModelInstance>(this));
		EntitySystem.Instance.Init((Entity)(object)FightCameraInternal);
		EntitySystem.Instance.Start((Entity)(object)FightCameraInternal);
		EntitySystem.Instance.Activate((Entity)(object)FightCameraInternal);
		EntitySystem.Instance.PostActive((Entity)(object)FightCameraInternal);
		((Entity)FightCameraInternal).SetTimeDilation(Time.Instance.TimeDilation);
		WidgetCameraInternal = EntitySystem.Instance.Create<WidgetCamera>(-100, (IEntityArgs)(object)new EntityArgs<CameraModelInstance>(this));
		EntitySystem.Instance.Init((Entity)(object)WidgetCameraInternal);
		EntitySystem.Instance.Start((Entity)(object)WidgetCameraInternal);
		EntitySystem.Instance.Activate((Entity)(object)WidgetCameraInternal);
		EntitySystem.Instance.PostActive((Entity)(object)WidgetCameraInternal);
		((Entity)WidgetCameraInternal).SetTimeDilation(Time.Instance.TimeDilation);
		SceneCameraInternal = EntitySystem.Instance.Create<SceneCamera>(-100, (IEntityArgs)(object)new EntityArgs<CameraModelInstance>(this));
		EntitySystem.Instance.Init((Entity)(object)SceneCameraInternal);
		EntitySystem.Instance.Start((Entity)(object)SceneCameraInternal);
		EntitySystem.Instance.Activate((Entity)(object)SceneCameraInternal);
		EntitySystem.Instance.PostActive((Entity)(object)SceneCameraInternal);
		((Entity)SceneCameraInternal).SetTimeDilation(Time.Instance.TimeDilation);
		OrbitalCameraInternal = EntitySystem.Instance.Create<OrbitalCamera>(-100, (IEntityArgs)(object)new EntityArgs<CameraModelInstance>(this));
		EntitySystem.Instance.Init((Entity)(object)OrbitalCameraInternal);
		EntitySystem.Instance.Start((Entity)(object)OrbitalCameraInternal);
		EntitySystem.Instance.Activate((Entity)(object)OrbitalCameraInternal);
		EntitySystem.Instance.PostActive((Entity)(object)OrbitalCameraInternal);
		((Entity)OrbitalCameraInternal).SetTimeDilation(Time.Instance.TimeDilation);
		Global.CharacterCameraManager.CameraModifyCustomTimeDilation = Time.Instance.TimeDilation;
		CameraTransform = new FTransformDouble();
		CameraMovieModeController = new CameraMovieModeController();
		CameraMovieModeController.Start(this);
		for (int i = 0; i <= 5; i++)
		{
			CameraModeEnabledArray.Add(item: false);
			CameraModePriorityValues.Add(0);
		}
		CameraModeEnabledArray[0] = true;
		CameraModeSequence.Add(1);
		CameraModeSequence.Add(2);
		CameraModeSequence.Add(3);
		CameraModeSequence.Add(4);
		CameraModeSequence.Add(5);
		CameraModeSequence.Add(0);
		for (int j = 0; j < CameraModeSequence.Count; j++)
		{
			CameraModePriorityValues[CameraModeSequence[j]] = CameraModeSequence.Count - j;
		}
		SavedSeqCameraThings = null;
		EventSystem.Instance.Add<float, string>(EEventName.CameraViewTargetChanged, OnCameraViewTargetChanged);
		if (((ObjectBase)FightCameraInternal).Valid && ((ObjectBase)SequenceCameraInternal).Valid && ((ObjectBase)WidgetCameraInternal).Valid && ((ObjectBase)SceneCameraInternal).Valid)
		{
			return ((ObjectBase)OrbitalCameraInternal).Valid;
		}
		return false;
	}

	private void ClearScreenEffect()
	{
		UpdateBoundScreenEffectsPosition();
		if (BoundScreenEffectHandleIds.Count != 0)
		{
			int[] array = new int[BoundScreenEffectHandleIds.Count];
			BoundScreenEffectHandleIds.CopyTo(array);
			BoundScreenEffectHandleIds.Clear();
			ScreenEffectModel instance = ScreenEffectModel.Instance;
			int[] array2 = array;
			foreach (int handleId in array2)
			{
				instance?.EndScreenEffect(handleId);
			}
		}
	}

	public bool Clear()
	{
		if (HasAnimationCvarReservation)
		{
			OnBlendStopped?.Invoke();
		}
		CameraStreamingSourceModel.Instance.ReleaseStreamingSource(this);
		EventSystem.Instance.Remove<float, string>(EEventName.CameraViewTargetChanged, OnCameraViewTargetChanged);
		ClearScreenEffect();
		CameraSpecificLockTargetList.Clear();
		CameraSpecificLockTargetMap.Clear();
		Global.CharacterCameraManager.CameraModifyCustomTimeDilation = 1f;
		bool flag = EntitySystem.Instance.Destroy((Entity)(object)FightCameraInternal);
		FightCameraInternal = null;
		bool num = flag & EntitySystem.Instance.Destroy((Entity)(object)SequenceCameraInternal);
		SequenceCameraInternal = null;
		bool num2 = num & EntitySystem.Instance.Destroy((Entity)(object)WidgetCameraInternal);
		WidgetCameraInternal = null;
		bool num3 = num2 & EntitySystem.Instance.Destroy((Entity)(object)SceneCameraInternal);
		SceneCameraInternal = null;
		bool num4 = num3 & EntitySystem.Instance.Destroy((Entity)(object)OrbitalCameraInternal);
		OrbitalCameraInternal = null;
		bool result = num4 & DestroyFreeCamera();
		CameraTransform = null;
		SavedSeqCameraThings = null;
		CameraMovieModeController?.End();
		CameraMovieModeController = null;
		DitherEntityGroups.Clear();
		if (CameraName != "MainCamera" && PlayerCameraManagerInternal != null)
		{
			APlayerController? playerController = Global.PlayerController;
			if (playerController != null)
			{
				playerController.AdditionalPlayerCameraManagers.Remove(PlayerCameraManagerInternal);
			}
			((AActor)PlayerCameraManagerInternal).K2_DestroyActor();
			PlayerCameraManagerInternal = null;
		}
		return result;
	}

	public bool CreateFreeCamera()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		FreeCameraInternal = EntitySystem.Instance.Create<FreeCamera>(-100, (IEntityArgs)(object)new EntityArgs<CameraModelInstance>(this));
		EntitySystem.Instance.Init((Entity)(object)FreeCameraInternal);
		EntitySystem.Instance.Start((Entity)(object)FreeCameraInternal);
		EntitySystem.Instance.Activate((Entity)(object)FreeCameraInternal);
		EntitySystem.Instance.PostActive((Entity)(object)FreeCameraInternal);
		((Entity)FreeCameraInternal).SetTimeDilation(Time.Instance.TimeDilation);
		return ((ObjectBase)FreeCameraInternal).Valid;
	}

	public bool DestroyFreeCamera()
	{
		if (FreeCameraInternal == null)
		{
			return true;
		}
		bool result = EntitySystem.Instance.Destroy((Entity)(object)FreeCameraInternal);
		FreeCameraInternal = null;
		return result;
	}

	private void OnCameraViewTargetChanged(float blendTime, string cameraName)
	{
		if (!(cameraName != CameraName) && LogicHideHeadEnabled)
		{
			if (CameraMode == ECustomCameraMode.Widget)
			{
				SetHideHeadDisabled(v: true, EHideHeadDisabledEnum.UI);
				FightCamera?.LogicComponent?.ForceTickOutSide();
				FightCamera?.LogicComponent?.Character?.CharRenderingComponent?.UpdateMaterialEffectsOnly();
			}
			else
			{
				SetHideHeadDisabled(v: false, EHideHeadDisabledEnum.UI);
				FightCamera?.LogicComponent?.ForceTickOutSide();
				FightCamera?.LogicComponent?.Character?.CharRenderingComponent?.UpdateMaterialEffectsOnly();
			}
		}
	}

	private static int CompareCameraSpecificLockIdPriority(CameraSpecificLockTarget a, CameraSpecificLockTarget b)
	{
		if (a.Group != b.Group)
		{
			return b.Group - a.Group;
		}
		if (a.Priority == b.Priority)
		{
			return -1;
		}
		return b.Priority - a.Priority;
	}
}
