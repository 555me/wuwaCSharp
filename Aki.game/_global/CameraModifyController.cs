using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Core.Common;
using CSharpScript.Core.Utils.LockingHandler;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

[GeneratePropertyAccessMethod(true, true, null)]
public class CameraModifyController : CameraControllerBase, ICanGetConfigMapValue
{
	private const int MODIFY_SMALL_LENGTH = 1;

	private const int INVALID_MODIFY_INSTANCE = -1;

	[StaticVariableRuleIgnore]
	private static readonly int BanForcePlayModify = GameplayTagDefine.EGameplayTagId["功能.通用镜头.屏蔽modify强制生效"];

	public float ModifyArmLengthLagSpeed;

	public float ModifyArmOffsetLagSpeed;

	public float ModifyCameraOffsetLagSpeed;

	public float ModifyArmRotationLagSpeed;

	public float ModifyFovLagSpeed;

	public int ModifyInstance;

	private float ModifyElapsedTime;

	private Nullable ModifyTag;

	private float ModifyDuration;

	private float ModifyBlendInTime;

	private float ModifyBlendOutTime;

	private float ModifyFadeOutTime;

	private bool IsBreakPreviousPlayerLocationModify;

	private CurveBase? ModifyBlendInCurve;

	private CurveBase? ModifyBlendOutCurve;

	private bool IsModifyBlendingOut;

	public bool IsModifyFadeOut;

	public EBlendState CurrentBlendState;

	public readonly CameraFadeOutData ModifyFadeOutData = new CameraFadeOutData();

	public CameraModify? ModifySettings;

	private UAnimSequenceBase? ModifyAnimSequence;

	public UAnimMontage? ModifyMontage;

	private UAnimInstance? ModifyAnimInstance;

	public bool ModifyArmLength;

	public bool ModifyArmOffset;

	private bool ModifyCameraOffset;

	private bool ModifyArmRotationPitch;

	private bool ModifyArmRotationYaw;

	private bool ModifyArmRotationRoll;

	private bool ModifyPlayerLocation;

	private OneOf<TsBaseCharacter, TsBaseVehicle> AnimOwner;

	private OneOf<TsBaseCharacter, TsBaseVehicle> LookAtActor;

	private Entity? LookAtEntity;

	private string LookAtActorSocket = "";

	private readonly Vector TargetLocation = Vector.Create();

	private readonly Vector TmpPlayerLocation = Vector.Create();

	private bool ModifyFov;

	private bool ModifyLens;

	private bool HasInput;

	private bool FirstModifyArmRotationPitch = true;

	private bool FirstModifyArmRotationYaw = true;

	private bool FirstModifyArmRotationRoll = true;

	private readonly Quat MaxAngleFixQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private float TargetArmRotatorPitch;

	private float TargetArmRotatorYaw;

	private float TargetArmRotatorRoll;

	private readonly ModifyEndContext ModifyEndContext = new ModifyEndContext();

	private readonly Rotator TempTargetArmRotator = Rotator.Create();

	private readonly Rotator StartTargetArmRotator = Rotator.Create();

	private readonly Rotator FadeOutStartRotator = Rotator.Create();

	private readonly Vector TmpTargetArmOffset = Vector.Create();

	private readonly Rotator TmpFinalRotator = Rotator.Create();

	private readonly Rotator TmpFinalRotatorInGravity = Rotator.Create();

	private readonly VirtualCamera FirstStartVirtualCamera = new VirtualCamera();

	private readonly VirtualCamera StartVirtualCamera = new VirtualCamera();

	private float StartAutoCameraArmLengthAddition;

	private readonly Vector StartAutoCameraArmOffset = Vector.Create();

	private readonly Rotator TmpRotator = Rotator.Create();

	private readonly Rotator TmpRotator2 = Rotator.Create();

	private readonly Rotator TmpRotator3 = Rotator.Create();

	private readonly Rotator TmpRotator4 = Rotator.Create();

	private readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat TmpQuat2 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Vector TmpVector = Vector.Create();

	private bool EnableDebugModifyZoomModifier = true;

	private bool EnableDebugFadeOutZoomModifier = true;

	public bool IsDebugCurveEval;

	private readonly CameraBlendOutData BlendOutData = new CameraBlendOutData();

	private readonly Action OnAllMontageInstancesEnded;

	private readonly Action<UAnimMontage?, bool> OnMontageEnded;

	private readonly Action<UAnimMontage?> OnMontageStarted;

	private readonly Action<int> OnLookAtEntityDead;

	private readonly Action<EntityHandle?, EntityHandle?> OnVisionMorphEnd;

	private readonly Action<ULevelSequence, AActor, ALevelSequenceActor, FTransformDouble, bool, bool, string> OnPlayCameraLevelSequence;

	private readonly Action<int, int, bool> OnCharBeforeUseSkill;

	private bool IsAimingInternal;

	private readonly UniqueLockingHandler<EModifyInternalLockReason> ModifyLockHandler = new UniqueLockingHandler<EModifyInternalLockReason>();

	private int Priority;

	private bool ModifyArmRotation
	{
		get
		{
			if (!ModifyArmRotationPitch && !ModifyArmRotationYaw)
			{
				return ModifyArmRotationRoll;
			}
			return true;
		}
	}

	protected bool IsAiming
	{
		get
		{
			return IsAimingInternal;
		}
		set
		{
			if (IsAimingInternal != value)
			{
				IsAimingInternal = value;
				if (IsAimingInternal)
				{
					Lock(this);
				}
				else
				{
					Unlock(this);
				}
			}
		}
	}

	public override bool IsActivate
	{
		get
		{
			if (!base.IsActivate)
			{
				CameraModify? modifySettings = ModifySettings;
				if (modifySettings != null && modifySettings.IsForcePlayModify)
				{
					return !Camera.ContainsTag(BanForcePlayModify);
				}
				return false;
			}
			return true;
		}
	}

	public bool IsModified => ModifySettings != null;

	public CameraModifyController(FightCameraLogicComponent camera)
		: base(camera)
	{
		OnAllMontageInstancesEnded = OnAllMontageInstancesEndedHandler;
		OnMontageEnded = OnMontageEndedHandler;
		OnMontageStarted = OnMontageStartedHandler;
		OnLookAtEntityDead = OnLookAtEntityDeadHandler;
		OnVisionMorphEnd = OnVisionMorphEndHandler;
		OnPlayCameraLevelSequence = OnPlayCameraLevelSequenceHandler;
		OnCharBeforeUseSkill = OnCharBeforeUseSkillHandler;
	}

	private void OnAllMontageInstancesEndedHandler()
	{
		if (ModifyMontage != null)
		{
			UAnimMontage? modifyMontage = ModifyMontage;
			UAnimInstance? modifyAnimInstance = ModifyAnimInstance;
			if (modifyMontage != ((modifyAnimInstance != null) ? modifyAnimInstance.GetCurrentActiveMontage() : null))
			{
				EndModify(withFadeOut: true, useFadeOutTime: true);
			}
		}
	}

	private void OnMontageEndedHandler(UAnimMontage? montage, bool interrupt)
	{
		if (ModifyMontage != null)
		{
			UAnimMontage? modifyMontage = ModifyMontage;
			UAnimInstance? modifyAnimInstance = ModifyAnimInstance;
			if (modifyMontage != ((modifyAnimInstance != null) ? modifyAnimInstance.GetCurrentActiveMontage() : null))
			{
				EndModify(withFadeOut: true, useFadeOutTime: true);
			}
		}
	}

	private void OnMontageStartedHandler(UAnimMontage? montage)
	{
		if (ModifyMontage != null && ModifyMontage != montage)
		{
			EndModify(withFadeOut: true, useFadeOutTime: true);
		}
	}

	private void OnLookAtEntityDeadHandler(int id)
	{
		if (LookAtActor.HasValue && id == (LookAtActor.IsT1 ? LookAtActor.AsT1.EntityId : LookAtActor.AsT2.EntityId))
		{
			EndModify(withFadeOut: true, useFadeOutTime: false);
		}
	}

	private void OnVisionMorphEndHandler(EntityHandle? roleEntityHandle, EntityHandle? visionEntityHandle)
	{
		if (visionEntityHandle != null && visionEntityHandle.Valid && (object)visionEntityHandle.Entity == LookAtEntity)
		{
			EndModify(withFadeOut: true, useFadeOutTime: true);
		}
	}

	private void OnPlayCameraLevelSequenceHandler(ULevelSequence levelSequence, AActor role, ALevelSequenceActor sequenceActor, FTransformDouble startTrans, bool playResult, bool isStopModify, string cameraName)
	{
		if (!(cameraName != CameraModel?.CameraName) && playResult && isStopModify)
		{
			if (IsModified && AnimOwner.HasValue && (AnimOwner.IsT1 ? ((UnrealObject)AnimOwner.AsT1).IsValid() : ((UnrealObject)AnimOwner.AsT2).IsValid()) && CameraUtility.CheckFormationControlState(CharacterModel.Instance.GetHandle(AnimOwner.IsT1 ? AnimOwner.AsT1.EntityId : AnimOwner.AsT2.EntityId), needLocal: true))
			{
				EndModify(withFadeOut: true, useFadeOutTime: true);
			}
			EndModifyFadeOut(isRestoreToFinalValue: true);
		}
	}

	private void OnCharBeforeUseSkillHandler(int entityId, int skillId, bool isAutonomousProxy)
	{
		if (!isAutonomousProxy || !IsModified)
		{
			return;
		}
		foreach (ResetFinalArmLengthToDynamicValueData resetFinalArmLengthToDynamicValue in ModifySettings.ResetFinalArmLengthToDynamicValueList)
		{
			if (resetFinalArmLengthToDynamicValue.ArmLengthDynamicValueType == ECameraModifier_Settings_ArmLengthDynamicValueType.技能Id && resetFinalArmLengthToDynamicValue.SkillId == skillId)
			{
				ModifyEndContext.Clear();
				ModifyEndContext.ArmLengthDynamicValueType = ECameraModifier_Settings_ArmLengthDynamicValueType.技能Id;
				ModifyEndContext.SkillId = skillId;
				EndModify(withFadeOut: true, useFadeOutTime: true, ModifyEndContext);
				break;
			}
		}
	}

	public override string Name()
	{
		return "ModifyController";
	}

	protected override void OnInit()
	{
		SetConfigMap(EFightCameraModify.臂长还原过渡速度, "ModifyArmLengthLagSpeed");
		SetConfigMap(EFightCameraModify.臂偏移还原过渡速度, "ModifyCameraOffsetLagSpeed");
		SetConfigMap(EFightCameraModify.旋转还原过渡速度, "ModifyArmRotationLagSpeed");
		SetConfigMap(EFightCameraModify.Fov还原过渡速度, "ModifyFovLagSpeed");
		SetConfigMap(EFightCameraModify.臂偏移原点还原过渡速度, "ModifyArmOffsetLagSpeed");
	}

	protected override void OnDisable()
	{
		if (IsModified)
		{
			EndModify(withFadeOut: true, useFadeOutTime: false);
		}
		if (IsModifyFadeOut)
		{
			EndModifyFadeOut();
		}
	}

	protected override void UpdateInternal(float deltaTime)
	{
		IsAiming = Camera.ContainsTag(GameplayTagDefine.EGameplayTagId["行为状态.方向状态.瞄准方向"]);
		if (!IsAiming)
		{
			UpdateModifyFadeOut(deltaTime);
			UpdateModifiers(deltaTime);
		}
	}

	protected override void UpdateDeactivateInternal(float deltaTime)
	{
		IsAiming = Camera.ContainsTag(GameplayTagDefine.EGameplayTagId["行为状态.方向状态.瞄准方向"]);
		if (!IsAiming)
		{
			UpdateModifyFadeOut(deltaTime);
		}
	}

	protected override void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		CameraModify? modifySettings = ModifySettings;
		if (modifySettings == null || !modifySettings.IsSwitchModifier)
		{
			EndModify(withFadeOut: true, useFadeOutTime: true);
		}
	}

	public int ApplyCameraModify(Nullable tag, float duration, float blendInTime, float blendOutTime, float breakBlendOutTime, SCameraModifier_Settings settings, UAnimSequenceBase? anim, OneOf<CurveBase, SBaseCurve> blendInCurve, OneOf<CurveBase, SBaseCurve> blendOutCurve, OneOf<TsBaseCharacter, TsBaseVehicle> newLookAtActor, string lookAtActorSocket, OneOf<TsBaseCharacter, TsBaseVehicle> animOwner)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		if (!base.IsActivate && (!settings.IsForcePlayModify || Camera.ContainsTag(BanForcePlayModify)))
		{
			return -1;
		}
		if (IsCameraModifyLocked())
		{
			return -1;
		}
		if (tag.HasValue && tag.Value.TagName != FName.NAME_None && !Camera.ContainsTag(GameplayTagExtensions.TagId(tag.Value)))
		{
			return -1;
		}
		if (settings.Priority < Priority)
		{
			return -1;
		}
		ModifyInstance++;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("tag", tag?.TagName);
		buffer[1] = ("montage", anim);
		buffer[2] = ("ArmLengthAddition", settings.CameraOffsetAdditional);
		buffer[3] = ("ModifyInstance", ModifyInstance);
		instance.Info((ELogModule)28, (ELogAuthor)58, "ApplyCameraModify", (ReadOnlySpan<(string, object)>)buffer);
		bool flag = IsModified || IsModifyFadeOut;
		if (IsDebugCurveEval & flag)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("prevModifyName", ModifySettings?.Name ?? "FadeOut");
			buffer2[1] = ("newModifyName", settings.ModifySettingsAdditional.Name);
			buffer2[2] = ("isModified", IsModified);
			buffer2[3] = ("isModifyFadeOut", IsModifyFadeOut);
			instance2.Info((ELogModule)28, (ELogAuthor)104, "[CurveEval][Interrupt] 新 Modify 打断旧 Modify", (ReadOnlySpan<(string, object)>)buffer2);
		}
		bool flag2 = IsModified && (ModifyArmLength || (ModifySettings?.IsModifiedArmLength ?? false));
		bool modifyArmOffset = IsModified && (ModifyArmOffset || (ModifySettings?.IsModifiedArmOffset ?? false));
		bool isBreakPreviousPlayerLocationModify = flag && ModifyPlayerLocation;
		bool flag3 = IsModified && (ModifyFov || (ModifySettings?.IsModifiedCameraFov ?? false));
		bool flag4 = IsModified && (ModifyCameraOffset || (ModifySettings?.IsModifiedCameraOffset ?? false));
		EndModify(!flag, useFadeOutTime: false);
		IsBreakPreviousPlayerLocationModify = isBreakPreviousPlayerLocationModify;
		Priority = settings.Priority;
		if (tag.HasValue && tag.Value.TagName != FName.NAME_None)
		{
			ModifyTag = tag;
		}
		Camera.CameraAdjustController.Lock(this);
		Camera.CameraGuideController.Lock(this);
		Camera.CopyVirtualCamera(StartVirtualCamera, Camera.CurrentCamera);
		if (!flag)
		{
			Camera.CopyVirtualCamera(FirstStartVirtualCamera, StartVirtualCamera);
		}
		ModifyDuration = duration;
		ModifyBlendInTime = blendInTime;
		ModifyBlendOutTime = blendOutTime;
		ModifyFadeOutTime = breakBlendOutTime;
		ModifyBlendInCurve = (CurveBase?)(blendInCurve.IsT1 ? ((object)blendInCurve.AsT1) : ((object)CurveUtils.CreateCurveByStruct(blendInCurve.IsT2 ? blendInCurve.AsT2 : null)));
		ModifyBlendOutCurve = (CurveBase?)(blendOutCurve.IsT1 ? ((object)blendOutCurve.AsT1) : ((object)CurveUtils.CreateCurveByStruct(blendOutCurve.IsT2 ? blendOutCurve.AsT2 : null)));
		ModifyElapsedTime = 0f;
		ModifySettings = new CameraModify(settings);
		Camera.SetSuppressClearRoll(ESuppressClearRollFlag.CameraModify);
		ModifyAnimSequence = anim;
		AnimOwner = animOwner;
		if (ModifySettings.StopModifyOnMontageEnd)
		{
			UAnimMontage val = (UAnimMontage)(object)((anim is UAnimMontage) ? anim : null);
			if (val != null)
			{
				ModifyMontage = val;
				ModifyAnimInstance = GetModifyAnimInstance(newLookAtActor, animOwner);
				UAnimInstance? modifyAnimInstance = ModifyAnimInstance;
				if (modifyAnimInstance != null)
				{
					modifyAnimInstance.OnMontageStarted.Add(OnMontageStarted);
				}
				UAnimInstance? modifyAnimInstance2 = ModifyAnimInstance;
				if (modifyAnimInstance2 != null)
				{
					modifyAnimInstance2.OnMontageEnded.Add(OnMontageEnded);
				}
				UAnimInstance? modifyAnimInstance3 = ModifyAnimInstance;
				if (modifyAnimInstance3 != null)
				{
					modifyAnimInstance3.OnAllMontageInstancesEnded.Add(OnAllMontageInstancesEnded);
				}
			}
		}
		ModifyArmLength = flag2 || !MathUtils.Instance.IsNearlyEqual((double)ModifySettings.ArmLengthAdditional, 0.0, (double?)null);
		ModifyArmOffset = modifyArmOffset;
		ModifyCameraOffset = flag4 || !ModifySettings.CameraOffsetAdditional.IsNearlyZero(0.0001);
		ModifyArmRotationPitch = !MathUtils.Instance.IsNearlyZero((double)ModifySettings.ArmRotationAdditional.Pitch, (double?)0.0001);
		ModifyArmRotationYaw = !MathUtils.Instance.IsNearlyZero((double)ModifySettings.ArmRotationAdditional.Yaw, (double?)0.0001);
		ModifyArmRotationRoll = !MathUtils.Instance.IsNearlyZero((double)ModifySettings.ArmRotationAdditional.Roll, (double?)0.0001);
		ModifyPlayerLocation = newLookAtActor.HasValue;
		LookAtActor = newLookAtActor;
		LookAtEntity = ((!newLookAtActor.HasValue) ? null : (newLookAtActor.IsT1 ? newLookAtActor.AsT1.GetEntityNoBlueprint() : newLookAtActor.AsT2.GetEntityNoBlueprint()));
		LookAtActorSocket = lookAtActorSocket;
		if (ModifyPlayerLocation)
		{
			EventSystem.Instance.Add(EEventName.CharOnRoleDead, OnLookAtEntityDead);
		}
		Entity? lookAtEntity = LookAtEntity;
		if (lookAtEntity != null && ((ObjectBase)lookAtEntity).Valid && LookAtEntityIsVision())
		{
			EventSystem.Instance.AddWithTarget(LookAtEntity, EEventName.VisionMorphEnd, OnVisionMorphEnd);
		}
		StartAutoCameraArmLengthAddition = Camera.CameraAutoController.CurrentAutoCameraArmLengthAddition;
		StartAutoCameraArmOffset.DeepCopy(Camera.CameraAutoController.CurrentAutoCameraArmOffset);
		ModifyFov = flag3 || ModifySettings.IsModifiedCameraFov;
		ModifyLens = ModifySettings.IsModifiedCameraLens;
		if (ModifySettings.OverrideCameraInput)
		{
			if (ModifyArmRotationPitch || (ModifySettings.IsModifiedArmRotation && ModifySettings.IsModifiedArmRotationPitch))
			{
				Camera.CameraInputController.LockArmRotationPitch(this);
			}
			if (ModifyArmRotationYaw || (ModifySettings.IsModifiedArmRotation && ModifySettings.IsModifiedArmRotationYaw))
			{
				Camera.CameraInputController.LockArmRotationYaw(this);
			}
			if (ModifyArmLength || ModifySettings.IsModifiedArmLength)
			{
				Camera.CameraInputController.LockArmLength(this);
			}
		}
		if (ModifySettings.IsLockInput)
		{
			Camera.CameraInputController.Lock(this);
		}
		if (ModifyArmRotation || ModifySettings.IsModifiedArmRotation)
		{
			Camera.CameraInputController.ResetCameraInput();
		}
		MaxAngleFixQuat.Reset();
		FirstModifyArmRotationPitch = true;
		FirstModifyArmRotationYaw = true;
		FirstModifyArmRotationRoll = true;
		BlendOutData.Reset();
		if (!EventSystem.Instance.Has(EEventName.PlayCameraLevelSequence, OnPlayCameraLevelSequence))
		{
			EventSystem.Instance.Add(EEventName.PlayCameraLevelSequence, OnPlayCameraLevelSequence);
		}
		if (!EventSystem.Instance.Has(EEventName.CharBeforeSkill, OnCharBeforeUseSkill))
		{
			EventSystem.Instance.Add(EEventName.CharBeforeSkill, OnCharBeforeUseSkill);
		}
		return ModifyInstance;
	}

	private void UpdateModifiers(float deltaSeconds)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (!IsModified)
		{
			return;
		}
		ModifyElapsedTime += deltaSeconds;
		if (ModifyTag.HasValue && !IsModifyBlendingOut)
		{
			if (Camera.ContainsTag(GameplayTagExtensions.TagId(ModifyTag.Value)))
			{
				if (ModifyElapsedTime > ModifyBlendInTime)
				{
					ModifyElapsedTime = ModifyBlendInTime;
				}
			}
			else if (ModifyElapsedTime < ModifyBlendInTime + ModifyDuration)
			{
				EndModify(withFadeOut: true, useFadeOutTime: true);
				return;
			}
		}
		float blendInTimeRatio = 0f;
		EBlendState? eBlendState;
		float num;
		float num2;
		if (ModifyElapsedTime < ModifyBlendInTime)
		{
			eBlendState = EBlendState.BlendIn;
			blendInTimeRatio = ModifyElapsedTime / ModifyBlendInTime;
			num = ((ModifyBlendInTime > 0f) ? ModifyBlendInCurve.GetCurrentValue(ModifyElapsedTime / ModifyBlendInTime) : 1f);
			num2 = ((ModifyBlendInTime > 0f) ? ModifyBlendInCurve.GetOffsetRate((ModifyElapsedTime - deltaSeconds) / ModifyBlendInTime, deltaSeconds / ModifyBlendInTime) : 1f);
		}
		else if (ModifyElapsedTime < ModifyBlendInTime + ModifyDuration)
		{
			eBlendState = EBlendState.Loop;
			num = 1f;
			num2 = 1f;
		}
		else
		{
			eBlendState = EBlendState.BlendOut;
			float num3 = ModifyElapsedTime - ModifyBlendInTime - ModifyDuration;
			num = ((ModifyBlendOutTime > 0f) ? ModifyBlendOutCurve.GetCurrentValue(num3 / ModifyBlendOutTime) : 1f);
			num2 = ((ModifyBlendOutTime > 0f) ? ModifyBlendOutCurve.GetOffsetRate((num3 - deltaSeconds) / ModifyBlendOutTime, deltaSeconds / ModifyBlendOutTime) : 1f);
			Priority = 0;
		}
		CurrentBlendState = eBlendState.Value;
		UpdateHasInput();
		UpdatePlayerLocationModifier(eBlendState.Value, num, num2);
		UpdateArmLocationModifier(eBlendState.Value, num, num2);
		UpdateArmLengthModifier(eBlendState.Value, num, blendInTimeRatio);
		UpdateArmOffsetModifier(eBlendState.Value, num, blendInTimeRatio);
		UpdateCameraOffsetModifier(eBlendState.Value, num, blendInTimeRatio);
		UpdateArmRotationModifier(eBlendState.Value, num, blendInTimeRatio);
		UpdateFovModifier(eBlendState.Value, num, blendInTimeRatio);
		UpdateLensModifier(eBlendState.Value, num, blendInTimeRatio);
		if (ModifyElapsedTime > ModifyBlendInTime + ModifyDuration + ModifyBlendOutTime)
		{
			EndModify(withFadeOut: true, useFadeOutTime: false);
		}
		else if (ModifySettings.StopModifyOnZoomInput && (ModifyArmLength || ModifySettings.IsModifiedArmLength) && HasZoomInput())
		{
			EndModify(withFadeOut: true, useFadeOutTime: true);
		}
	}

	private void UpdatePlayerLocationModifier(EBlendState state, float alpha, float _)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (!ModifyPlayerLocation)
		{
			return;
		}
		USkeletalMeshComponent val;
		if (LookAtActor.HasValue)
		{
			val = (LookAtActor.IsT1 ? ((ACharacter)LookAtActor.AsT1).Mesh : ((ACharacter)LookAtActor.AsT2).Mesh);
		}
		else
		{
			val = null;
		}
		if (val != null && ((UnrealObject)val).IsValid())
		{
			Vector targetLocation = TargetLocation;
			FVectorDouble val2 = ((USceneComponent)val).D_GetSocketLocation(FNameUtil.GetDynamicFName(LookAtActorSocket) ?? FName.NAME_None);
			targetLocation.FromUeVector(ref val2);
			switch (state)
			{
			case EBlendState.BlendIn:
				TmpVector.DeepCopy(IsBreakPreviousPlayerLocationModify ? TmpPlayerLocation : Camera.PlayerLocation);
				Vector.Lerp(TmpVector, TargetLocation, (double)alpha, Camera.PlayerLocation);
				TmpPlayerLocation.DeepCopy(Camera.PlayerLocation);
				ModifyPlayerLocation = true;
				break;
			case EBlendState.Loop:
				Camera.PlayerLocation.DeepCopy(TargetLocation);
				TmpPlayerLocation.DeepCopy(Camera.PlayerLocation);
				ModifyPlayerLocation = true;
				break;
			case EBlendState.BlendOut:
				Vector.Lerp(TmpPlayerLocation, Camera.PlayerLocation, (double)alpha, Camera.PlayerLocation);
				TmpPlayerLocation.DeepCopy(Camera.PlayerLocation);
				ModifyPlayerLocation = true;
				break;
			default:
				ModifyPlayerLocation = false;
				break;
			}
		}
		else
		{
			EndModify(withFadeOut: true, useFadeOutTime: false);
		}
	}

	private void UpdateArmLocationModifier(EBlendState state, float _, float alphaOffsetRate)
	{
		if (ModifySettings.IsLerpArmLocation)
		{
			switch (state)
			{
			case EBlendState.BlendIn:
				Vector.Lerp(Camera.CurrentCamera.ArmLocation, Camera.PlayerLocation, (double)alphaOffsetRate, Camera.DesiredCamera.ArmLocation);
				Vector.Lerp(StartAutoCameraArmOffset, Vector.Create(0.0, 0.0, 0.0), (double)alphaOffsetRate, Camera.CameraAutoController.CurrentAutoCameraArmOffset);
				break;
			case EBlendState.BlendOut:
				Vector.Lerp(Camera.CurrentCamera.ArmLocation, Camera.TmpArmLocation, (double)alphaOffsetRate, Camera.DesiredCamera.ArmLocation);
				Vector.Lerp(Vector.Create(0.0, 0.0, 0.0), StartAutoCameraArmOffset, (double)alphaOffsetRate, Camera.CameraAutoController.CurrentAutoCameraArmOffset);
				break;
			default:
				Camera.DesiredCamera.ArmLocation.DeepCopy(Camera.PlayerLocation);
				Camera.CameraAutoController.CurrentAutoCameraArmOffset.Set(0.0, 0.0, 0.0);
				break;
			}
			Camera.IsModifiedArmLocation = true;
		}
	}

	private void UpdateArmLengthModifier(EBlendState state, float alpha, float blendInTimeRatio)
	{
		if (!ModifySettings.IsModifiedArmLength && !ModifyArmLength)
		{
			return;
		}
		float num = alpha;
		float armLengthWithSetting = Camera.GetArmLengthWithSetting(Camera.CurrentCamera);
		float num2 = ((!ModifySettings.IsModifiedArmLength) ? (Camera.GetArmLengthWithSettingAndZoom(FirstStartVirtualCamera) / armLengthWithSetting) : (ModifySettings.ArmLength / armLengthWithSetting));
		if (ModifyArmLength)
		{
			num2 += ModifySettings.ArmLengthAdditional / armLengthWithSetting;
			num2 = Math.Max(num2, Camera.CurrentCamera.MinArmLength / armLengthWithSetting);
		}
		switch (state)
		{
		case EBlendState.BlendIn:
			if (ModifySettings.IsUseArmLengthFloatCurve)
			{
				num = ModifySettings.ArmLengthFloatCurve.GetCurrentValue(blendInTimeRatio);
			}
			Camera.DesiredCamera.ZoomModifier = MathUtils.Instance.Lerp(StartVirtualCamera.ZoomModifier, num2, num);
			if (ModifySettings.IsModifiedArmLength)
			{
				Camera.CameraAutoController.CurrentAutoCameraArmLengthAddition = MathUtils.Instance.Lerp(StartAutoCameraArmLengthAddition, 0f, num);
			}
			break;
		case EBlendState.Loop:
			Camera.DesiredCamera.ZoomModifier = num2;
			if (ModifySettings.IsModifiedArmLength)
			{
				Camera.CameraAutoController.CurrentAutoCameraArmLengthAddition = 0f;
			}
			break;
		case EBlendState.BlendOut:
			Camera.DesiredCamera.ZoomModifier = MathUtils.Instance.Lerp(num2, MathUtils.Instance.Clamp(GetFinalZoomModifierArmLength(), Camera.CurrentCamera.MinArmLength, Camera.CurrentCamera.MaxArmLength) / Camera.GetArmLengthWithSetting(Camera.CurrentCamera), alpha);
			if (ModifySettings.IsModifiedArmLength)
			{
				Camera.CameraAutoController.CurrentAutoCameraArmLengthAddition = MathUtils.Instance.Lerp(0f, StartAutoCameraArmLengthAddition, alpha);
			}
			break;
		}
		Camera.IsModifiedArmLength = true;
		Camera.IsModifiedZoomModifier = true;
		if ((double)Camera.DesiredCamera.ZoomModifier <= 1E-08 && EnableDebugModifyZoomModifier)
		{
			EnableDebugModifyZoomModifier = false;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray7<(string, object)> buffer = default;
			buffer[0] = ("state", state);
			buffer[1] = ("DesiredCamera.ZoomModifier", Camera.DesiredCamera.ZoomModifier);
			buffer[2] = ("this.StartVirtualCamera.ZoomModifier", StartVirtualCamera.ZoomModifier);
			buffer[3] = ("targetZoomModifier", num2);
			buffer[4] = ("ratio", num);
			buffer[5] = ("Anim", ModifyAnimSequence);
			buffer[6] = ("CameraConfigTags", Camera.CameraConfigController.GetCameraConfigTagsContent());
			instance.Info((ELogModule)28, (ELogAuthor)58, "[DebugZoomModifier UpdateArmLengthModifier]", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void UpdateArmOffsetModifier(EBlendState state, float alpha, float blendInTimeRatio)
	{
		if (!ModifySettings.IsModifiedArmOffset && !ModifyArmOffset)
		{
			return;
		}
		TmpTargetArmOffset.DeepCopy(ModifySettings.ArmOffset);
		float num = alpha;
		switch (state)
		{
		case EBlendState.BlendIn:
			if (ModifySettings.IsUseArmOffsetFloatCurve)
			{
				num = ModifySettings.ArmOffsetFloatCurve.GetCurrentValue(blendInTimeRatio);
			}
			Vector.Lerp(StartVirtualCamera.ArmOffset, TmpTargetArmOffset, (double)num, Camera.DesiredCamera.ArmOffset);
			break;
		case EBlendState.Loop:
			Camera.DesiredCamera.ArmOffset.DeepCopy(TmpTargetArmOffset);
			break;
		case EBlendState.BlendOut:
		{
			Vector val = Vector.Create((double)Camera.ArmOffsetX, (double)Camera.ArmOffsetY, (double)Camera.ArmOffsetZ);
			Vector.Lerp(TmpTargetArmOffset, val, (double)num, Camera.DesiredCamera.ArmOffset);
			break;
		}
		}
		Camera.IsModifiedCameraOffset = true;
	}

	private void UpdateCameraOffsetModifier(EBlendState state, float alpha, float blendInTimeRatio)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		if (!ModifySettings.IsModifiedCameraOffset && !ModifyCameraOffset)
		{
			return;
		}
		Vector val = Vector.Create();
		if (ModifySettings.IsModifiedCameraOffset)
		{
			FVector value = ModifySettings.CameraOffsetEval.GetValue(ModifyElapsedTime);
			float num = (ModifySettings.IsModifiedCameraOffsetX ? value.X : Camera.CameraOffsetX);
			float num2 = (ModifySettings.IsModifiedCameraOffsetY ? value.Y : Camera.CameraOffsetY);
			float num3 = (ModifySettings.IsModifiedCameraOffsetZ ? value.Z : Camera.CameraOffsetZ);
			val.Set((double)num, (double)num2, (double)num3);
		}
		else
		{
			val.X = Camera.CameraOffsetX;
			val.Y = Camera.CameraOffsetY;
			val.Z = Camera.CameraOffsetZ;
		}
		if (ModifyCameraOffset)
		{
			FVector value2 = ModifySettings.CameraOffsetAdditionalEval.GetValue(ModifyElapsedTime);
			val.X += (double)value2.X;
			val.Y += (double)value2.Y;
			val.Z += (double)value2.Z;
		}
		if (IsDebugCurveEval)
		{
			Vector cameraOffset = Camera.DesiredCamera.CameraOffset;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray9<(string, object)> buffer = default;
			buffer[0] = ("state", state);
			buffer[1] = ("t", ModifyElapsedTime);
			buffer[2] = ("alpha", alpha);
			buffer[3] = ("targetX", val.X);
			buffer[4] = ("targetY", val.Y);
			buffer[5] = ("targetZ", val.Z);
			buffer[6] = ("desiredX", cameraOffset.X);
			buffer[7] = ("desiredY", cameraOffset.Y);
			buffer[8] = ("desiredZ", cameraOffset.Z);
			instance.Info((ELogModule)28, (ELogAuthor)104, "[CurveEval][CameraOffset]", (ReadOnlySpan<(string, object)>)buffer);
		}
		float num4 = alpha;
		switch (state)
		{
		case EBlendState.BlendIn:
			if (ModifySettings.IsUseCameraOffsetFloatCurve)
			{
				num4 = ModifySettings.CameraOffsetFloatCurve.GetCurrentValue(blendInTimeRatio);
			}
			Vector.Lerp(StartVirtualCamera.CameraOffset, val, (double)num4, Camera.DesiredCamera.CameraOffset);
			break;
		case EBlendState.Loop:
			Camera.DesiredCamera.CameraOffset.DeepCopy(val);
			break;
		case EBlendState.BlendOut:
		{
			BlendOutData.SetBlendOutCameraOffset(val);
			Vector val2 = Vector.Create((double)Camera.CameraOffsetX, (double)Camera.CameraOffsetY, (double)Camera.CameraOffsetZ);
			Vector.Lerp(BlendOutData.CameraOffset, val2, (double)num4, Camera.DesiredCamera.CameraOffset);
			break;
		}
		}
		Camera.IsModifiedCameraOffset = true;
	}

	private void UpdateArmRotationModifier(EBlendState state, float alpha, float blendInTimeRatio)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		TempTargetArmRotator.FromUeRotator(Camera.PlayerRotator);
		if (ModifyPlayerLocation && LookAtActor.HasValue)
		{
			OneOf<TsBaseCharacter, TsBaseVehicle> lookAtActor = LookAtActor;
			if (lookAtActor.IsT1)
			{
				TsBaseCharacter asT = lookAtActor.AsT1;
				if (asT != null)
				{
					CharacterActorComponent characterActorComponent = asT.CharacterActorComponent;
					if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid)
					{
						TempTargetArmRotator.FromUeRotator(LookAtActor.AsT1.CharacterActorComponent.ActorRotationProxy);
						goto IL_00d0;
					}
				}
			}
			lookAtActor = LookAtActor;
			if (lookAtActor.IsT2)
			{
				TsBaseVehicle asT2 = lookAtActor.AsT2;
				if (asT2 != null)
				{
					VehicleActorComponent vehicleActorComponent = asT2.VehicleActorComponent;
					if (vehicleActorComponent != null && ((EntityComponent)vehicleActorComponent).Valid)
					{
						TempTargetArmRotator.FromUeRotator(LookAtActor.AsT2.VehicleActorComponent.ActorRotationProxy);
					}
				}
			}
		}
		goto IL_00d0;
		IL_00d0:
		if (Camera.IsInNormalGravityMode())
		{
			TmpFinalRotator.DeepCopy(GetFinalArmRotation());
		}
		else
		{
			TmpFinalRotator.DeepCopy(GetFinalArmQuaternion());
		}
		TempTargetArmRotator.Quaternion(TmpQuat);
		Camera.GravityInverseQuat.Multiply(TmpQuat, TmpQuat2);
		TmpQuat2.Rotator(TmpRotator);
		TempTargetArmRotator.DeepCopy(TmpRotator);
		GravityUtils.Instance.GetRotatorInGravity(TmpFinalRotator, Camera.GravityInverseQuat, TmpFinalRotatorInGravity);
		UpdateArmRotationPitchModifier(state, alpha, blendInTimeRatio, TempTargetArmRotator.Pitch, TmpFinalRotatorInGravity.Pitch);
		UpdateArmRotationYawModifier(state, alpha, blendInTimeRatio, TempTargetArmRotator.Yaw, TmpFinalRotatorInGravity.Yaw);
		UpdateArmRotationRollModifier(state, alpha, blendInTimeRatio, TempTargetArmRotator.Roll, TmpFinalRotatorInGravity.Roll);
	}

	private void UpdateArmRotationPitchModifier(EBlendState state, float alpha, float blendIntTimeRatio, float tempTargetArmRotatorPitch, float finalPitch)
	{
		if (Camera.IsModifiedArmRotationPitch || ((!ModifySettings.IsModifiedArmRotation || !ModifySettings.IsModifiedArmRotationPitch) && !ModifyArmRotationPitch) || (!ModifySettings.IsLockInput && HasInput))
		{
			return;
		}
		if (Camera.IsInNormalGravityMode())
		{
			TargetArmRotatorPitch = StartVirtualCamera.ArmRotation.Pitch;
		}
		else
		{
			TargetArmRotatorPitch = GravityUtils.Instance.GetRotatorInGravity(StartVirtualCamera.ArmRotation, Camera.GravityInverseQuat, TmpRotator).Pitch;
		}
		PreparePitchTarget(tempTargetArmRotatorPitch);
		if (ModifyArmRotationPitch)
		{
			TargetArmRotatorPitch += GetTargetRotatorAdditional(ECameraRotationAxis.Pitch);
		}
		Camera.IsModifiedArmRotationPitch = ModifySettings.IsModifiedArmRotationPitch || ModifyArmRotationPitch;
		float num = alpha;
		TmpRotator.DeepCopy(Camera.DesiredCamera.ArmRotation);
		TmpRotator.Quaternion(TmpQuat);
		switch (state)
		{
		case EBlendState.BlendIn:
		{
			if (ModifySettings.IsUseArmRotationFloatCurve)
			{
				num = ModifySettings.ArmRotationFloatCurve.GetCurrentValue(blendIntTimeRatio);
			}
			if (Camera.IsInNormalGravityMode())
			{
				Camera.DesiredCamera.ArmRotation.Pitch = Rotator.AxisLerp(StartVirtualCamera.ArmRotation.Pitch, TargetArmRotatorPitch, num);
				break;
			}
			float pitch = GravityUtils.Instance.GetRotatorInGravity(StartVirtualCamera.ArmRotation, Camera.GravityInverseQuat, TmpRotator).Pitch;
			GravityUtils.Instance.GetRotatorInGravity(Camera.DesiredCamera.ArmRotation, Camera.GravityInverseQuat, TmpRotator2);
			TmpRotator2.Pitch = Rotator.AxisLerp(pitch, TargetArmRotatorPitch, num);
			GravityUtils.Instance.GetRotatorInNormal(TmpRotator2, Camera.GravityQuat, Camera.DesiredCamera.ArmRotation);
			break;
		}
		case EBlendState.Loop:
			if (Camera.IsInNormalGravityMode())
			{
				Camera.DesiredCamera.ArmRotation.Pitch = TargetArmRotatorPitch;
				break;
			}
			GravityUtils.Instance.GetRotatorInGravity(Camera.DesiredCamera.ArmRotation, Camera.GravityInverseQuat, TmpRotator2);
			TmpRotator2.Pitch = TargetArmRotatorPitch;
			GravityUtils.Instance.GetRotatorInNormal(TmpRotator2, Camera.GravityQuat, Camera.DesiredCamera.ArmRotation);
			break;
		case EBlendState.BlendOut:
			BlendOutData.SetBlendOutArmRotationPitch(TargetArmRotatorPitch);
			if (Camera.IsInNormalGravityMode())
			{
				Camera.DesiredCamera.ArmRotation.Pitch = Rotator.AxisLerp(BlendOutData.ArmRotationPitch, finalPitch, num);
				break;
			}
			GravityUtils.Instance.GetRotatorInGravity(Camera.DesiredCamera.ArmRotation, Camera.GravityInverseQuat, TmpRotator2);
			TmpRotator2.Pitch = Rotator.AxisLerp(BlendOutData.ArmRotationPitch, finalPitch, num);
			GravityUtils.Instance.GetRotatorInNormal(TmpRotator2, Camera.GravityQuat, Camera.DesiredCamera.ArmRotation);
			break;
		}
	}

	private void UpdateArmRotationYawModifier(EBlendState state, float alpha, float blendIntTimeRatio, float tempTargetArmRotatorYaw, float finalYaw)
	{
		if (Camera.IsModifiedArmRotationYaw || ((!ModifySettings.IsModifiedArmRotation || !ModifySettings.IsModifiedArmRotationYaw) && !ModifyArmRotationYaw) || (!ModifySettings.IsLockInput && HasInput))
		{
			return;
		}
		if (Camera.IsInNormalGravityMode())
		{
			TargetArmRotatorYaw = StartVirtualCamera.ArmRotation.Yaw;
		}
		else
		{
			TargetArmRotatorYaw = GravityUtils.Instance.GetRotatorInGravity(StartVirtualCamera.ArmRotation, Camera.GravityInverseQuat, TmpRotator).Yaw;
		}
		PrepareYawTarget(tempTargetArmRotatorYaw);
		if (ModifyArmRotationYaw)
		{
			TargetArmRotatorYaw += GetTargetRotatorAdditional(ECameraRotationAxis.Yaw);
		}
		Camera.IsModifiedArmRotationYaw = ModifySettings.IsModifiedArmRotationYaw || ModifyArmRotationYaw;
		float num = alpha;
		switch (state)
		{
		case EBlendState.BlendIn:
		{
			if (ModifySettings.IsUseArmRotationFloatCurve)
			{
				num = ModifySettings.ArmRotationFloatCurve.GetCurrentValue(blendIntTimeRatio);
			}
			if (Camera.IsInNormalGravityMode())
			{
				Camera.DesiredCamera.ArmRotation.Yaw = Rotator.AxisLerp(StartVirtualCamera.ArmRotation.Yaw, TargetArmRotatorYaw, num);
				break;
			}
			float yaw = GravityUtils.Instance.GetRotatorInGravity(StartVirtualCamera.ArmRotation, Camera.GravityInverseQuat, TmpRotator).Yaw;
			GravityUtils.Instance.GetRotatorInGravity(Camera.DesiredCamera.ArmRotation, Camera.GravityInverseQuat, TmpRotator2);
			TmpRotator2.Yaw = Rotator.AxisLerp(yaw, TargetArmRotatorYaw, num);
			GravityUtils.Instance.GetRotatorInNormal(TmpRotator2, Camera.GravityQuat, Camera.DesiredCamera.ArmRotation);
			break;
		}
		case EBlendState.Loop:
			if (Camera.IsInNormalGravityMode())
			{
				Camera.DesiredCamera.ArmRotation.Yaw = TargetArmRotatorYaw;
				break;
			}
			GravityUtils.Instance.GetRotatorInGravity(Camera.DesiredCamera.ArmRotation, Camera.GravityInverseQuat, TmpRotator2);
			TmpRotator2.Yaw = TargetArmRotatorYaw;
			GravityUtils.Instance.GetRotatorInNormal(TmpRotator2, Camera.GravityQuat, Camera.DesiredCamera.ArmRotation);
			break;
		case EBlendState.BlendOut:
			BlendOutData.SetBlendOutArmRotationYaw(TargetArmRotatorYaw);
			if (Camera.IsInNormalGravityMode())
			{
				Camera.DesiredCamera.ArmRotation.Yaw = Rotator.AxisLerp(BlendOutData.ArmRotationYaw, finalYaw, num);
				break;
			}
			GravityUtils.Instance.GetRotatorInGravity(Camera.DesiredCamera.ArmRotation, Camera.GravityInverseQuat, TmpRotator2);
			TmpRotator2.Yaw = Rotator.AxisLerp(BlendOutData.ArmRotationYaw, finalYaw, num);
			GravityUtils.Instance.GetRotatorInNormal(TmpRotator2, Camera.GravityQuat, Camera.DesiredCamera.ArmRotation);
			break;
		}
	}

	private void UpdateArmRotationRollModifier(EBlendState state, float alpha, float blendIntTimeRatio, float tempTargetArmRotatorRoll, float finalRoll)
	{
		if (Camera.IsModifiedArmRotationRoll || ((!ModifySettings.IsModifiedArmRotation || !ModifySettings.IsModifiedArmRotationRoll) && !ModifyArmRotationRoll))
		{
			return;
		}
		if (Camera.IsInNormalGravityMode())
		{
			TargetArmRotatorRoll = StartVirtualCamera.ArmRotation.Roll;
		}
		else
		{
			TargetArmRotatorRoll = GravityUtils.Instance.GetRotatorInGravity(StartVirtualCamera.ArmRotation, Camera.GravityInverseQuat, TmpRotator).Roll;
		}
		PrepareRollTarget(tempTargetArmRotatorRoll);
		if (ModifyArmRotationRoll)
		{
			TargetArmRotatorRoll += GetTargetRotatorAdditional(ECameraRotationAxis.Roll);
		}
		Camera.IsModifiedArmRotationRoll = ModifySettings.IsModifiedArmRotationRoll || ModifyArmRotationRoll;
		float num = alpha;
		switch (state)
		{
		case EBlendState.BlendIn:
		{
			if (ModifySettings.IsUseArmRotationFloatCurve)
			{
				num = ModifySettings.ArmRotationFloatCurve.GetCurrentValue(blendIntTimeRatio);
			}
			if (Camera.IsInNormalGravityMode())
			{
				Camera.DesiredCamera.ArmRotation.Roll = Rotator.AxisLerp(StartVirtualCamera.ArmRotation.Roll, TargetArmRotatorRoll, num);
				break;
			}
			float roll = GravityUtils.Instance.GetRotatorInGravity(StartVirtualCamera.ArmRotation, Camera.GravityInverseQuat, TmpRotator).Roll;
			GravityUtils.Instance.GetRotatorInGravity(Camera.DesiredCamera.ArmRotation, Camera.GravityInverseQuat, TmpRotator2);
			TmpRotator2.Roll = Rotator.AxisLerp(roll, TargetArmRotatorRoll, num);
			GravityUtils.Instance.GetRotatorInNormal(TmpRotator2, Camera.GravityQuat, Camera.DesiredCamera.ArmRotation);
			break;
		}
		case EBlendState.Loop:
			if (Camera.IsInNormalGravityMode())
			{
				Camera.DesiredCamera.ArmRotation.Roll = TargetArmRotatorRoll;
				break;
			}
			GravityUtils.Instance.GetRotatorInGravity(Camera.DesiredCamera.ArmRotation, Camera.GravityInverseQuat, TmpRotator2);
			TmpRotator2.Roll = TargetArmRotatorRoll;
			GravityUtils.Instance.GetRotatorInNormal(TmpRotator2, Camera.GravityQuat, Camera.DesiredCamera.ArmRotation);
			break;
		case EBlendState.BlendOut:
			BlendOutData.SetBlendOutArmRotationRoll(TargetArmRotatorRoll);
			if (Camera.IsInNormalGravityMode())
			{
				Camera.DesiredCamera.ArmRotation.Roll = Rotator.AxisLerp(BlendOutData.ArmRotationRoll, finalRoll, num);
				break;
			}
			GravityUtils.Instance.GetRotatorInGravity(Camera.DesiredCamera.ArmRotation, Camera.GravityInverseQuat, TmpRotator2);
			TmpRotator2.Roll = Rotator.AxisLerp(BlendOutData.ArmRotationRoll, finalRoll, num);
			GravityUtils.Instance.GetRotatorInNormal(TmpRotator2, Camera.GravityQuat, Camera.DesiredCamera.ArmRotation);
			break;
		}
	}

	private void UpdateHasInput()
	{
		CharacterInputComponent? characterInputComponent = Camera.CharacterInputComponent;
		if (characterInputComponent != null && ((EntityComponent)characterInputComponent).Valid)
		{
			var (value, value2) = Camera.CharacterInputComponent.GetCameraInput();
			if ((double)Math.Abs(value) > 0.0001 || (double)Math.Abs(value2) > 0.0001)
			{
				HasInput = true;
			}
		}
	}

	private bool HasZoomInput()
	{
		CharacterInputComponent? characterInputComponent = Camera.CharacterInputComponent;
		if (characterInputComponent == null || !((EntityComponent)characterInputComponent).Valid)
		{
			return false;
		}
		return !MathUtils.Instance.IsNearlyZero((double)Camera.CharacterInputComponent.GetZoomInput(), (double?)0.0001);
	}

	private Rotator GetFinalArmRotation()
	{
		if (ModifySettings.ResetFinalArmRotation)
		{
			if (ModifySettings.IsResetFinalArmRotationToSpecificPitch)
			{
				TmpFinalRotator.Pitch = ModifySettings.ResetFinalArmRotationToSpecificPitch;
			}
			else
			{
				TmpFinalRotator.Pitch = Camera.DesiredCamera.ArmRotation.Pitch;
			}
			if (ModifySettings.IsResetFinalArmRotationToSpecificYaw)
			{
				CameraUtility.GetCameraCharacterRotation(TmpRotator);
				TmpFinalRotator.Yaw = TmpRotator.Yaw + ModifySettings.ResetFinalArmRotationToSpecificYaw;
			}
			else
			{
				TmpFinalRotator.Yaw = Camera.DesiredCamera.ArmRotation.Yaw;
			}
			TmpFinalRotator.Roll = 0f;
			return TmpFinalRotator;
		}
		return FirstStartVirtualCamera.ArmRotation;
	}

	private Rotator GetFinalArmQuaternion()
	{
		TmpFinalRotator.Reset();
		TmpRotator.Reset();
		if (ModifySettings.ResetFinalArmRotation)
		{
			if (!ModifySettings.IsResetFinalArmRotationToSpecificPitch)
			{
				TmpFinalRotator.Pitch = Camera.DesiredCamera.ArmRotation.Pitch;
			}
			if (!ModifySettings.IsResetFinalArmRotationToSpecificYaw)
			{
				TmpFinalRotator.Yaw = Camera.DesiredCamera.ArmRotation.Yaw;
			}
			TmpFinalRotator.Roll = 0f;
			GravityUtils.Instance.GetRotatorInGravity(TmpFinalRotator, Camera.GravityInverseQuat, TmpRotator2);
			if (ModifySettings.IsResetFinalArmRotationToSpecificPitch)
			{
				TmpRotator2.Pitch = ModifySettings.ResetFinalArmRotationToSpecificPitch;
			}
			if (ModifySettings.IsResetFinalArmRotationToSpecificYaw)
			{
				CameraUtility.GetCameraCharacterRotation(TmpRotator3);
				GravityUtils.Instance.GetRotatorInGravity(TmpRotator3, Camera.GravityInverseQuat, TmpRotator4);
				TmpRotator2.Yaw = TmpRotator4.Yaw + ModifySettings.ResetFinalArmRotationToSpecificYaw;
			}
			TmpRotator2.Roll = 0f;
			GravityUtils.Instance.GetRotatorInNormal(TmpRotator2, Camera.GravityQuat, TmpFinalRotator);
			return TmpFinalRotator;
		}
		return FirstStartVirtualCamera.ArmRotation;
	}

	private float GetFinalArmLength()
	{
		if (ModifySettings.ResetFinalArmLength)
		{
			return Camera.DesiredCamera.ArmLength;
		}
		return FirstStartVirtualCamera.ArmLength;
	}

	private float GetFinalZoomModifierArmLength(ModifyEndContext? modifyEndContext = null)
	{
		if (modifyEndContext != null)
		{
			foreach (ResetFinalArmLengthToDynamicValueData resetFinalArmLengthToDynamicValue in ModifySettings.ResetFinalArmLengthToDynamicValueList)
			{
				if (modifyEndContext.ArmLengthDynamicValueType == ECameraModifier_Settings_ArmLengthDynamicValueType.技能Id && resetFinalArmLengthToDynamicValue.ArmLengthDynamicValueType == modifyEndContext.ArmLengthDynamicValueType && resetFinalArmLengthToDynamicValue.SkillId == modifyEndContext.SkillId)
				{
					return resetFinalArmLengthToDynamicValue.ArmLength;
				}
			}
		}
		if (ModifySettings.ResetFinalArmLength && ModifySettings.IsModifiedArmLength)
		{
			return MathUtils.Instance.Clamp(ModifySettings.IsResetFinalArmLengthToSpecificValue ? ModifySettings.ResetFinalArmLengthToSpecificValue : (ModifySettings.ArmLength + (ModifyArmLength ? ModifySettings.ArmLengthAdditional : 0f)), Camera.CurrentCamera.MinArmLength, Camera.CurrentCamera.MaxArmLength);
		}
		return MathUtils.Instance.Clamp(FirstStartVirtualCamera.ZoomModifier * Camera.GetArmLengthWithSetting(FirstStartVirtualCamera), Camera.CurrentCamera.MinArmLength, Camera.CurrentCamera.MaxArmLength);
	}

	private void UpdateFovModifier(EBlendState state, float alpha, float blendInTimeRatio)
	{
		if (!ModifyFov)
		{
			return;
		}
		float num = alpha;
		float num2 = (ModifySettings.IsModifiedCameraFov ? ModifySettings.CameraFov : FirstStartVirtualCamera.Fov);
		switch (state)
		{
		case EBlendState.BlendIn:
			if (ModifySettings.IsUseFovFloatCurve)
			{
				num = ModifySettings.FovFloatCurve.GetCurrentValue(blendInTimeRatio);
			}
			Camera.DesiredCamera.Fov = MathUtils.Instance.Lerp(StartVirtualCamera.Fov, num2, num);
			break;
		case EBlendState.Loop:
			Camera.DesiredCamera.Fov = num2;
			break;
		case EBlendState.BlendOut:
			Camera.DesiredCamera.Fov = MathUtils.Instance.Lerp(num2, Camera.Fov, num);
			break;
		}
		Camera.IsModifiedFov = true;
	}

	private void UpdateLensModifier(EBlendState state, float alpha, float blendInTimeRatio)
	{
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		if (!ModifyLens)
		{
			return;
		}
		float num = alpha;
		float? fStop = null;
		float value = 0f;
		SCameraModifier_Lens cameraLens = ModifySettings.CameraLens;
		switch (state)
		{
		case EBlendState.BlendIn:
			if (ModifySettings.IsUseLensFloatCurve)
			{
				num = ModifySettings.LensFloatCurve.GetCurrentValue(blendInTimeRatio);
			}
			fStop = MathUtils.Instance.Lerp(cameraLens.StartFStop, cameraLens.EndFStop, num);
			value = MathUtils.Instance.Lerp(cameraLens.RadialBlurStartIntensity, cameraLens.RadialBlurEndIntensity, num);
			break;
		case EBlendState.Loop:
			fStop = cameraLens.EndFStop;
			value = cameraLens.RadialBlurEndIntensity;
			break;
		case EBlendState.BlendOut:
			fStop = MathUtils.Instance.Lerp(cameraLens.EndFStop, cameraLens.StartFStop, num);
			value = MathUtils.Instance.Lerp(cameraLens.RadialBlurEndIntensity, cameraLens.RadialBlurStartIntensity, num);
			break;
		}
		Camera.ApplyDepthOfField(fStop);
		Camera.ApplyRadialBlur(value, cameraLens.RadialBlurCenter, cameraLens.RadialBlurRadius, cameraLens.RadialBlurHardness, (int)cameraLens.RadialBlurPassNumber, (int)cameraLens.RadialBlurSampleNumber);
	}

	public void EndModify(bool withFadeOut, bool useFadeOutTime, ModifyEndContext? modifyEndContext = null)
	{
		if (!IsModified)
		{
			return;
		}
		Log.Instance.Info((ELogModule)28, (ELogAuthor)6, "EndModify", new ReadOnlySpan<(string, object)>(("withFadeOut", (object)withFadeOut)));
		Priority = 0;
		Camera.CameraAdjustController.Unlock(this);
		Camera.CameraGuideController.Unlock(this);
		if (ModifySettings.OverrideCameraInput)
		{
			if (ModifyArmRotationPitch || (ModifySettings.IsModifiedArmRotation && ModifySettings.IsModifiedArmRotationPitch))
			{
				Camera.CameraInputController.UnlockArmRotationPitch(this);
			}
			if (ModifyArmRotationYaw || (ModifySettings.IsModifiedArmRotation && ModifySettings.IsModifiedArmRotationYaw))
			{
				Camera.CameraInputController.UnlockArmRotationYaw(this);
			}
			if (ModifyArmLength || ModifySettings.IsModifiedArmLength)
			{
				Camera.CameraInputController.UnlockArmLength(this);
			}
		}
		if (withFadeOut)
		{
			StartModifyFadeOut(useFadeOutTime, modifyEndContext);
		}
		else
		{
			EndModifyFadeOut();
		}
		ModifyMontage = null;
		ModifyAnimSequence = null;
		AnimOwner.Clear();
		UAnimInstance? modifyAnimInstance = ModifyAnimInstance;
		if (modifyAnimInstance != null && ((UnrealObject)modifyAnimInstance).IsValid())
		{
			ModifyAnimInstance.OnMontageStarted.Remove(OnMontageStarted);
			ModifyAnimInstance.OnMontageEnded.Remove(OnMontageEnded);
			ModifyAnimInstance.OnAllMontageInstancesEnded.Remove(OnAllMontageInstancesEnded);
			ModifyAnimInstance = null;
		}
		ModifyArmLength = false;
		ModifyArmOffset = false;
		if (ModifySettings.IsModifiedCameraOffset || ModifyCameraOffset)
		{
			ModifyCameraOffset = false;
		}
		if (ModifyArmRotation)
		{
			ModifyArmRotationPitch = false;
			ModifyArmRotationYaw = false;
			ModifyArmRotationRoll = false;
		}
		if (ModifyFov)
		{
			ModifyFov = false;
		}
		if (ModifyTag.HasValue)
		{
			ModifyTag = null;
			IsModifyBlendingOut = false;
		}
		if (ModifyLens)
		{
			ModifyLens = false;
			Camera.ExitDepthOfField();
			Camera.ExitRadialBlur();
		}
		HasInput = false;
		ModifySettings = null;
		Camera.CameraInputController.Unlock(this);
		if (LookAtActor.HasValue)
		{
			EventSystem.Instance.Remove(EEventName.CharOnRoleDead, OnLookAtEntityDead);
		}
		LookAtActor.Clear();
		Entity? lookAtEntity = LookAtEntity;
		if (lookAtEntity != null && ((ObjectBase)lookAtEntity).Valid && LookAtEntityIsVision())
		{
			EventSystem.Instance.RemoveWithTarget(LookAtEntity, EEventName.VisionMorphEnd, OnVisionMorphEnd);
		}
		LookAtEntity = null;
		ModifyPlayerLocation = false;
		IsBreakPreviousPlayerLocationModify = false;
	}

	private void StartModifyFadeOut(bool useFadeOutTime = false, ModifyEndContext? modifyEndContext = null)
	{
		ModifyFadeOutData.ModifyArmLength = ModifySettings.IsModifiedArmLength || ModifyArmLength;
		if (ModifyFadeOutData.ModifyArmLength)
		{
			ModifyFadeOutData.StartArmLength = Camera.CurrentCamera.ArmLength;
			ModifyFadeOutData.ArmLength = GetFinalArmLength();
		}
		ModifyFadeOutData.ModifyZoomModifier = ModifyFadeOutData.ModifyArmLength;
		if (ModifyFadeOutData.ModifyZoomModifier)
		{
			ModifyFadeOutData.StartFinalArmLength = Camera.GetArmLengthWithSettingAndZoom(Camera.CurrentCamera, withClamp: false);
			ModifyFadeOutData.FinalArmLength = GetFinalZoomModifierArmLength(modifyEndContext);
		}
		ModifyFadeOutData.ModifyArmOffset = ModifySettings.IsModifiedArmOffset || ModifyArmOffset;
		if (ModifyFadeOutData.ModifyArmOffset)
		{
			ModifyFadeOutData.StartArmOffset = Camera.CurrentCamera.ArmOffset;
			ModifyFadeOutData.ArmOffset.DeepCopy(FirstStartVirtualCamera.ArmOffset);
		}
		GravityUtils.Instance.GetRotatorInGravity(Camera.CurrentCamera.ArmRotation, Camera.GravityInverseQuat, FadeOutStartRotator);
		if (Camera.IsInNormalGravityMode())
		{
			TmpFinalRotator.DeepCopy(GetFinalArmRotation());
		}
		else
		{
			TmpFinalRotator.DeepCopy(GetFinalArmQuaternion());
		}
		GravityUtils.Instance.GetRotatorInGravity(TmpFinalRotator, Camera.GravityInverseQuat, TmpFinalRotatorInGravity);
		ModifyFadeOutData.ModifyArmRotationPitch = (ModifyArmRotationPitch || (ModifySettings.IsModifiedArmRotation && ModifySettings.IsModifiedArmRotationPitch)) && (ModifySettings.IsLockInput || !HasInput);
		if (ModifyFadeOutData.ModifyArmRotationPitch)
		{
			ModifyFadeOutData.StartArmRotationPitch = FadeOutStartRotator.Pitch;
			ModifyFadeOutData.ArmRotationPitch = TmpFinalRotatorInGravity.Pitch;
		}
		ModifyFadeOutData.ModifyArmRotationYaw = (ModifyArmRotationYaw || (ModifySettings.IsModifiedArmRotation && ModifySettings.IsModifiedArmRotationYaw)) && (ModifySettings.IsLockInput || !HasInput);
		if (ModifyFadeOutData.ModifyArmRotationYaw)
		{
			ModifyFadeOutData.StartArmRotationYaw = FadeOutStartRotator.Yaw;
			ModifyFadeOutData.ArmRotationYaw = TmpFinalRotatorInGravity.Yaw;
		}
		ModifyFadeOutData.ModifyArmRotationRoll = (ModifyArmRotationRoll || (ModifySettings.IsModifiedArmRotation && ModifySettings.IsModifiedArmRotationRoll)) && !MathUtils.Instance.IsNearlyZero((double)Camera.DesiredCamera.ArmRotation.Roll, (double?)0.0001);
		if (ModifyFadeOutData.ModifyArmRotationRoll)
		{
			ModifyFadeOutData.StartArmRotationRoll = FadeOutStartRotator.Roll;
			ModifyFadeOutData.ArmRotationRoll = 0f;
		}
		ModifyFadeOutData.ModifyCameraOffset = ModifySettings.IsModifiedCameraOffset || ModifyCameraOffset;
		if (ModifyFadeOutData.ModifyCameraOffset)
		{
			ModifyFadeOutData.StartCameraOffset.DeepCopy(Camera.CurrentCamera.CameraOffset);
		}
		ModifyFadeOutData.ModifyFov = ModifyFov;
		if (ModifyFadeOutData.ModifyFov)
		{
			ModifyFadeOutData.StartFov = Camera.CurrentCamera.Fov;
			ModifyFadeOutData.Fov = Camera.Fov;
		}
		ModifyFadeOutData.ModifyPlayerLocation = ModifyPlayerLocation;
		if (ModifyFadeOutData.ModifyPlayerLocation)
		{
			ModifyFadeOutData.StartPlayerLocation.DeepCopy(Camera.PlayerLocation);
			ModifyFadeOutData.PlayerLocation.DeepCopy(TmpPlayerLocation);
		}
		ModifyFadeOutData.ElapsedTime = 0f;
		ModifyFadeOutData.FadeOutTotalTime = ModifyFadeOutTime;
		ModifyFadeOutData.UseFadeOutTimeLerp = useFadeOutTime;
		ModifyFadeOutData.BlendOutCurve = ModifyBlendOutCurve;
		IsModifyFadeOut = ModifyFadeOutData.ModifyArmLength || ModifyFadeOutData.ModifyArmOffset || ModifyFadeOutData.ModifyArmRotationPitch || ModifyFadeOutData.ModifyArmRotationYaw || ModifyFadeOutData.ModifyArmRotationRoll || ModifyFadeOutData.ModifyCameraOffset || ModifyFadeOutData.ModifyFov || ModifyFadeOutData.ModifyPlayerLocation;
		if (!IsModifyFadeOut)
		{
			Camera.ClearSuppressClearRoll(ESuppressClearRollFlag.CameraModify);
		}
	}

	public void EndModifyFadeOut(bool isRestoreToFinalValue = false)
	{
		if (isRestoreToFinalValue)
		{
			CameraFadeOutData modifyFadeOutData = ModifyFadeOutData;
			VirtualCamera desiredCamera = Camera.DesiredCamera;
			if (modifyFadeOutData.ModifyZoomModifier)
			{
				desiredCamera.ZoomModifier = modifyFadeOutData.FinalArmLength / Camera.GetArmLengthWithSetting(Camera.CurrentCamera);
				Camera.IsModifiedZoomModifier = true;
				Camera.IsModifiedArmLength = true;
			}
			if (modifyFadeOutData.ModifyArmOffset)
			{
				desiredCamera.ArmOffset = modifyFadeOutData.ArmOffset;
				Camera.IsModifiedArmOffset = true;
			}
			if (modifyFadeOutData.ModifyCameraOffset)
			{
				desiredCamera.CameraOffset.X = Camera.CameraOffsetX;
				desiredCamera.CameraOffset.Y = Camera.CameraOffsetY;
				desiredCamera.CameraOffset.Z = Camera.CameraOffsetZ;
				Camera.IsModifiedCameraOffset = true;
			}
			if (modifyFadeOutData.ModifyArmRotationPitch)
			{
				if (Camera.IsInNormalGravityMode())
				{
					desiredCamera.ArmRotation.Pitch = modifyFadeOutData.ArmRotationPitch;
				}
				else
				{
					GravityUtils.Instance.GetRotatorInGravity(Camera.DesiredCamera.ArmRotation, Camera.GravityInverseQuat, TmpRotator2);
					TmpRotator2.Pitch = modifyFadeOutData.ArmRotationPitch;
					GravityUtils.Instance.GetRotatorInNormal(TmpRotator2, Camera.GravityQuat, Camera.DesiredCamera.ArmRotation);
				}
			}
			if (modifyFadeOutData.ModifyArmRotationYaw)
			{
				if (Camera.IsInNormalGravityMode())
				{
					desiredCamera.ArmRotation.Yaw = modifyFadeOutData.ArmRotationYaw;
				}
				else
				{
					GravityUtils.Instance.GetRotatorInGravity(Camera.DesiredCamera.ArmRotation, Camera.GravityInverseQuat, TmpRotator2);
					TmpRotator2.Yaw = modifyFadeOutData.ArmRotationYaw;
					GravityUtils.Instance.GetRotatorInNormal(TmpRotator2, Camera.GravityQuat, Camera.DesiredCamera.ArmRotation);
				}
			}
			if (modifyFadeOutData.ModifyArmRotationRoll)
			{
				if (Camera.IsInNormalGravityMode())
				{
					desiredCamera.ArmRotation.Roll = modifyFadeOutData.ArmRotationRoll;
				}
				else
				{
					GravityUtils.Instance.GetRotatorInGravity(Camera.DesiredCamera.ArmRotation, Camera.GravityInverseQuat, TmpRotator2);
					TmpRotator2.Roll = modifyFadeOutData.ArmRotationRoll;
					GravityUtils.Instance.GetRotatorInNormal(TmpRotator2, Camera.GravityQuat, Camera.DesiredCamera.ArmRotation);
				}
			}
			if (modifyFadeOutData.ModifyFov)
			{
				desiredCamera.Fov = modifyFadeOutData.Fov;
				Camera.IsModifiedFov = true;
			}
		}
		IsModifyFadeOut = false;
		Camera.ClearSuppressClearRoll(ESuppressClearRollFlag.CameraModify);
		ModifyFadeOutData.ModifyArmLength = false;
		ModifyFadeOutData.ModifyArmOffset = false;
		ModifyFadeOutData.ModifyArmRotationPitch = false;
		ModifyFadeOutData.ModifyArmRotationYaw = false;
		ModifyFadeOutData.ModifyArmRotationRoll = false;
		ModifyFadeOutData.ModifyCameraOffset = false;
		ModifyFadeOutData.ModifyFov = false;
		ModifyFadeOutData.ModifyPlayerLocation = false;
		ModifyFadeOutData.BlendOutCurve = null;
		if (EventSystem.Instance.Has(EEventName.PlayCameraLevelSequence, OnPlayCameraLevelSequence))
		{
			EventSystem.Instance.Remove(EEventName.PlayCameraLevelSequence, OnPlayCameraLevelSequence);
		}
		if (EventSystem.Instance.Has(EEventName.CharBeforeSkill, OnCharBeforeUseSkill))
		{
			EventSystem.Instance.Remove(EEventName.CharBeforeSkill, OnCharBeforeUseSkill);
		}
	}

	private void UpdateModifyFadeOut(float deltaTime)
	{
		if (!IsModifyFadeOut)
		{
			return;
		}
		CameraFadeOutData modifyFadeOutData = ModifyFadeOutData;
		VirtualCamera currentCamera = Camera.CurrentCamera;
		VirtualCamera desiredCamera = Camera.DesiredCamera;
		ModifyFadeOutData.ElapsedTime += deltaTime;
		float alpha;
		if (modifyFadeOutData.FadeOutTotalTime <= 0f)
		{
			alpha = 1f;
		}
		else
		{
			alpha = ((modifyFadeOutData.BlendOutCurve != null) ? modifyFadeOutData.BlendOutCurve.GetCurrentValue(modifyFadeOutData.ElapsedTime / modifyFadeOutData.FadeOutTotalTime) : MathUtils.Instance.Clamp(modifyFadeOutData.ElapsedTime / modifyFadeOutData.FadeOutTotalTime, 0f, 1f));
		}
		if (modifyFadeOutData.ModifyZoomModifier)
		{
			if (Camera.IsModifiedZoomModifier)
			{
				modifyFadeOutData.ModifyZoomModifier = false;
				modifyFadeOutData.ModifyArmLength = false;
			}
			else
			{
				modifyFadeOutData.FinalArmLength = MathUtils.Instance.Clamp(modifyFadeOutData.FinalArmLength, Camera.CurrentCamera.MinArmLength, Camera.CurrentCamera.MaxArmLength);
				modifyFadeOutData.ModifyArmLength = false;
				CameraFadeOutData cameraFadeOutData = modifyFadeOutData;
				float num;
				if (modifyFadeOutData.UseFadeOutTimeLerp)
				{
					(cameraFadeOutData.ModifyZoomModifier, num) = FloatLerp(modifyFadeOutData.StartFinalArmLength, modifyFadeOutData.FinalArmLength, alpha, 0.0001f);
				}
				else
				{
					(cameraFadeOutData.ModifyZoomModifier, num) = FloatInterpTo(Camera.GetArmLengthWithSettingAndZoom(Camera.CurrentCamera, withClamp: false), modifyFadeOutData.FinalArmLength, deltaTime, ModifyArmLengthLagSpeed, 1f);
				}
				desiredCamera.ZoomModifier = num / Camera.GetArmLengthWithSetting(Camera.CurrentCamera);
				Camera.IsModifiedZoomModifier = true;
				Camera.IsModifiedArmLength = true;
				if ((double)Camera.DesiredCamera.ZoomModifier <= 1E-08 && EnableDebugFadeOutZoomModifier)
				{
					EnableDebugFadeOutZoomModifier = false;
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray5<(string, object)> buffer = default;
					buffer[0] = ("DesiredCamera.ZoomModifier", Camera.DesiredCamera.ZoomModifier);
					buffer[1] = ("finalArmLength", num);
					buffer[2] = ("ArmLength", Camera.GetArmLengthWithSetting(Camera.CurrentCamera));
					buffer[3] = ("Anim", ModifyAnimSequence);
					buffer[4] = ("CameraConfigTags", Camera.CameraConfigController.GetCameraConfigTagsContent());
					instance.Info((ELogModule)28, (ELogAuthor)58, "[DebugZoomModifier UpdateModifyFadeOut]", (ReadOnlySpan<(string, object)>)buffer);
				}
			}
		}
		if (modifyFadeOutData.ModifyArmOffset)
		{
			if (Camera.IsModifiedArmOffset)
			{
				modifyFadeOutData.ModifyArmOffset = false;
			}
			else
			{
				CameraFadeOutData cameraFadeOutData = modifyFadeOutData;
				VirtualCamera virtualCamera = desiredCamera;
				if (modifyFadeOutData.UseFadeOutTimeLerp)
				{
					(cameraFadeOutData.ModifyArmOffset, virtualCamera.ArmOffset) = VectorLerp(modifyFadeOutData.StartArmOffset, modifyFadeOutData.ArmOffset, alpha, 1f);
				}
				else
				{
					(cameraFadeOutData.ModifyArmOffset, virtualCamera.ArmOffset) = VectorInterpTo(currentCamera.ArmOffset, modifyFadeOutData.ArmOffset, deltaTime, ModifyArmOffsetLagSpeed, 1f);
				}
				Camera.IsModifiedArmOffset = true;
			}
		}
		if (modifyFadeOutData.ModifyCameraOffset)
		{
			if (Camera.IsModifiedCameraOffset)
			{
				modifyFadeOutData.ModifyCameraOffset = false;
			}
			else
			{
				modifyFadeOutData.CameraOffset.X = Camera.CameraOffsetX;
				modifyFadeOutData.CameraOffset.Y = Camera.CameraOffsetY;
				modifyFadeOutData.CameraOffset.Z = Camera.CameraOffsetZ;
				CameraFadeOutData cameraFadeOutData = modifyFadeOutData;
				VirtualCamera virtualCamera = desiredCamera;
				if (modifyFadeOutData.UseFadeOutTimeLerp)
				{
					(cameraFadeOutData.ModifyCameraOffset, virtualCamera.CameraOffset) = VectorLerp(modifyFadeOutData.StartCameraOffset, modifyFadeOutData.CameraOffset, alpha, 1f);
				}
				else
				{
					(cameraFadeOutData.ModifyCameraOffset, virtualCamera.CameraOffset) = VectorInterpTo(currentCamera.CameraOffset, modifyFadeOutData.CameraOffset, deltaTime, ModifyCameraOffsetLagSpeed, 1f);
				}
				Camera.IsModifiedCameraOffset = true;
			}
		}
		UpdateHasInput();
		GravityUtils.Instance.GetRotatorInGravity(Camera.CurrentCamera.ArmRotation, Camera.GravityInverseQuat, FadeOutStartRotator);
		if (modifyFadeOutData.ModifyArmRotationPitch)
		{
			if (Camera.IsModifiedArmRotationPitch || HasInput)
			{
				modifyFadeOutData.ModifyArmRotationPitch = false;
			}
			else if (Camera.IsInNormalGravityMode())
			{
				CameraFadeOutData cameraFadeOutData = modifyFadeOutData;
				Rotator armRotation = desiredCamera.ArmRotation;
				if (modifyFadeOutData.UseFadeOutTimeLerp)
				{
					(cameraFadeOutData.ModifyArmRotationPitch, armRotation.Pitch) = RotationAxisLerp(modifyFadeOutData.StartArmRotationPitch, modifyFadeOutData.ArmRotationPitch, alpha, 1f);
				}
				else
				{
					(cameraFadeOutData.ModifyArmRotationPitch, armRotation.Pitch) = RotationAxisInterpTo(currentCamera.ArmRotation.Pitch, modifyFadeOutData.ArmRotationPitch, deltaTime, ModifyArmRotationLagSpeed, 1f);
				}
			}
			else
			{
				CameraFadeOutData cameraFadeOutData = modifyFadeOutData;
				float pitch;
				if (modifyFadeOutData.UseFadeOutTimeLerp)
				{
					(cameraFadeOutData.ModifyArmRotationPitch, pitch) = RotationAxisLerp(modifyFadeOutData.StartArmRotationPitch, modifyFadeOutData.ArmRotationPitch, alpha, 1f);
				}
				else
				{
					(cameraFadeOutData.ModifyArmRotationPitch, pitch) = RotationAxisInterpTo(FadeOutStartRotator.Pitch, modifyFadeOutData.ArmRotationPitch, deltaTime, ModifyArmRotationLagSpeed, 1f);
				}
				GravityUtils.Instance.GetRotatorInGravity(Camera.DesiredCamera.ArmRotation, Camera.GravityInverseQuat, TmpRotator2);
				TmpRotator2.Pitch = pitch;
				GravityUtils.Instance.GetRotatorInNormal(TmpRotator2, Camera.GravityQuat, Camera.DesiredCamera.ArmRotation);
			}
		}
		if (modifyFadeOutData.ModifyArmRotationYaw)
		{
			if (Camera.IsModifiedArmRotationYaw || HasInput)
			{
				modifyFadeOutData.ModifyArmRotationYaw = false;
			}
			else if (Camera.IsInNormalGravityMode())
			{
				CameraFadeOutData cameraFadeOutData = modifyFadeOutData;
				Rotator armRotation = desiredCamera.ArmRotation;
				if (modifyFadeOutData.UseFadeOutTimeLerp)
				{
					(cameraFadeOutData.ModifyArmRotationYaw, armRotation.Yaw) = RotationAxisLerp(modifyFadeOutData.StartArmRotationYaw, modifyFadeOutData.ArmRotationYaw, alpha, 1f);
				}
				else
				{
					(cameraFadeOutData.ModifyArmRotationYaw, armRotation.Yaw) = RotationAxisInterpTo(currentCamera.ArmRotation.Yaw, modifyFadeOutData.ArmRotationYaw, deltaTime, ModifyArmRotationLagSpeed, 1f);
				}
			}
			else
			{
				float num2 = 0f;
				CameraFadeOutData cameraFadeOutData = modifyFadeOutData;
				if (modifyFadeOutData.UseFadeOutTimeLerp)
				{
					(cameraFadeOutData.ModifyArmRotationYaw, num2) = RotationAxisLerp(modifyFadeOutData.StartArmRotationYaw, modifyFadeOutData.ArmRotationYaw, alpha, 1f);
				}
				else
				{
					(cameraFadeOutData.ModifyArmRotationYaw, num2) = RotationAxisInterpTo(FadeOutStartRotator.Yaw, modifyFadeOutData.ArmRotationYaw, deltaTime, ModifyArmRotationLagSpeed, 1f);
				}
				GravityUtils.Instance.GetRotatorInGravity(Camera.DesiredCamera.ArmRotation, Camera.GravityInverseQuat, TmpRotator2);
				TmpRotator2.Yaw = num2;
				GravityUtils.Instance.GetRotatorInNormal(TmpRotator2, Camera.GravityQuat, Camera.DesiredCamera.ArmRotation);
			}
		}
		if (modifyFadeOutData.ModifyArmRotationRoll)
		{
			if (Camera.IsModifiedArmRotationRoll)
			{
				modifyFadeOutData.ModifyArmRotationRoll = false;
			}
			else if (Camera.IsInNormalGravityMode())
			{
				CameraFadeOutData cameraFadeOutData = modifyFadeOutData;
				Rotator armRotation = desiredCamera.ArmRotation;
				if (modifyFadeOutData.UseFadeOutTimeLerp)
				{
					(cameraFadeOutData.ModifyArmRotationRoll, armRotation.Roll) = RotationAxisLerp(modifyFadeOutData.StartArmRotationRoll, modifyFadeOutData.ArmRotationRoll, alpha, 1f);
				}
				else
				{
					(cameraFadeOutData.ModifyArmRotationRoll, armRotation.Roll) = RotationAxisInterpTo(currentCamera.ArmRotation.Roll, modifyFadeOutData.ArmRotationRoll, deltaTime, ModifyArmRotationLagSpeed, 1f);
				}
			}
			else
			{
				CameraFadeOutData cameraFadeOutData = modifyFadeOutData;
				float roll;
				if (modifyFadeOutData.UseFadeOutTimeLerp)
				{
					(cameraFadeOutData.ModifyArmRotationRoll, roll) = RotationAxisLerp(modifyFadeOutData.StartArmRotationRoll, modifyFadeOutData.ArmRotationRoll, alpha, 1f);
				}
				else
				{
					(cameraFadeOutData.ModifyArmRotationRoll, roll) = RotationAxisInterpTo(FadeOutStartRotator.Roll, modifyFadeOutData.ArmRotationRoll, deltaTime, ModifyArmRotationLagSpeed, 1f);
				}
				GravityUtils.Instance.GetRotatorInGravity(Camera.DesiredCamera.ArmRotation, Camera.GravityInverseQuat, TmpRotator2);
				TmpRotator2.Roll = roll;
				GravityUtils.Instance.GetRotatorInNormal(TmpRotator2, Camera.GravityQuat, Camera.DesiredCamera.ArmRotation);
			}
		}
		if (IsDebugCurveEval)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer2 = default;
			buffer2[0] = ("desiredX", desiredCamera.CameraOffset.X);
			buffer2[1] = ("desiredY", desiredCamera.CameraOffset.Y);
			buffer2[2] = ("desiredZ", desiredCamera.CameraOffset.Z);
			buffer2[3] = ("desiredPitch", desiredCamera.ArmRotation.Pitch);
			buffer2[4] = ("desiredYaw", desiredCamera.ArmRotation.Yaw);
			buffer2[5] = ("desiredRoll", desiredCamera.ArmRotation.Roll);
			instance2.Info((ELogModule)28, (ELogAuthor)104, "[CurveEval][FadeOut] Modify FadeOut", (ReadOnlySpan<(string, object)>)buffer2);
		}
		if (modifyFadeOutData.ModifyFov)
		{
			if (Camera.IsModifiedFov)
			{
				modifyFadeOutData.ModifyFov = false;
			}
			else
			{
				CameraFadeOutData cameraFadeOutData = modifyFadeOutData;
				VirtualCamera virtualCamera = desiredCamera;
				if (modifyFadeOutData.UseFadeOutTimeLerp)
				{
					(cameraFadeOutData.ModifyFov, virtualCamera.Fov) = FloatLerp(modifyFadeOutData.StartFov, modifyFadeOutData.Fov, alpha, 1f);
				}
				else
				{
					(cameraFadeOutData.ModifyFov, virtualCamera.Fov) = FloatInterpTo(currentCamera.Fov, modifyFadeOutData.Fov, deltaTime, ModifyFovLagSpeed, 1f);
				}
				Camera.IsModifiedFov = true;
			}
		}
		if (modifyFadeOutData.ModifyPlayerLocation)
		{
			CameraFadeOutData cameraFadeOutData = modifyFadeOutData;
			CameraFadeOutData cameraFadeOutData2 = modifyFadeOutData;
			if (modifyFadeOutData.UseFadeOutTimeLerp)
			{
				(cameraFadeOutData.ModifyPlayerLocation, cameraFadeOutData2.PlayerLocation) = VectorLerp(modifyFadeOutData.PlayerLocation, Camera.PlayerLocation, alpha, 1f);
			}
			else
			{
				(cameraFadeOutData.ModifyPlayerLocation, cameraFadeOutData2.PlayerLocation) = VectorInterpTo(modifyFadeOutData.PlayerLocation, Camera.PlayerLocation, deltaTime, ModifyCameraOffsetLagSpeed, 1f);
			}
			Camera.PlayerLocation.DeepCopy(modifyFadeOutData.PlayerLocation);
		}
		if (modifyFadeOutData.UseFadeOutTimeLerp && modifyFadeOutData.ElapsedTime > modifyFadeOutData.FadeOutTotalTime)
		{
			IsModifyFadeOut = false;
			EndModifyFadeOut();
			return;
		}
		IsModifyFadeOut = modifyFadeOutData.ModifyArmLength || modifyFadeOutData.ModifyArmOffset || modifyFadeOutData.ModifyZoomModifier || modifyFadeOutData.ModifyCameraOffset || modifyFadeOutData.ModifyArmRotationPitch || modifyFadeOutData.ModifyArmRotationYaw || modifyFadeOutData.ModifyArmRotationRoll || modifyFadeOutData.ModifyFov || modifyFadeOutData.ModifyPlayerLocation;
		if (!IsModifyFadeOut)
		{
			Camera.ClearSuppressClearRoll(ESuppressClearRollFlag.CameraModify);
		}
	}

	private UAnimInstance? GetModifyAnimInstance(OneOf<TsBaseCharacter, TsBaseVehicle> newLookAtActor, OneOf<TsBaseCharacter, TsBaseVehicle> montageOwner)
	{
		Entity val = null;
		if (newLookAtActor.HasValue)
		{
			if (newLookAtActor.IsT1)
			{
				val = newLookAtActor.AsT1.GetEntityNoBlueprint();
			}
			else if (newLookAtActor.IsT2)
			{
				val = newLookAtActor.AsT2.GetEntityNoBlueprint();
			}
		}
		else
		{
			object obj;
			if (montageOwner.HasValue)
			{
				obj = (montageOwner.IsT1 ? montageOwner.AsT1.GetEntityNoBlueprint() : montageOwner.AsT2.GetEntityNoBlueprint());
			}
			else
			{
				obj = null;
			}
			CreatureDataComponent creatureDataComponent = ((obj != null) ? ((Entity)obj).GetComponent<CreatureDataComponent>() : null);
			if ((creatureDataComponent == null || !creatureDataComponent.IsVision()) && (creatureDataComponent == null || !creatureDataComponent.IsMonster()))
			{
				val = (Entity)(object)Camera.CharacterEntityHandle.Entity;
			}
			else
			{
				val = (montageOwner.IsT1 ? montageOwner.AsT1.GetEntityNoBlueprint() : montageOwner.AsT2.GetEntityNoBlueprint());
			}
		}
		if (val == null)
		{
			return null;
		}
		return val.GetComponent<CharacterAnimationComponent>()?.MainAnimInstance;
	}

	private bool LookAtEntityIsVision()
	{
		Entity? lookAtEntity = LookAtEntity;
		CreatureDataComponent creatureDataComponent = ((lookAtEntity != null) ? lookAtEntity.GetComponent<CreatureDataComponent>() : null);
		if (creatureDataComponent == null || !((EntityComponent)creatureDataComponent).Valid)
		{
			return false;
		}
		return creatureDataComponent.IsVision();
	}

	public (bool, float) FloatInterpTo(float current, float target, float deltaTime, float interpSpeed, float nearValue)
	{
		double num = MathUtils.Instance.InterpTo((double)current, (double)target, (double)deltaTime, (double)interpSpeed);
		if (Math.Abs(current - target) < nearValue)
		{
			return (false, target);
		}
		return (true, (float)num);
	}

	public (bool, Vector) VectorInterpTo(Vector current, Vector target, float deltaTime, float interpSpeed, float nearValue)
	{
		Vector val = Vector.Create();
		MathUtils.Instance.VectorInterpTo(current, target, (double)deltaTime, (double)interpSpeed, val);
		Vector val2 = Vector.Create();
		current.Subtraction(target, val2);
		if (val2.GetAbsMax() < (double)nearValue)
		{
			val.DeepCopy(target);
			return (false, val);
		}
		return (true, val);
	}

	public (bool, Rotator) RotationInterpTo(Rotator current, Rotator target, float deltaTime, float interpSpeed, float nearValue)
	{
		Rotator val = Rotator.Create();
		MathUtils.Instance.RotatorInterpTo(current, target, (double)deltaTime, (double)interpSpeed, val);
		if (current.Equals(target, nearValue))
		{
			val.DeepCopy(target);
			return (false, val);
		}
		return (true, val);
	}

	public (bool, float) RotationAxisInterpTo(float current, float target, float deltaTime, float interpSpeed, float nearValue)
	{
		float item = MathUtils.Instance.RotatorAxisInterpTo(current, target, deltaTime, interpSpeed);
		if (MathUtils.Instance.IsAngleNearEqual((double)current, (double)target, (double)nearValue))
		{
			return (false, item);
		}
		return (true, item);
	}

	public (bool, float) FloatLerp(float current, float target, float alpha, float nearValue)
	{
		float item = MathUtils.Instance.Lerp(current, target, alpha);
		if (Math.Abs(current - target) < nearValue)
		{
			return (false, target);
		}
		return (true, item);
	}

	public (bool, Vector) VectorLerp(Vector current, Vector target, float alpha, float nearValue)
	{
		Vector val = Vector.Create();
		Vector.Lerp(current, target, (double)alpha, val);
		if (current.Equals(target, (double)nearValue))
		{
			val.DeepCopy(target);
			return (false, val);
		}
		return (true, val);
	}

	public (bool, Rotator) RotationLerp(Rotator current, Rotator target, float alpha, float nearValue)
	{
		Rotator val = Rotator.Create();
		Rotator.Lerp(current, target, alpha, val);
		if (current.Equals(target, nearValue))
		{
			val.DeepCopy(target);
			return (false, val);
		}
		return (true, val);
	}

	public (bool, float) RotationAxisLerp(float current, float target, float alpha, float nearValue)
	{
		float item = Rotator.AxisLerp(current, target, alpha);
		if (MathUtils.Instance.IsAngleNearEqual((double)current, (double)target, (double)nearValue))
		{
			return (false, item);
		}
		return (true, item);
	}

	public void StopCameraModify(UAnimSequenceBase anim, int modifyInstance)
	{
		if (ModifyAnimSequence == anim && ModifyInstance == modifyInstance)
		{
			EndModify(withFadeOut: true, useFadeOutTime: true);
		}
	}

	public void ForceStopModify(bool withFadeOut)
	{
		if (IsModified)
		{
			EndModify(withFadeOut, withFadeOut);
		}
		else if (!withFadeOut && IsModifyFadeOut)
		{
			EndModifyFadeOut();
		}
	}

	public float GetTargetRotatorAdditional(ECameraRotationAxis axis)
	{
		switch (axis)
		{
		case ECameraRotationAxis.Pitch:
			if (!ModifyArmRotationPitch)
			{
				return 0f;
			}
			return ModifySettings.ArmRotationAdditionalPitchEval.GetValue(ModifyElapsedTime);
		case ECameraRotationAxis.Yaw:
			if (!ModifyArmRotationYaw)
			{
				return 0f;
			}
			return ModifySettings.ArmRotationAdditionalYawEval.GetValue(ModifyElapsedTime);
		case ECameraRotationAxis.Roll:
			if (!ModifyArmRotationRoll)
			{
				return 0f;
			}
			return ModifySettings.ArmRotationAdditionalRollEval.GetValue(ModifyElapsedTime);
		default:
			return 0f;
		}
	}

	private void PreparePitchTarget(float tempTargetArmRotatorPitch)
	{
		if (ModifySettings.IsModifiedArmRotationPitch)
		{
			if (FirstModifyArmRotationPitch)
			{
				StartTargetArmRotator.Pitch = tempTargetArmRotatorPitch;
				FirstModifyArmRotationPitch = false;
			}
			TargetArmRotatorPitch = StartTargetArmRotator.Pitch + ModifySettings.ArmRotationPitchEval.GetValue(ModifyElapsedTime);
			if (IsDebugCurveEval)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("t", ModifyElapsedTime);
				buffer[1] = ("evalValue", ModifySettings.ArmRotationPitchEval.GetValue(ModifyElapsedTime));
				buffer[2] = ("startPitch", StartTargetArmRotator.Pitch);
				buffer[3] = ("targetPitch", TargetArmRotatorPitch);
				instance.Info((ELogModule)28, (ELogAuthor)104, "[CurveEval][Rotation][Pitch]", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	private void PrepareYawTarget(float tempTargetArmRotatorYaw)
	{
		if (ModifySettings.IsModifiedArmRotationYaw)
		{
			if (FirstModifyArmRotationYaw)
			{
				StartTargetArmRotator.Yaw = tempTargetArmRotatorYaw;
				FirstModifyArmRotationYaw = false;
			}
			TargetArmRotatorYaw = StartTargetArmRotator.Yaw + ModifySettings.ArmRotationYawEval.GetValue(ModifyElapsedTime);
			if (IsDebugCurveEval)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("t", ModifyElapsedTime);
				buffer[1] = ("evalValue", ModifySettings.ArmRotationYawEval.GetValue(ModifyElapsedTime));
				buffer[2] = ("startYaw", StartTargetArmRotator.Yaw);
				buffer[3] = ("targetYaw", TargetArmRotatorYaw);
				instance.Info((ELogModule)28, (ELogAuthor)104, "[CurveEval][Rotation][Yaw]", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	private void PrepareRollTarget(float tempTargetArmRotatorRoll)
	{
		if (ModifySettings.IsModifiedArmRotationRoll)
		{
			if (FirstModifyArmRotationRoll)
			{
				StartTargetArmRotator.Roll = tempTargetArmRotatorRoll;
				FirstModifyArmRotationRoll = false;
			}
			TargetArmRotatorRoll = StartTargetArmRotator.Roll + ModifySettings.ArmRotationRollEval.GetValue(ModifyElapsedTime);
			if (IsDebugCurveEval)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("t", ModifyElapsedTime);
				buffer[1] = ("evalValue", ModifySettings.ArmRotationRollEval.GetValue(ModifyElapsedTime));
				buffer[2] = ("startRoll", StartTargetArmRotator.Roll);
				buffer[3] = ("targetRoll", TargetArmRotatorRoll);
				instance.Info((ELogModule)28, (ELogAuthor)104, "[CurveEval][Rotation][Roll]", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	public override string GetConfigMapValue(int key)
	{
		return base.GetConfigMapValue(key);
	}

	public void LockCameraModify(EModifyInternalLockReason lockType, bool isFadeOut, bool isEndFadeOut)
	{
		ModifyLockHandler.Lock(lockType);
		if (IsModified & isFadeOut)
		{
			EndModify(withFadeOut: true, useFadeOutTime: true);
		}
		if (IsModifyFadeOut & isEndFadeOut)
		{
			EndModifyFadeOut();
		}
	}

	public void UnlockCameraModify(EModifyInternalLockReason lockType)
	{
		ModifyLockHandler.Unlock(lockType);
	}

	public bool IsCameraModifyLocked()
	{
		return !ModifyLockHandler.IsUnlocked();
	}

	public override bool TryGetMember(string key, out object value)
	{
		//IL_0c81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c90: Unknown result type (might be due to invalid IL or missing references)
		switch (key)
		{
		case "ModifyArmLengthLagSpeed":
			value = ModifyArmLengthLagSpeed;
			return true;
		case "ModifyArmOffsetLagSpeed":
			value = ModifyArmOffsetLagSpeed;
			return true;
		case "ModifyCameraOffsetLagSpeed":
			value = ModifyCameraOffsetLagSpeed;
			return true;
		case "ModifyArmRotationLagSpeed":
			value = ModifyArmRotationLagSpeed;
			return true;
		case "ModifyFovLagSpeed":
			value = ModifyFovLagSpeed;
			return true;
		case "ModifyInstance":
			value = ModifyInstance;
			return true;
		case "ModifyElapsedTime":
			value = ModifyElapsedTime;
			return true;
		case "ModifyTag":
			value = ModifyTag;
			return true;
		case "ModifyDuration":
			value = ModifyDuration;
			return true;
		case "ModifyBlendInTime":
			value = ModifyBlendInTime;
			return true;
		case "ModifyBlendOutTime":
			value = ModifyBlendOutTime;
			return true;
		case "ModifyFadeOutTime":
			value = ModifyFadeOutTime;
			return true;
		case "IsBreakPreviousPlayerLocationModify":
			value = IsBreakPreviousPlayerLocationModify;
			return true;
		case "ModifyBlendInCurve":
			value = ModifyBlendInCurve;
			return true;
		case "ModifyBlendOutCurve":
			value = ModifyBlendOutCurve;
			return true;
		case "IsModifyBlendingOut":
			value = IsModifyBlendingOut;
			return true;
		case "IsModifyFadeOut":
			value = IsModifyFadeOut;
			return true;
		case "CurrentBlendState":
			value = CurrentBlendState;
			return true;
		case "ModifyFadeOutData":
			value = ModifyFadeOutData;
			return true;
		case "ModifySettings":
			value = ModifySettings;
			return true;
		case "ModifyAnimSequence":
			value = ModifyAnimSequence;
			return true;
		case "ModifyMontage":
			value = ModifyMontage;
			return true;
		case "ModifyAnimInstance":
			value = ModifyAnimInstance;
			return true;
		case "ModifyArmLength":
			value = ModifyArmLength;
			return true;
		case "ModifyArmOffset":
			value = ModifyArmOffset;
			return true;
		case "ModifyCameraOffset":
			value = ModifyCameraOffset;
			return true;
		case "ModifyArmRotation":
			value = ModifyArmRotation;
			return true;
		case "ModifyArmRotationPitch":
			value = ModifyArmRotationPitch;
			return true;
		case "ModifyArmRotationYaw":
			value = ModifyArmRotationYaw;
			return true;
		case "ModifyArmRotationRoll":
			value = ModifyArmRotationRoll;
			return true;
		case "ModifyPlayerLocation":
			value = ModifyPlayerLocation;
			return true;
		case "AnimOwner":
			value = AnimOwner;
			return true;
		case "LookAtActor":
			value = LookAtActor;
			return true;
		case "LookAtEntity":
			value = LookAtEntity;
			return true;
		case "LookAtActorSocket":
			value = LookAtActorSocket;
			return true;
		case "TargetLocation":
			value = TargetLocation;
			return true;
		case "TmpPlayerLocation":
			value = TmpPlayerLocation;
			return true;
		case "ModifyFov":
			value = ModifyFov;
			return true;
		case "ModifyLens":
			value = ModifyLens;
			return true;
		case "HasInput":
			value = HasInput;
			return true;
		case "FirstModifyArmRotationPitch":
			value = FirstModifyArmRotationPitch;
			return true;
		case "FirstModifyArmRotationYaw":
			value = FirstModifyArmRotationYaw;
			return true;
		case "FirstModifyArmRotationRoll":
			value = FirstModifyArmRotationRoll;
			return true;
		case "MaxAngleFixQuat":
			value = MaxAngleFixQuat;
			return true;
		case "TargetArmRotatorPitch":
			value = TargetArmRotatorPitch;
			return true;
		case "TargetArmRotatorYaw":
			value = TargetArmRotatorYaw;
			return true;
		case "TargetArmRotatorRoll":
			value = TargetArmRotatorRoll;
			return true;
		case "ModifyEndContext":
			value = ModifyEndContext;
			return true;
		case "TempTargetArmRotator":
			value = TempTargetArmRotator;
			return true;
		case "StartTargetArmRotator":
			value = StartTargetArmRotator;
			return true;
		case "FadeOutStartRotator":
			value = FadeOutStartRotator;
			return true;
		case "TmpTargetArmOffset":
			value = TmpTargetArmOffset;
			return true;
		case "TmpFinalRotator":
			value = TmpFinalRotator;
			return true;
		case "TmpFinalRotatorInGravity":
			value = TmpFinalRotatorInGravity;
			return true;
		case "FirstStartVirtualCamera":
			value = FirstStartVirtualCamera;
			return true;
		case "StartVirtualCamera":
			value = StartVirtualCamera;
			return true;
		case "StartAutoCameraArmLengthAddition":
			value = StartAutoCameraArmLengthAddition;
			return true;
		case "StartAutoCameraArmOffset":
			value = StartAutoCameraArmOffset;
			return true;
		case "TmpRotator":
			value = TmpRotator;
			return true;
		case "TmpRotator2":
			value = TmpRotator2;
			return true;
		case "TmpRotator3":
			value = TmpRotator3;
			return true;
		case "TmpRotator4":
			value = TmpRotator4;
			return true;
		case "TmpQuat":
			value = TmpQuat;
			return true;
		case "TmpQuat2":
			value = TmpQuat2;
			return true;
		case "TmpVector":
			value = TmpVector;
			return true;
		case "EnableDebugModifyZoomModifier":
			value = EnableDebugModifyZoomModifier;
			return true;
		case "EnableDebugFadeOutZoomModifier":
			value = EnableDebugFadeOutZoomModifier;
			return true;
		case "IsDebugCurveEval":
			value = IsDebugCurveEval;
			return true;
		case "BlendOutData":
			value = BlendOutData;
			return true;
		case "OnAllMontageInstancesEnded":
			value = OnAllMontageInstancesEnded;
			return true;
		case "OnMontageEnded":
			value = OnMontageEnded;
			return true;
		case "OnMontageStarted":
			value = OnMontageStarted;
			return true;
		case "OnLookAtEntityDead":
			value = OnLookAtEntityDead;
			return true;
		case "OnVisionMorphEnd":
			value = OnVisionMorphEnd;
			return true;
		case "OnPlayCameraLevelSequence":
			value = OnPlayCameraLevelSequence;
			return true;
		case "OnCharBeforeUseSkill":
			value = OnCharBeforeUseSkill;
			return true;
		case "IsAimingInternal":
			value = IsAimingInternal;
			return true;
		case "IsAiming":
			value = IsAiming;
			return true;
		case "ModifyLockHandler":
			value = ModifyLockHandler;
			return true;
		case "IsActivate":
			value = IsActivate;
			return true;
		case "IsModified":
			value = IsModified;
			return true;
		case "Priority":
			value = Priority;
			return true;
		default:
			return base.TryGetMember(key, out value);
		}
	}

	public override void SetMember(string key, object value)
	{
		//IL_0c82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c99: Expected Obj, but got Unknown
		//IL_0c00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0a: Expected Obj, but got Unknown
		//IL_0ba5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0baf: Expected Obj, but got Unknown
		//IL_0bb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbc: Expected Obj, but got Unknown
		//IL_0c75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfd: Expected Obj, but got Unknown
		//IL_0c0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c17: Expected Obj, but got Unknown
		switch (key)
		{
		case "ModifyArmLengthLagSpeed":
		{
			float modifyElapsedTime;
			if (value is double num45)
			{
				modifyElapsedTime = (float)num45;
			}
			else if (value is float num46)
			{
				modifyElapsedTime = num46;
			}
			else if (value is int num47)
			{
				modifyElapsedTime = num47;
			}
			else
			{
				modifyElapsedTime = ((!(value is long num48)) ? ((float)value) : ((float)num48));
			}
			ModifyArmLengthLagSpeed = modifyElapsedTime;
			break;
		}
		case "ModifyArmOffsetLagSpeed":
		{
			float modifyElapsedTime;
			if (value is double num41)
			{
				modifyElapsedTime = (float)num41;
			}
			else if (value is float num42)
			{
				modifyElapsedTime = num42;
			}
			else if (value is int num43)
			{
				modifyElapsedTime = num43;
			}
			else
			{
				modifyElapsedTime = ((!(value is long num44)) ? ((float)value) : ((float)num44));
			}
			ModifyArmOffsetLagSpeed = modifyElapsedTime;
			break;
		}
		case "ModifyCameraOffsetLagSpeed":
		{
			float modifyElapsedTime;
			if (value is double num53)
			{
				modifyElapsedTime = (float)num53;
			}
			else if (value is float num54)
			{
				modifyElapsedTime = num54;
			}
			else if (value is int num55)
			{
				modifyElapsedTime = num55;
			}
			else
			{
				modifyElapsedTime = ((!(value is long num56)) ? ((float)value) : ((float)num56));
			}
			ModifyCameraOffsetLagSpeed = modifyElapsedTime;
			break;
		}
		case "ModifyArmRotationLagSpeed":
		{
			float modifyElapsedTime;
			if (value is double num13)
			{
				modifyElapsedTime = (float)num13;
			}
			else if (value is float num14)
			{
				modifyElapsedTime = num14;
			}
			else if (value is int num15)
			{
				modifyElapsedTime = num15;
			}
			else
			{
				modifyElapsedTime = ((!(value is long num16)) ? ((float)value) : ((float)num16));
			}
			ModifyArmRotationLagSpeed = modifyElapsedTime;
			break;
		}
		case "ModifyFovLagSpeed":
		{
			float modifyElapsedTime;
			if (value is double num57)
			{
				modifyElapsedTime = (float)num57;
			}
			else if (value is float num58)
			{
				modifyElapsedTime = num58;
			}
			else if (value is int num59)
			{
				modifyElapsedTime = num59;
			}
			else
			{
				modifyElapsedTime = ((!(value is long num60)) ? ((float)value) : ((float)num60));
			}
			ModifyFovLagSpeed = modifyElapsedTime;
			break;
		}
		case "ModifyInstance":
		{
			int priority;
			if (value is double num17)
			{
				priority = (int)num17;
			}
			else if (value is float num18)
			{
				priority = (int)num18;
			}
			else if (value is int num19)
			{
				priority = num19;
			}
			else
			{
				priority = (int)((!(value is long num20)) ? ((int)value) : num20);
			}
			ModifyInstance = priority;
			break;
		}
		case "ModifyElapsedTime":
		{
			float modifyElapsedTime;
			if (value is double num5)
			{
				modifyElapsedTime = (float)num5;
			}
			else if (value is float num6)
			{
				modifyElapsedTime = num6;
			}
			else if (value is int num7)
			{
				modifyElapsedTime = num7;
			}
			else
			{
				modifyElapsedTime = ((!(value is long num8)) ? ((float)value) : ((float)num8));
			}
			ModifyElapsedTime = modifyElapsedTime;
			break;
		}
		case "ModifyTag":
			ModifyTag = (Nullable)value;
			break;
		case "ModifyDuration":
		{
			float modifyElapsedTime;
			if (value is double num21)
			{
				modifyElapsedTime = (float)num21;
			}
			else if (value is float num22)
			{
				modifyElapsedTime = num22;
			}
			else if (value is int num23)
			{
				modifyElapsedTime = num23;
			}
			else
			{
				modifyElapsedTime = ((!(value is long num24)) ? ((float)value) : ((float)num24));
			}
			ModifyDuration = modifyElapsedTime;
			break;
		}
		case "ModifyBlendInTime":
		{
			float modifyElapsedTime;
			if (value is double num61)
			{
				modifyElapsedTime = (float)num61;
			}
			else if (value is float num62)
			{
				modifyElapsedTime = num62;
			}
			else if (value is int num63)
			{
				modifyElapsedTime = num63;
			}
			else
			{
				modifyElapsedTime = ((!(value is long num64)) ? ((float)value) : ((float)num64));
			}
			ModifyBlendInTime = modifyElapsedTime;
			break;
		}
		case "ModifyBlendOutTime":
		{
			float modifyElapsedTime;
			if (value is double num9)
			{
				modifyElapsedTime = (float)num9;
			}
			else if (value is float num10)
			{
				modifyElapsedTime = num10;
			}
			else if (value is int num11)
			{
				modifyElapsedTime = num11;
			}
			else
			{
				modifyElapsedTime = ((!(value is long num12)) ? ((float)value) : ((float)num12));
			}
			ModifyBlendOutTime = modifyElapsedTime;
			break;
		}
		case "ModifyFadeOutTime":
		{
			float modifyElapsedTime;
			if (value is double num37)
			{
				modifyElapsedTime = (float)num37;
			}
			else if (value is float num38)
			{
				modifyElapsedTime = num38;
			}
			else if (value is int num39)
			{
				modifyElapsedTime = num39;
			}
			else
			{
				modifyElapsedTime = ((!(value is long num40)) ? ((float)value) : ((float)num40));
			}
			ModifyFadeOutTime = modifyElapsedTime;
			break;
		}
		case "IsBreakPreviousPlayerLocationModify":
			IsBreakPreviousPlayerLocationModify = (bool)value;
			break;
		case "ModifyBlendInCurve":
			ModifyBlendInCurve = (CurveBase)value;
			break;
		case "ModifyBlendOutCurve":
			ModifyBlendOutCurve = (CurveBase)value;
			break;
		case "IsModifyBlendingOut":
			IsModifyBlendingOut = (bool)value;
			break;
		case "IsModifyFadeOut":
			IsModifyFadeOut = (bool)value;
			break;
		case "CurrentBlendState":
			CurrentBlendState = (EBlendState)value;
			break;
		case "ModifySettings":
			ModifySettings = (CameraModify)value;
			break;
		case "ModifyAnimSequence":
			ModifyAnimSequence = (UAnimSequenceBase)value;
			break;
		case "ModifyMontage":
			ModifyMontage = (UAnimMontage)value;
			break;
		case "ModifyAnimInstance":
			ModifyAnimInstance = (UAnimInstance)value;
			break;
		case "ModifyArmLength":
			ModifyArmLength = (bool)value;
			break;
		case "ModifyArmOffset":
			ModifyArmOffset = (bool)value;
			break;
		case "ModifyCameraOffset":
			ModifyCameraOffset = (bool)value;
			break;
		case "ModifyArmRotationPitch":
			ModifyArmRotationPitch = (bool)value;
			break;
		case "ModifyArmRotationYaw":
			ModifyArmRotationYaw = (bool)value;
			break;
		case "ModifyArmRotationRoll":
			ModifyArmRotationRoll = (bool)value;
			break;
		case "ModifyPlayerLocation":
			ModifyPlayerLocation = (bool)value;
			break;
		case "AnimOwner":
			AnimOwner = (OneOf<TsBaseCharacter, TsBaseVehicle>)value;
			break;
		case "LookAtActor":
			LookAtActor = (OneOf<TsBaseCharacter, TsBaseVehicle>)value;
			break;
		case "LookAtEntity":
			LookAtEntity = (Entity)value;
			break;
		case "LookAtActorSocket":
			LookAtActorSocket = (string)value;
			break;
		case "ModifyFov":
			ModifyFov = (bool)value;
			break;
		case "ModifyLens":
			ModifyLens = (bool)value;
			break;
		case "HasInput":
			HasInput = (bool)value;
			break;
		case "FirstModifyArmRotationPitch":
			FirstModifyArmRotationPitch = (bool)value;
			break;
		case "FirstModifyArmRotationYaw":
			FirstModifyArmRotationYaw = (bool)value;
			break;
		case "FirstModifyArmRotationRoll":
			FirstModifyArmRotationRoll = (bool)value;
			break;
		case "TargetArmRotatorPitch":
		{
			float modifyElapsedTime;
			if (value is double num49)
			{
				modifyElapsedTime = (float)num49;
			}
			else if (value is float num50)
			{
				modifyElapsedTime = num50;
			}
			else if (value is int num51)
			{
				modifyElapsedTime = num51;
			}
			else
			{
				modifyElapsedTime = ((!(value is long num52)) ? ((float)value) : ((float)num52));
			}
			TargetArmRotatorPitch = modifyElapsedTime;
			break;
		}
		case "TargetArmRotatorYaw":
		{
			float modifyElapsedTime;
			if (value is double num33)
			{
				modifyElapsedTime = (float)num33;
			}
			else if (value is float num34)
			{
				modifyElapsedTime = num34;
			}
			else if (value is int num35)
			{
				modifyElapsedTime = num35;
			}
			else
			{
				modifyElapsedTime = ((!(value is long num36)) ? ((float)value) : ((float)num36));
			}
			TargetArmRotatorYaw = modifyElapsedTime;
			break;
		}
		case "TargetArmRotatorRoll":
		{
			float modifyElapsedTime;
			if (value is double num29)
			{
				modifyElapsedTime = (float)num29;
			}
			else if (value is float num30)
			{
				modifyElapsedTime = num30;
			}
			else if (value is int num31)
			{
				modifyElapsedTime = num31;
			}
			else
			{
				modifyElapsedTime = ((!(value is long num32)) ? ((float)value) : ((float)num32));
			}
			TargetArmRotatorRoll = modifyElapsedTime;
			break;
		}
		case "StartAutoCameraArmLengthAddition":
		{
			float modifyElapsedTime;
			if (value is double num25)
			{
				modifyElapsedTime = (float)num25;
			}
			else if (value is float num26)
			{
				modifyElapsedTime = num26;
			}
			else if (value is int num27)
			{
				modifyElapsedTime = num27;
			}
			else
			{
				modifyElapsedTime = ((!(value is long num28)) ? ((float)value) : ((float)num28));
			}
			StartAutoCameraArmLengthAddition = modifyElapsedTime;
			break;
		}
		case "EnableDebugModifyZoomModifier":
			EnableDebugModifyZoomModifier = (bool)value;
			break;
		case "EnableDebugFadeOutZoomModifier":
			EnableDebugFadeOutZoomModifier = (bool)value;
			break;
		case "IsDebugCurveEval":
			IsDebugCurveEval = (bool)value;
			break;
		case "IsAimingInternal":
			IsAimingInternal = (bool)value;
			break;
		case "IsAiming":
			IsAiming = (bool)value;
			break;
		case "Priority":
		{
			int priority;
			if (value is double num)
			{
				priority = (int)num;
			}
			else if (value is float num2)
			{
				priority = (int)num2;
			}
			else if (value is int num3)
			{
				priority = num3;
			}
			else
			{
				priority = (int)((!(value is long num4)) ? ((int)value) : num4);
			}
			Priority = priority;
			break;
		}
		default:
			base.SetMember(key, value);
			break;
		}
	}

	public override IEnumerable<(string, object)> MemberIter()
	{
		yield return ("ModifyArmLengthLagSpeed", ModifyArmLengthLagSpeed);
		yield return ("ModifyArmOffsetLagSpeed", ModifyArmOffsetLagSpeed);
		yield return ("ModifyCameraOffsetLagSpeed", ModifyCameraOffsetLagSpeed);
		yield return ("ModifyArmRotationLagSpeed", ModifyArmRotationLagSpeed);
		yield return ("ModifyFovLagSpeed", ModifyFovLagSpeed);
		yield return ("ModifyInstance", ModifyInstance);
		yield return ("ModifyElapsedTime", ModifyElapsedTime);
		yield return ("ModifyTag", ModifyTag);
		yield return ("ModifyDuration", ModifyDuration);
		yield return ("ModifyBlendInTime", ModifyBlendInTime);
		yield return ("ModifyBlendOutTime", ModifyBlendOutTime);
		yield return ("ModifyFadeOutTime", ModifyFadeOutTime);
		yield return ("IsBreakPreviousPlayerLocationModify", IsBreakPreviousPlayerLocationModify);
		yield return ("ModifyBlendInCurve", ModifyBlendInCurve);
		yield return ("ModifyBlendOutCurve", ModifyBlendOutCurve);
		yield return ("IsModifyBlendingOut", IsModifyBlendingOut);
		yield return ("IsModifyFadeOut", IsModifyFadeOut);
		yield return ("CurrentBlendState", CurrentBlendState);
		yield return ("ModifyFadeOutData", ModifyFadeOutData);
		yield return ("ModifySettings", ModifySettings);
		yield return ("ModifyAnimSequence", ModifyAnimSequence);
		yield return ("ModifyMontage", ModifyMontage);
		yield return ("ModifyAnimInstance", ModifyAnimInstance);
		yield return ("ModifyArmLength", ModifyArmLength);
		yield return ("ModifyArmOffset", ModifyArmOffset);
		yield return ("ModifyCameraOffset", ModifyCameraOffset);
		yield return ("ModifyArmRotation", ModifyArmRotation);
		yield return ("ModifyArmRotationPitch", ModifyArmRotationPitch);
		yield return ("ModifyArmRotationYaw", ModifyArmRotationYaw);
		yield return ("ModifyArmRotationRoll", ModifyArmRotationRoll);
		yield return ("ModifyPlayerLocation", ModifyPlayerLocation);
		yield return ("AnimOwner", AnimOwner);
		yield return ("LookAtActor", LookAtActor);
		yield return ("LookAtEntity", LookAtEntity);
		yield return ("LookAtActorSocket", LookAtActorSocket);
		yield return ("TargetLocation", TargetLocation);
		yield return ("TmpPlayerLocation", TmpPlayerLocation);
		yield return ("ModifyFov", ModifyFov);
		yield return ("ModifyLens", ModifyLens);
		yield return ("HasInput", HasInput);
		yield return ("FirstModifyArmRotationPitch", FirstModifyArmRotationPitch);
		yield return ("FirstModifyArmRotationYaw", FirstModifyArmRotationYaw);
		yield return ("FirstModifyArmRotationRoll", FirstModifyArmRotationRoll);
		yield return ("MaxAngleFixQuat", MaxAngleFixQuat);
		yield return ("TargetArmRotatorPitch", TargetArmRotatorPitch);
		yield return ("TargetArmRotatorYaw", TargetArmRotatorYaw);
		yield return ("TargetArmRotatorRoll", TargetArmRotatorRoll);
		yield return ("ModifyEndContext", ModifyEndContext);
		yield return ("TempTargetArmRotator", TempTargetArmRotator);
		yield return ("StartTargetArmRotator", StartTargetArmRotator);
		yield return ("FadeOutStartRotator", FadeOutStartRotator);
		yield return ("TmpTargetArmOffset", TmpTargetArmOffset);
		yield return ("TmpFinalRotator", TmpFinalRotator);
		yield return ("TmpFinalRotatorInGravity", TmpFinalRotatorInGravity);
		yield return ("FirstStartVirtualCamera", FirstStartVirtualCamera);
		yield return ("StartVirtualCamera", StartVirtualCamera);
		yield return ("StartAutoCameraArmLengthAddition", StartAutoCameraArmLengthAddition);
		yield return ("StartAutoCameraArmOffset", StartAutoCameraArmOffset);
		yield return ("TmpRotator", TmpRotator);
		yield return ("TmpRotator2", TmpRotator2);
		yield return ("TmpRotator3", TmpRotator3);
		yield return ("TmpRotator4", TmpRotator4);
		yield return ("TmpQuat", TmpQuat);
		yield return ("TmpQuat2", TmpQuat2);
		yield return ("TmpVector", TmpVector);
		yield return ("EnableDebugModifyZoomModifier", EnableDebugModifyZoomModifier);
		yield return ("EnableDebugFadeOutZoomModifier", EnableDebugFadeOutZoomModifier);
		yield return ("IsDebugCurveEval", IsDebugCurveEval);
		yield return ("BlendOutData", BlendOutData);
		yield return ("OnAllMontageInstancesEnded", OnAllMontageInstancesEnded);
		yield return ("OnMontageEnded", OnMontageEnded);
		yield return ("OnMontageStarted", OnMontageStarted);
		yield return ("OnLookAtEntityDead", OnLookAtEntityDead);
		yield return ("OnVisionMorphEnd", OnVisionMorphEnd);
		yield return ("OnPlayCameraLevelSequence", OnPlayCameraLevelSequence);
		yield return ("OnCharBeforeUseSkill", OnCharBeforeUseSkill);
		yield return ("IsAimingInternal", IsAimingInternal);
		yield return ("IsAiming", IsAiming);
		yield return ("ModifyLockHandler", ModifyLockHandler);
		yield return ("IsActivate", IsActivate);
		yield return ("IsModified", IsModified);
		yield return ("Priority", Priority);
		foreach (var item in base.MemberIter())
		{
			yield return item;
		}
	}
}
