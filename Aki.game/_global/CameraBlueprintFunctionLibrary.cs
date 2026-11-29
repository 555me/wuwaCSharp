using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using AkiClient.Game.Aki.Data.Camera.CameraDebugTool;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;
using CSharpScript.Game.Module.UiCamera;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Camera/CameraBlueprintFunctionLibrary.CameraBlueprintFunctionLibrary_C")]
public class CameraBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OnPossess_FunctionParams
	{
		[FieldOffset(0)]
		public nint pawn;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetCameraMode_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetPhotoCameraComponent_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetSequenceCameraActor_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __EnterCameraMode_FunctionParams
	{
		[FieldOffset(0)]
		public byte cameraMode;

		[FieldOffset(4)]
		public float blendTime;

		[FieldOffset(8)]
		public TEnumAsByte<EViewTargetBlendFunction> blendFunction;

		[FieldOffset(12)]
		public float blendExp;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ExitCameraMode_FunctionParams
	{
		[FieldOffset(0)]
		public byte cameraMode;

		[FieldOffset(4)]
		public float blendTime;

		[FieldOffset(8)]
		public TEnumAsByte<EViewTargetBlendFunction> blendFunction;

		[FieldOffset(12)]
		public float blendExp;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetCameraRotation_FunctionParams
	{
		[FieldOffset(0)]
		public FRotator rotator;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __IsTargetSocketLocationValid_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetTargetSocketLocation_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetFightCameraLocation_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetFightCameraRotation_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public FRotator __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetFightCameraForward_FunctionParams
	{
		[FieldOffset(0)]
		public int index;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FVector __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetFightCameraActor_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetFightCameraFollow_FunctionParams
	{
		[FieldOffset(0)]
		public bool follow;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 480)]
	protected ref struct __ApplyCameraModify_FunctionParams
	{
		[FieldOffset(0)]
		public FGameplayTag tag;

		[FieldOffset(12)]
		public float duration;

		[FieldOffset(16)]
		public float blendInTime;

		[FieldOffset(20)]
		public float blendOutTime;

		[FieldOffset(24)]
		public float breakBlendOutTime;

		[FieldOffset(32)]
		public byte cameraModifySettings;

		[FieldOffset(392)]
		public nint montage;

		[FieldOffset(400)]
		public byte blendInCurve;

		[FieldOffset(416)]
		public byte blendOutCurve;

		[FieldOffset(432)]
		public FString cameraAttachSocket;

		[FieldOffset(448)]
		public int entityId;

		[FieldOffset(452)]
		public byte cameraEffectiveClientType;

		[FieldOffset(456)]
		public byte cameraModifierConditions;

		[FieldOffset(472)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ForceStopCameraModify_FunctionParams
	{
		[FieldOffset(0)]
		public bool withFadeOut;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __ApplyCameraGuide_FunctionParams
	{
		[FieldOffset(0)]
		public FVector lookAt;

		[FieldOffset(12)]
		public float fadeInTime;

		[FieldOffset(16)]
		public float stayTime;

		[FieldOffset(20)]
		public float fadeOutTime;

		[FieldOffset(24)]
		public bool lockCameraInput;

		[FieldOffset(28)]
		public FVector endPosition;

		[FieldOffset(40)]
		public float fov;

		[FieldOffset(44)]
		public bool ignoreAdjustYaw;

		[FieldOffset(45)]
		public bool staticCamera;

		[FieldOffset(48)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ExitCameraGuide_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __EnterCameraExplore_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(4)]
		public FVector lookAt1;

		[FieldOffset(16)]
		public FVector lookAt2;

		[FieldOffset(28)]
		public float prepTime;

		[FieldOffset(32)]
		public float fadeDistance;

		[FieldOffset(36)]
		public float armLengthMin;

		[FieldOffset(40)]
		public float armLengthMax;

		[FieldOffset(48)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ExitCameraExplore_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 168)]
	protected ref struct __PlayCameraSequence_FunctionParams
	{
		[FieldOffset(0)]
		public byte 生效客户端;

		[FieldOffset(4)]
		public int entityId;

		[FieldOffset(8)]
		public byte settings;

		[FieldOffset(80)]
		public bool resetLockOnCamera;

		[FieldOffset(84)]
		public FRotator additiveRotation;

		[FieldOffset(96)]
		public FString cameraAttachSocket;

		[FieldOffset(112)]
		public FString cameraDetectSocket;

		[FieldOffset(128)]
		public FVector extraSphereLocation;

		[FieldOffset(140)]
		public float extraDetectSphereRadius;

		[FieldOffset(144)]
		public bool isShowExtraSphere;

		[FieldOffset(145)]
		public bool isIgnoreCharacterCollision;

		[FieldOffset(146)]
		public bool disableMovementInput;

		[FieldOffset(147)]
		public bool disableLookAtInput;

		[FieldOffset(148)]
		public bool disableMotionBlur;

		[FieldOffset(152)]
		public nint __WorldContext;

		[FieldOffset(160)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetWidgetCameraActor_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __SetWidgetCameraBlendParams_FunctionParams
	{
		[FieldOffset(0)]
		public float blendTime;

		[FieldOffset(4)]
		public TEnumAsByte<EViewTargetBlendFunction> blendFunction;

		[FieldOffset(8)]
		public float blendExp;

		[FieldOffset(12)]
		public bool blendLocation;

		[FieldOffset(13)]
		public bool isRelativeLocation;

		[FieldOffset(14)]
		public bool overrideLocation;

		[FieldOffset(16)]
		public FVector newLocation;

		[FieldOffset(28)]
		public bool blendRotation;

		[FieldOffset(29)]
		public bool isRelativeRotation;

		[FieldOffset(30)]
		public bool overrideRotation;

		[FieldOffset(32)]
		public FRotator newRotation;

		[FieldOffset(48)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __PlayCameraOrbital_FunctionParams
	{
		[FieldOffset(0)]
		public nint levelSequence;

		[FieldOffset(8)]
		public FVector startLocation;

		[FieldOffset(20)]
		public FVector endLocation;

		[FieldOffset(32)]
		public float blendInTime;

		[FieldOffset(36)]
		public float blendOutTime;

		[FieldOffset(40)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __StopCameraOrbital_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ResetFightCameraPitchAndArmLength_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __EnterSequenceDialogue_FunctionParams
	{
		[FieldOffset(0)]
		public nint target;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ExitSequenceDialogue_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ReloadCameraConfig_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetAimAssistMode_FunctionParams
	{
		[FieldOffset(0)]
		public byte mode;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __IsRoleOnCameraRight_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetCameraDebugToolEnabled_FunctionParams
	{
		[FieldOffset(0)]
		public bool inEnable;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SwitchCameraDebugRotatorEnabled_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SwitchCameraDebugToolDrawCameraCollision_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SwitchCameraDebugToolDrawSpringArm_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SwitchCameraDebugToolDrawFocusTargetLine_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SwitchCameraDebugToolDrawSpringArmEdgeRange_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SwitchCameraDebugToolDrawLockCameraMoveLine_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SwitchCameraDebugToolDrawSettlementCamera_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SwitchCameraDebugToolDrawCameraZone_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __GetDebugDesiredCameraProps_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetSubCameraModifications_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetControllerModifications_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 144)]
	protected ref struct __GetCamereModeInfo_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __PlaySettlementCamera_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetIsCameraTargetInScreen_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __EnterSpecialGameplayCamera_FunctionParams
	{
		[FieldOffset(0)]
		public int gameplayId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ExitSpecialGameplayCamera_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ExitSpecialGameplayCamera2_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetAimAssistModeByKey_FunctionParams
	{
		[FieldOffset(0)]
		public FString key;

		[FieldOffset(16)]
		public byte mode;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ClearAimAssistModeByKey_FunctionParams
	{
		[FieldOffset(0)]
		public FString key;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetSequenceCameraCollisionState_FunctionParams
	{
		[FieldOffset(0)]
		public bool bEnable;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetXRayState_FunctionParams
	{
		[FieldOffset(0)]
		public bool isEnable;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __EnableCameraSpecificLockTarget_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float priority;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __EnableCameraSpecificLockLocation_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble location;

		[FieldOffset(24)]
		public float priority;

		[FieldOffset(32)]
		public nint __WorldContext;

		[FieldOffset(40)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __DisableCameraSpecificLockOnTarget_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __IsCameraSpecificLockEnable_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetCameraSpecificLockEntityId_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __EnableSoftLockCamera_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __DisableSoftLockCamera_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetCameraGravityMode_FunctionParams
	{
		[FieldOffset(0)]
		public byte gravityMode;

		[FieldOffset(8)]
		public FVectorDouble gravityDirect;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetCameraGravityMode_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetCameraGravityDirect_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetCameraGravityUp_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetCameraRotationInGravity_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public FRotator __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetPlayerLocationInGravity_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetPlayerRotatorInGravity_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public FRotator __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetUiCameraDebugToolEnabled_FunctionParams
	{
		[FieldOffset(0)]
		public bool enabled;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SwitchUiCameraDtSync_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __GetDebugToolUiCameraProps_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SwitchUiCameraArmLengthSync_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __OnDebugToolUiCameraArmLengthInputChanged_FunctionParams
	{
		[FieldOffset(0)]
		public FString armLengthStr;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __InitSeparateCamera_FunctionParams
	{
		[FieldOffset(0)]
		public FString cameraName;

		[FieldOffset(16)]
		public FVector2D initLocation;

		[FieldOffset(24)]
		public FVector2D initSize;

		[FieldOffset(32)]
		public bool enableScissorOffset;

		[FieldOffset(40)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __CreateSequenceSeparateCamera_FunctionParams
	{
		[FieldOffset(0)]
		public FName cameraName;

		[FieldOffset(12)]
		public FName sequenceCameraTag;

		[FieldOffset(24)]
		public byte layout;

		[FieldOffset(44)]
		public bool enableSequencePlayerLogic;

		[FieldOffset(48)]
		public nint __WorldContext;

		[FieldOffset(56)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __UpdateSequenceSeparateCamera_FunctionParams
	{
		[FieldOffset(0)]
		public FName cameraName;

		[FieldOffset(12)]
		public byte layout;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __DestroySequenceSeparateCamera_FunctionParams
	{
		[FieldOffset(0)]
		public FName cameraName;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __UpdateSequenceMainCamera_FunctionParams
	{
		[FieldOffset(0)]
		public byte layout;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ResetSequenceMainCamera_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __BeginSequenceSeparateCameraEditorPreview_FunctionParams
	{
		[FieldOffset(0)]
		public FString ownerId;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __PrepareSequenceMainCameraEditorPreview_FunctionParams
	{
		[FieldOffset(0)]
		public FString ownerId;

		[FieldOffset(16)]
		public byte layout;

		[FieldOffset(40)]
		public nint __WorldContext;

		[FieldOffset(48)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __PrepareSequenceSeparateCameraEditorPreview_FunctionParams
	{
		[FieldOffset(0)]
		public FString ownerId;

		[FieldOffset(16)]
		public FName cameraName;

		[FieldOffset(28)]
		public byte layout;

		[FieldOffset(48)]
		public nint __WorldContext;

		[FieldOffset(56)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __EndSequenceSeparateCameraEditorPreview_FunctionParams
	{
		[FieldOffset(0)]
		public FString ownerId;

		[FieldOffset(16)]
		public bool deferCameraModelDestruction;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __FadeSeparateCamera_FunctionParams
	{
		[FieldOffset(0)]
		public FString cameraName;

		[FieldOffset(16)]
		public float fadeTime;

		[FieldOffset(20)]
		public FVector2D targetViewLocation;

		[FieldOffset(28)]
		public FVector2D targetViewSize;

		[FieldOffset(36)]
		public bool enableScissorOffset;

		[FieldOffset(40)]
		public nint curve;

		[FieldOffset(48)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetOcclusionDitherState_FunctionParams
	{
		[FieldOffset(0)]
		public bool isEnable;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	private static Vector? _cacheLookAtVector;

	private static Vector? _cacheLookAtVector1;

	private static Vector? _tmpVectorInternal;

	private static Quat? _tmpQuatInternal;

	private static Vector2D? _tmpVector2D1Internal;

	private static Vector2D? _tmpVector2D2Internal;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Camera/CameraBlueprintFunctionLibrary.CameraBlueprintFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static Vector TmpVector
	{
		get
		{
			if (_tmpVectorInternal == null)
			{
				_tmpVectorInternal = Vector.Create();
			}
			return _tmpVectorInternal;
		}
	}

	private static Quat TmpQuat
	{
		get
		{
			if (_tmpQuatInternal == null)
			{
				_tmpQuatInternal = Quat.Create(0.0, 0.0, 0.0, 1.0);
			}
			return _tmpQuatInternal;
		}
	}

	private static Vector2D TmpVector2D1
	{
		get
		{
			if (_tmpVector2D1Internal == null)
			{
				_tmpVector2D1Internal = Vector2D.Create();
			}
			return _tmpVector2D1Internal;
		}
	}

	private static Vector2D TmpVector2D2
	{
		get
		{
			if (_tmpVector2D2Internal == null)
			{
				_tmpVector2D2Internal = Vector2D.Create();
			}
			return _tmpVector2D2Internal;
		}
	}

	static CameraBlueprintFunctionLibrary()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void OnPossess(APawn pawn)
	{
		CameraController.Instance.OnPossess(pawn);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static ECustomCameraMode GetCameraMode()
	{
		return CameraController.Instance.MainModel.CameraMode.Value;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static UCameraComponent? GetPhotoCameraComponent()
	{
		ACameraActor? obj = (((CameraController.Instance.MainModel.FightCamera?.LogicComponent)?.CameraSpecialGameplayController)?.GetCurrentGameplay<PhotoCamera>())?.CameraActor;
		if (obj == null)
		{
			return null;
		}
		return obj.CameraComponent;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static ALevelSequenceActor? GetSequenceCameraActor()
	{
		return CameraController.Instance.MainModel.SequenceCamera?.GetLevelSequenceActor();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void EnterCameraMode(ECustomCameraMode cameraMode, float blendTime, TEnumAsByte<EViewTargetBlendFunction> blendFunction, float blendExp)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		TEnumAsByte<EViewTargetBlendFunction> val = blendFunction;
		if (val == TEnumAsByte<EViewTargetBlendFunction>.op_Implicit((EViewTargetBlendFunction)5))
		{
			Log.Instance.Warn((ELogModule)28, (ELogAuthor)104, "EnterCameraMode暂时不支持CurveAsset作为BlendFunction，已自动回退到Linear", default(ReadOnlySpan<(string, object)>));
			val = TEnumAsByte<EViewTargetBlendFunction>.op_Implicit((EViewTargetBlendFunction)0);
		}
		CameraController.Instance.EnterCameraMode(cameraMode, blendTime, TEnumAsByte<EViewTargetBlendFunction>.op_Implicit(val), blendExp);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ExitCameraMode(ECustomCameraMode cameraMode, float blendTime, TEnumAsByte<EViewTargetBlendFunction> blendFunction, float blendExp)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		TEnumAsByte<EViewTargetBlendFunction> val = blendFunction;
		if (val == TEnumAsByte<EViewTargetBlendFunction>.op_Implicit((EViewTargetBlendFunction)5))
		{
			Log.Instance.Warn((ELogModule)28, (ELogAuthor)104, "ExitCameraMode暂时不支持CurveAsset作为BlendFunction，已自动回退到Linear", default(ReadOnlySpan<(string, object)>));
			val = TEnumAsByte<EViewTargetBlendFunction>.op_Implicit((EViewTargetBlendFunction)0);
		}
		CameraController.Instance.ExitCameraMode(cameraMode, blendTime, TEnumAsByte<EViewTargetBlendFunction>.op_Implicit(val), blendExp);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetCameraRotation(FRotator rotator)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		CameraController.Instance.MainModel.FightCamera.LogicComponent.SetRotation(rotator);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool IsTargetSocketLocationValid()
	{
		return CameraController.Instance.MainModel.FightCamera.LogicComponent.IsTargetLocationValid;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FVectorDouble GetTargetSocketLocation()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return CameraController.Instance.MainModel.FightCamera.LogicComponent.TargetLocation.ToUeVector(false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FVectorDouble GetFightCameraLocation()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return CameraController.Instance.MainModel.FightCamera.LogicComponent.CameraLocation.ToUeVector(false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FRotator GetFightCameraRotation()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		return CameraController.Instance.MainModel.FightCamera.LogicComponent.CameraRotation.ToUeRotator();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FVector GetFightCameraForward(int index)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		return CameraController.Instance.MainModel.FightCamera.LogicComponent.CameraForward.ToUeVectorOld();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static ACameraActor? GetFightCameraActor()
	{
		if (CameraController.Instance?.MainModel == null)
		{
			return null;
		}
		return CameraController.Instance.MainModel.FightCamera.LogicComponent.CameraActor;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetFightCameraFollow(bool follow)
	{
		CameraController.Instance.MainModel.FightCamera.LogicComponent.IsFollowing = follow;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ApplyCameraModify(FGameplayTag tag, float duration, float blendInTime, float blendOutTime, float breakBlendOutTime, SCameraModifier_Settings cameraModifySettings, UAnimMontage montage, SBaseCurve blendInCurve, SBaseCurve blendOutCurve, string cameraAttachSocket, int entityId, ECameraAnsEffectiveClientType cameraEffectiveClientType, ref TArray<SCameraModifier_Condition> cameraModifierConditions)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (CameraUtility.CheckApplyCameraModifyCondition(CreatureModel.Instance.GetEntityById(entityId), cameraModifySettings, cameraEffectiveClientType, cameraModifierConditions))
		{
			CameraController.Instance.MainModel.FightCamera.LogicComponent.ApplyCameraModify(tag, duration, blendInTime, blendOutTime, cameraModifySettings, (UAnimSequenceBase?)(object)montage, breakBlendOutTime, blendInCurve, blendOutCurve, default, cameraAttachSocket);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ForceStopCameraModify(bool withFadeOut)
	{
		CameraController.Instance.MainModel.FightCamera.LogicComponent.ForceStopModify(withFadeOut);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ApplyCameraGuide(FVector lookAt, float fadeInTime, float stayTime, float fadeOutTime, bool lockCameraInput, FVector endPosition, float fov, bool ignoreAdjustYaw, bool staticCamera)
	{
		if (_cacheLookAtVector == null)
		{
			_cacheLookAtVector = Vector.Create();
		}
		if (_cacheLookAtVector1 == null)
		{
			_cacheLookAtVector1 = Vector.Create();
		}
		_cacheLookAtVector.FromUeVector(ref lookAt);
		Vector endPosition2 = null;
		if (!endPosition.IsNearlyZero(0.0001f))
		{
			_cacheLookAtVector1.FromUeVector(ref endPosition);
			endPosition2 = _cacheLookAtVector1;
		}
		CameraController.Instance.MainModel.FightCamera.LogicComponent.ApplyCameraGuide(_cacheLookAtVector, fadeInTime, stayTime, fadeOutTime, lockCameraInput, endPosition2, (fov == 0f) ? ((float?)null) : new float?(fov), ignoreAdjustYaw, staticCamera);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ExitCameraGuide()
	{
		Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraLookAt] ExitCameraGuide", default(ReadOnlySpan<(string, object)>));
		CameraController.Instance.MainModel.FightCamera.LogicComponent.ExitCameraGuide();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void EnterCameraExplore(int id, FVector lookAt1, FVector lookAt2, float prepTime, float fadeDistance, float armLengthMin, float armLengthMax)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble value = UKismetMathLibrary.Conv_VectorToVectorDouble(lookAt1);
		FVectorDouble value2 = UKismetMathLibrary.Conv_VectorToVectorDouble(lookAt2);
		CameraController.Instance.MainModel.FightCamera.LogicComponent.EnterCameraExplore(id, value, value2, prepTime, fadeDistance, armLengthMin, armLengthMax);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ExitCameraExplore(int id)
	{
		CameraController.Instance.MainModel.FightCamera.LogicComponent.ExitCameraExplore(id);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool PlayCameraSequence(ESequenceCameraAnsEffectiveClientType 生效客户端, int entityId, SSequenceCamera_Settings settings, bool resetLockOnCamera, FRotator additiveRotation, string cameraAttachSocket, string cameraDetectSocket, FVector extraSphereLocation, float extraDetectSphereRadius, bool isShowExtraSphere, bool isIgnoreCharacterCollision, bool disableMovementInput, bool disableLookAtInput, bool disableMotionBlur)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(entityId);
		if (entityById == null)
		{
			return false;
		}
		WorldEntity? entity = entityById.Entity;
		TsBaseCharacter tsBaseCharacter = ((entity == null) ? null : ((Entity)entity).GetComponent<CharacterActorComponent>()?.Actor);
		if (tsBaseCharacter == null)
		{
			return false;
		}
		if (!CameraUtility.CheckCameraSequenceCondition(tsBaseCharacter, 生效客户端))
		{
			return false;
		}
		WorldEntity? entity2 = entityById.Entity;
		Skill? skill = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseSkillComponent>() : null)?.CurrentSkill;
		int? skillEntityId = ((skill != null) ? new int?(entityId) : ((int?)null));
		long? skillId = skill?.SkillId;
		return CameraController.Instance.MainModel.SequenceCamera.PlayerComponent.PlayCameraSequence(settings, resetLockOnCamera, additiveRotation, tsBaseCharacter, StringUtils.IsEmpty(cameraAttachSocket) ? FNameUtil.EMPTY : FNameUtil.GetDynamicFName(cameraAttachSocket).Value, StringUtils.IsEmpty(cameraDetectSocket) ? FNameUtil.EMPTY : FNameUtil.GetDynamicFName(cameraDetectSocket).Value, extraSphereLocation, extraDetectSphereRadius, isShowExtraSphere, isIgnoreCharacterCollision, disableMovementInput, disableLookAtInput, disableMotionBlur, isIgnoreInitialSphereDetect: false, null, skillEntityId, skillId);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static ACameraActor? GetWidgetCameraActor()
	{
		return (ACameraActor?)(object)CameraController.Instance.MainModel.WidgetCamera.DisplayComponent.CineCamera;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetWidgetCameraBlendParams(float blendTime, TEnumAsByte<EViewTargetBlendFunction> blendFunction, float blendExp, bool blendLocation, bool isRelativeLocation, bool overrideLocation, FVector newLocation, bool blendRotation, bool isRelativeRotation, bool overrideRotation, FRotator newRotation)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble newLocation2 = UKismetMathLibrary.Conv_VectorToVectorDouble(newLocation);
		CameraController.Instance.MainModel.WidgetCamera.BlendComponent.SetBlendParams(blendTime, TEnumAsByte<EViewTargetBlendFunction>.op_Implicit(blendFunction), (byte)blendExp, blendLocation, isRelativeLocation, overrideLocation, newLocation2, blendRotation, isRelativeRotation, overrideRotation, newRotation);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void PlayCameraOrbital(ULevelSequence levelSequence, FVector startLocation, FVector endLocation, float blendInTime, float blendOutTime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		CameraController.Instance.MainModel.OrbitalCamera.PlayerComponent.PlayCameraOrbital(levelSequence, startLocation, endLocation, blendInTime, blendOutTime);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void StopCameraOrbital()
	{
		CameraController.Instance.MainModel.OrbitalCamera.PlayerComponent.StopCameraOrbital();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ResetFightCameraPitchAndArmLength()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		CameraController.Instance.MainModel.FightCamera.LogicComponent.ResetArmLengthAndRotation(Rotator.ZeroRotator);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void EnterSequenceDialogue(AActor target)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		CameraController.Instance.MainModel.FightCamera.LogicComponent.CameraDialogueController.EnterSequenceDialogue(Vector.Create((IVector)(object)target.D_K2_GetActorLocation()));
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ExitSequenceDialogue()
	{
		CameraController.Instance.MainModel.FightCamera.LogicComponent.CameraDialogueController.ExitSequenceDialogue();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ReloadCameraConfig()
	{
		CameraController.Instance.MainModel.FightCamera.LogicComponent.LoadConfig();
		CameraController.Instance.MainModel.FightCamera.LogicComponent.CameraConfigController.LoadConfig();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetAimAssistMode(EAimAssistMode mode)
	{
		CameraController.Instance.MainModel.SetAimAssistMode(mode);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool IsRoleOnCameraRight()
	{
		BaseActorComponent component = Global.BaseCharacter.GetEntityNoBlueprint().GetComponent<BaseActorComponent>();
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		logicComponent.CameraRotation.Quaternion(TmpQuat);
		TmpQuat.RotateVector(Vector.RightVectorProxy, TmpVector);
		return component.ActorLocationProxy.DotProduct(TmpVector) - logicComponent.CameraLocation.DotProduct(TmpVector) > 0.0;
	}

	[Conditional("DEBUG")]
	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetCameraDebugToolEnabled(bool inEnable)
	{
		if (CameraModel.Instance != null)
		{
			CameraController.Instance.MainModel.CameraDebugToolEnabled = inEnable;
		}
	}

	[Conditional("DEBUG")]
	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SwitchCameraDebugRotatorEnabled()
	{
		if (CameraModel.Instance != null)
		{
			CameraController.Instance.MainModel.CameraDebugToolDrawRotator = !CameraController.Instance.MainModel.CameraDebugToolDrawRotator;
		}
	}

	[Conditional("DEBUG")]
	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SwitchCameraDebugToolDrawCameraCollision()
	{
		if (CameraModel.Instance != null)
		{
			CameraController.Instance.MainModel.CameraDebugToolDrawCameraCollision = !CameraController.Instance.MainModel.CameraDebugToolDrawCameraCollision;
		}
	}

	[Conditional("DEBUG")]
	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SwitchCameraDebugToolDrawSpringArm()
	{
		if (CameraModel.Instance != null)
		{
			CameraController.Instance.MainModel.CameraDebugToolDrawSpringArm = !CameraController.Instance.MainModel.CameraDebugToolDrawSpringArm;
		}
	}

	[Conditional("DEBUG")]
	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SwitchCameraDebugToolDrawFocusTargetLine()
	{
		if (CameraModel.Instance != null)
		{
			CameraController.Instance.MainModel.CameraDebugToolDrawFocusTargetLine = !CameraController.Instance.MainModel.CameraDebugToolDrawFocusTargetLine;
		}
	}

	[Conditional("DEBUG")]
	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SwitchCameraDebugToolDrawSpringArmEdgeRange()
	{
		if (CameraModel.Instance != null)
		{
			CameraController.Instance.MainModel.CameraDebugToolDrawSpringArmEdgeRange = !CameraController.Instance.MainModel.CameraDebugToolDrawSpringArmEdgeRange;
		}
	}

	[Conditional("DEBUG")]
	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SwitchCameraDebugToolDrawLockCameraMoveLine()
	{
		if (CameraModel.Instance != null)
		{
			CameraController.Instance.MainModel.CameraDebugToolDrawLockCameraMoveLine = !CameraController.Instance.MainModel.CameraDebugToolDrawLockCameraMoveLine;
		}
	}

	[Conditional("DEBUG")]
	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SwitchCameraDebugToolDrawSettlementCamera()
	{
		if (CameraModel.Instance != null)
		{
			CameraController.Instance.MainModel.CameraDebugToolDrawSettlementCamera = !CameraController.Instance.MainModel.CameraDebugToolDrawSettlementCamera;
		}
	}

	[Conditional("DEBUG")]
	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SwitchCameraDebugToolDrawCameraZone()
	{
		if (CameraModel.Instance != null)
		{
			CameraController.Instance.MainModel.CameraDebugToolDrawCameraZone = !CameraController.Instance.MainModel.CameraDebugToolDrawCameraZone;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static TMap<string, string> GetDebugDesiredCameraProps()
	{
		return new TMap<string, string>();
	}

	public static Dictionary<string, object> GetDebugCameraPropsRaw()
	{
		return new Dictionary<string, object>();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static TArray<SCameraDebugTool_SubCameraModification> GetSubCameraModifications()
	{
		return new TArray<SCameraDebugTool_SubCameraModification>();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static TArray<SCameraDebugTool_ControllerModification> GetControllerModifications()
	{
		return new TArray<SCameraDebugTool_ControllerModification>();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static SCameraDebugTool_CameraModeInfo GetCamereModeInfo()
	{
		return new SCameraDebugTool_CameraModeInfo();
	}

	[Conditional("DEBUG")]
	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void PlaySettlementCamera()
	{
		if (CameraModel.Instance != null)
		{
			CameraController.Instance.MainModel.FightCamera?.LogicComponent?.PlaySettlementCamera((EDynamicSettlementType)0);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool GetIsCameraTargetInScreen()
	{
		FightCameraLogicComponent fightCameraLogicComponent = CameraController.Instance.MainModel.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent == null || !fightCameraLogicComponent.IsTargetLocationValid)
		{
			return false;
		}
		return fightCameraLogicComponent.CheckPositionInScreen(fightCameraLogicComponent.TargetLocation, fightCameraLogicComponent.CameraAdjustController.CheckInScreenMinX, fightCameraLogicComponent.CameraAdjustController.CheckInScreenMaxX, fightCameraLogicComponent.CameraAdjustController.CheckInScreenMinY, fightCameraLogicComponent.CameraAdjustController.CheckInScreenMaxY);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static ACameraActor? EnterSpecialGameplayCamera(int gameplayId)
	{
		return CameraController.Instance.MainModel.FightCamera?.LogicComponent?.EnterSpecialGameplayCamera(gameplayId);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ExitSpecialGameplayCamera()
	{
		CameraController.Instance.MainModel.FightCamera?.LogicComponent?.ExitSpecialGameplayCamera();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ExitSpecialGameplayCamera2()
	{
		CameraController.Instance.MainModel.FightCamera?.LogicComponent?.ExitSpecialGameplayCamera();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetAimAssistModeByKey(string key, EAimAssistMode mode)
	{
		CameraController.Instance.MainModel.SetAimAssistModeWithKey(key, mode);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ClearAimAssistModeByKey(string key)
	{
		CameraController.Instance.MainModel.ClearAimAssistModeWithKey(key);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetSequenceCameraCollisionState(bool bEnable)
	{
		CameraController.Instance.MainModel.SequenceCamera?.PlayerComponent?.SetCameraCollisionState(bEnable);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetXRayState(bool isEnable)
	{
		CameraCollision cameraCollision = CameraController.Instance.MainModel.FightCamera?.LogicComponent?.CameraCollision;
		if (cameraCollision != null)
		{
			cameraCollision.IsPlayerXRayEnable = isEnable;
			Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "CameraBlueprintFunctionLibrary SetXRayState", new ReadOnlySpan<(string, object)>(("isEnable", (object)isEnable)));
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int EnableCameraSpecificLockTarget(int entityId, float priority)
	{
		int num = CameraController.Instance.MainModel.EnableCameraSpecificLockEntity(entityId, (int)priority);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("entityId", entityId);
		buffer[1] = ("priority", priority);
		buffer[2] = ("id", num);
		instance.Info((ELogModule)28, (ELogAuthor)58, "CameraBlueprintFunctionLibrary EnableCameraSpecificLockTarget", (ReadOnlySpan<(string, object)>)buffer);
		return num;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int EnableCameraSpecificLockLocation(FVectorDouble location, float priority)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		Vector val = Vector.Create((IVector)(object)location);
		int num = CameraController.Instance.MainModel.EnableCameraSpecificLockLocation(val, (int)priority);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("location", val);
		buffer[1] = ("priority", priority);
		buffer[2] = ("id", num);
		instance.Info((ELogModule)28, (ELogAuthor)49, "CameraBlueprintFunctionLibrary EnableCameraSpecificLockLocation", (ReadOnlySpan<(string, object)>)buffer);
		return num;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void DisableCameraSpecificLockOnTarget(int id)
	{
		CameraController.Instance.MainModel.DisableCameraSpecificLockTarget(id);
		Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "CameraBlueprintFunctionLibrary DisableCameraSpecificLockOnTarget", new ReadOnlySpan<(string, object)>(("id", (object)id)));
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool IsCameraSpecificLockEnable()
	{
		return CameraController.Instance.MainModel.GetCameraSpecificLockTarget() != null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int GetCameraSpecificLockEntityId()
	{
		CameraSpecificLockTarget cameraSpecificLockTarget = CameraController.Instance.MainModel.GetCameraSpecificLockTarget();
		if (cameraSpecificLockTarget == null || cameraSpecificLockTarget.Type != ECameraSpecificLockType.Entity)
		{
			return -1;
		}
		return ((CameraSpecificLockEntity)cameraSpecificLockTarget).EntityId;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int EnableSoftLockCamera()
	{
		if (CameraController.Instance?.MainModel == null)
		{
			return -1;
		}
		int num = CameraController.Instance.MainModel.EnableSoftLock("Bp EnableSoftLockCamera1");
		Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "CameraBlueprintFunctionLibrary EnableSoftLockCamera", new ReadOnlySpan<(string, object)>(("handle", (object)num)));
		return num;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void DisableSoftLockCamera(int handle)
	{
		if (CameraController.Instance?.MainModel != null)
		{
			CameraController.Instance.MainModel.DisableSoftLock(handle, "Bp DisableSoftLockCamera");
			Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "CameraBlueprintFunctionLibrary DisableSoftLockCamera", new ReadOnlySpan<(string, object)>(("handle", (object)handle)));
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetCameraGravityMode(ECameraGravityMode gravityMode, FVectorDouble gravityDirect)
	{
		FightCameraLogicComponent fightCameraLogicComponent = CameraController.Instance.MainModel.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent != null && ((EntityComponent)fightCameraLogicComponent).Valid)
		{
			TmpVector.DeepCopy(ref gravityDirect);
			fightCameraLogicComponent.SetCameraGravityMode(gravityMode, TmpVector);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static ECameraGravityMode GetCameraGravityMode()
	{
		FightCameraLogicComponent fightCameraLogicComponent = CameraController.Instance.MainModel.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent == null || !((EntityComponent)fightCameraLogicComponent).Valid)
		{
			return ECameraGravityMode.None;
		}
		return fightCameraLogicComponent.GravityMode;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FVectorDouble GetCameraGravityDirect()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		FightCameraLogicComponent fightCameraLogicComponent = CameraController.Instance.MainModel.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent == null || !((EntityComponent)fightCameraLogicComponent).Valid)
		{
			return Vector.DownVectorDouble;
		}
		return fightCameraLogicComponent.GravityDirect.ToUeVector(false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FVectorDouble GetCameraGravityUp()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		FightCameraLogicComponent fightCameraLogicComponent = CameraController.Instance.MainModel.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent == null || !((EntityComponent)fightCameraLogicComponent).Valid)
		{
			return Vector.UpVectorDouble;
		}
		return fightCameraLogicComponent.GravityUp.ToUeVector(false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FRotator GetCameraRotationInGravity()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		FightCameraLogicComponent fightCameraLogicComponent = CameraController.Instance.MainModel.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent == null || !((EntityComponent)fightCameraLogicComponent).Valid)
		{
			return Rotator.ZeroRotator;
		}
		return fightCameraLogicComponent.CameraRotationInGravity.ToUeRotator();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FVectorDouble GetPlayerLocationInGravity()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		FightCameraLogicComponent fightCameraLogicComponent = CameraController.Instance.MainModel.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent == null || !((EntityComponent)fightCameraLogicComponent).Valid)
		{
			return Vector.ZeroVectorDouble;
		}
		return fightCameraLogicComponent.PlayerLocationInGravity.ToUeVector(false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FRotator GetPlayerRotatorInGravity()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		FightCameraLogicComponent fightCameraLogicComponent = CameraController.Instance.MainModel.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent == null || !((EntityComponent)fightCameraLogicComponent).Valid)
		{
			return Rotator.ZeroRotator;
		}
		return fightCameraLogicComponent.PlayerRotatorInGravity.ToUeRotator();
	}

	[Conditional("DEBUG")]
	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetUiCameraDebugToolEnabled(bool enabled)
	{
		if (CameraModel.Instance != null)
		{
			CameraController.Instance.MainModel.UiCameraDebugToolEnabled = enabled;
		}
	}

	[Conditional("DEBUG")]
	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SwitchUiCameraDtSync()
	{
		UiCameraDebugTool uiCameraDebugTool = UiCameraModel.Instance.UiCameraDebugTool;
		if (uiCameraDebugTool != null)
		{
			if (uiCameraDebugTool.GetDtSyncEnabled())
			{
				uiCameraDebugTool.EndDtSync();
			}
			else
			{
				uiCameraDebugTool.StartDtSync();
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static TMap<string, string> GetDebugToolUiCameraProps()
	{
		return new TMap<string, string>();
	}

	[Conditional("DEBUG")]
	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SwitchUiCameraArmLengthSync()
	{
		UiCameraDebugTool uiCameraDebugTool = UiCameraModel.Instance.UiCameraDebugTool;
		if (uiCameraDebugTool != null)
		{
			if (uiCameraDebugTool.GetArmLengthSyncEnabled())
			{
				uiCameraDebugTool.EndArmLengthSync();
			}
			else
			{
				uiCameraDebugTool.StartArmLengthSync();
			}
		}
	}

	[Conditional("DEBUG")]
	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void OnDebugToolUiCameraArmLengthInputChanged(string armLengthStr)
	{
		UiCameraDebugTool uiCameraDebugTool = UiCameraModel.Instance.UiCameraDebugTool;
		if (uiCameraDebugTool != null && uiCameraDebugTool.GetArmLengthSyncEnabled() && float.TryParse(armLengthStr, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && result > 0f)
		{
			uiCameraDebugTool.ArmLengthSync(result);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void InitSeparateCamera(string cameraName, FVector2D initLocation, FVector2D initSize, bool enableScissorOffset)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (CameraModel.Instance != null && CameraController.Instance.GetSeparateCameraModel(cameraName) != null)
		{
			TmpVector2D1.FromUeVector2D((IVector2D)(object)initLocation);
			TmpVector2D2.FromUeVector2D((IVector2D)(object)initSize);
			if (cameraName != "MainCamera")
			{
				CameraModelInstance separateCameraModel = CameraController.Instance.GetSeparateCameraModel("MainCamera");
				TmpVector2D1.X = MathUtils.Instance.Clamp(separateCameraModel.SeparateCameraLayout.CurrentViewSize.X, 0.0, 1.0);
				TmpVector2D2.X = MathUtils.Instance.Clamp(1.0 - separateCameraModel.SeparateCameraLayout.CurrentViewSize.X, 0.0, 1.0);
			}
			CameraController.Instance.InitSeparateCamera(cameraName, TmpVector2D1, TmpVector2D2, enableScissorOffset);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool CreateSequenceSeparateCamera(FName cameraName, FName sequenceCameraTag, FKuroSeparateCameraData layout, bool enableSequencePlayerLogic)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return CameraController.Instance.CreateSequenceSeparateCamera(cameraName, sequenceCameraTag, layout, enableSequencePlayerLogic);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void UpdateSequenceSeparateCamera(FName cameraName, FKuroSeparateCameraData layout)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		CameraController.Instance.UpdateSequenceSeparateCamera(cameraName, layout);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void DestroySequenceSeparateCamera(FName cameraName)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		CameraController.Instance.DestroySequenceSeparateCamera(cameraName);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void UpdateSequenceMainCamera(FKuroSeparateCameraData layout)
	{
		CameraController.Instance.UpdateSequenceMainCamera(layout);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ResetSequenceMainCamera()
	{
		CameraController.Instance.ResetSequenceMainCamera();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool BeginSequenceSeparateCameraEditorPreview(string ownerId)
	{
		return CameraController.Instance.BeginEditorPreview(ownerId);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static ACameraActor? PrepareSequenceMainCameraEditorPreview(string ownerId, FKuroSeparateCameraData layout)
	{
		return CameraController.Instance.PrepareEditorPreviewMainCamera(ownerId, layout);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static ACameraActor? PrepareSequenceSeparateCameraEditorPreview(string ownerId, FName cameraName, FKuroSeparateCameraData layout)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return CameraController.Instance.PrepareEditorPreviewSeparateCamera(ownerId, cameraName, layout);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void EndSequenceSeparateCameraEditorPreview(string ownerId, bool deferCameraModelDestruction = false)
	{
		CameraController.Instance.EndEditorPreview(ownerId, deferCameraModelDestruction);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void FadeSeparateCamera(string cameraName, float fadeTime, FVector2D targetViewLocation, FVector2D targetViewSize, bool enableScissorOffset, UCurveFloat? curve)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (CameraModel.Instance != null && CameraController.Instance.GetSeparateCameraModel(cameraName) != null)
		{
			TmpVector2D1.FromUeVector2D((IVector2D)(object)targetViewLocation);
			TmpVector2D2.FromUeVector2D((IVector2D)(object)targetViewSize);
			CameraController.Instance.FadeSeparateCamera(cameraName, fadeTime, TmpVector2D1, TmpVector2D2, enableScissorOffset, curve);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_tmpQuatInternal = null;
		_cacheLookAtVector = null;
		_cacheLookAtVector1 = null;
		_tmpVectorInternal = null;
		_tmpVector2D1Internal = null;
		_tmpVector2D2Internal = null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetOcclusionDitherState(bool isEnable)
	{
		CameraCollision cameraCollision = CameraController.Instance.MainModel.FightCamera?.LogicComponent?.CameraCollision;
		if (cameraCollision != null)
		{
			cameraCollision.IsActiveOcclusionDither = isEnable;
			Log.Instance.Info((ELogModule)28, (ELogAuthor)104, "CameraBlueprintFunctionLibrary SetOcclusionDitherState12", new ReadOnlySpan<(string, object)>(("isEnable", (object)isEnable)));
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Camera/CameraBlueprintFunctionLibrary.CameraBlueprintFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public CameraBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public CameraBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected CameraBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_OnPossess_Implementation(__OnPossess_FunctionParams* __Params)
	{
		OnPossess(BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(__Params->pawn));
	}

	protected unsafe static void __CPPCALL_GetCameraMode_Implementation(__GetCameraMode_FunctionParams* __Params)
	{
		__Params->__Result = (byte)GetCameraMode();
	}

	protected unsafe static void __CPPCALL_GetPhotoCameraComponent_Implementation(__GetPhotoCameraComponent_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		UCameraComponent? photoCameraComponent = GetPhotoCameraComponent();
		*num = ((photoCameraComponent != null) ? ((UnrealObject)photoCameraComponent).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_GetSequenceCameraActor_Implementation(__GetSequenceCameraActor_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		ALevelSequenceActor? sequenceCameraActor = GetSequenceCameraActor();
		*num = ((sequenceCameraActor != null) ? ((UnrealObject)sequenceCameraActor).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_EnterCameraMode_Implementation(__EnterCameraMode_FunctionParams* __Params)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		EnterCameraMode((ECustomCameraMode)__Params->cameraMode, __Params->blendTime, __Params->blendFunction, __Params->blendExp);
	}

	protected unsafe static void __CPPCALL_ExitCameraMode_Implementation(__ExitCameraMode_FunctionParams* __Params)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		ExitCameraMode((ECustomCameraMode)__Params->cameraMode, __Params->blendTime, __Params->blendFunction, __Params->blendExp);
	}

	protected unsafe static void __CPPCALL_SetCameraRotation_Implementation(__SetCameraRotation_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		SetCameraRotation(__Params->rotator);
	}

	protected unsafe static void __CPPCALL_IsTargetSocketLocationValid_Implementation(__IsTargetSocketLocationValid_FunctionParams* __Params)
	{
		__Params->__Result = IsTargetSocketLocationValid();
	}

	protected unsafe static void __CPPCALL_GetTargetSocketLocation_Implementation(__GetTargetSocketLocation_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetTargetSocketLocation());
	}

	protected unsafe static void __CPPCALL_GetFightCameraLocation_Implementation(__GetFightCameraLocation_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetFightCameraLocation());
	}

	protected unsafe static void __CPPCALL_GetFightCameraRotation_Implementation(__GetFightCameraRotation_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetFightCameraRotation());
	}

	protected unsafe static void __CPPCALL_GetFightCameraForward_Implementation(__GetFightCameraForward_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetFightCameraForward(__Params->index));
	}

	protected unsafe static void __CPPCALL_GetFightCameraActor_Implementation(__GetFightCameraActor_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		ACameraActor? fightCameraActor = GetFightCameraActor();
		*num = ((fightCameraActor != null) ? ((UnrealObject)fightCameraActor).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_SetFightCameraFollow_Implementation(__SetFightCameraFollow_FunctionParams* __Params)
	{
		SetFightCameraFollow(__Params->follow);
	}

	protected unsafe static void __CPPCALL_ApplyCameraModify_Implementation(__ApplyCameraModify_FunctionParams* __Params)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		SCameraModifier_Settings cameraModifySettings = new SCameraModifier_Settings((nint)(&__Params->cameraModifySettings), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UAnimMontage orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimMontage>(__Params->montage);
		SBaseCurve blendInCurve = new SBaseCurve((nint)(&__Params->blendInCurve), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		SBaseCurve blendOutCurve = new SBaseCurve((nint)(&__Params->blendOutCurve), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		string cameraAttachSocket = FString.ToString((void*)(&__Params->cameraAttachSocket));
		ECameraAnsEffectiveClientType cameraEffectiveClientType = (ECameraAnsEffectiveClientType)__Params->cameraEffectiveClientType;
		TArray<SCameraModifier_Condition> cameraModifierConditions = new TArray<SCameraModifier_Condition>((nint)(&__Params->cameraModifierConditions), true, true);
		ApplyCameraModify(__Params->tag, __Params->duration, __Params->blendInTime, __Params->blendOutTime, __Params->breakBlendOutTime, cameraModifySettings, orCreateUObjectByNativePointer, blendInCurve, blendOutCurve, cameraAttachSocket, __Params->entityId, cameraEffectiveClientType, ref cameraModifierConditions);
		if (cameraModifierConditions != null)
		{
			((UnrealProxyObject)cameraModifierConditions).CopyTo((nint)(&__Params->cameraModifierConditions), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_ForceStopCameraModify_Implementation(__ForceStopCameraModify_FunctionParams* __Params)
	{
		ForceStopCameraModify(__Params->withFadeOut);
	}

	protected unsafe static void __CPPCALL_ApplyCameraGuide_Implementation(__ApplyCameraGuide_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		ApplyCameraGuide(__Params->lookAt, __Params->fadeInTime, __Params->stayTime, __Params->fadeOutTime, __Params->lockCameraInput, __Params->endPosition, __Params->fov, __Params->ignoreAdjustYaw, __Params->staticCamera);
	}

	protected unsafe static void __CPPCALL_ExitCameraGuide_Implementation(__ExitCameraGuide_FunctionParams* __Params)
	{
		ExitCameraGuide();
	}

	protected unsafe static void __CPPCALL_EnterCameraExplore_Implementation(__EnterCameraExplore_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		EnterCameraExplore(__Params->id, __Params->lookAt1, __Params->lookAt2, __Params->prepTime, __Params->fadeDistance, __Params->armLengthMin, __Params->armLengthMax);
	}

	protected unsafe static void __CPPCALL_ExitCameraExplore_Implementation(__ExitCameraExplore_FunctionParams* __Params)
	{
		ExitCameraExplore(__Params->id);
	}

	protected unsafe static void __CPPCALL_PlayCameraSequence_Implementation(__PlayCameraSequence_FunctionParams* __Params)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		ESequenceCameraAnsEffectiveClientType 生效客户端 = (ESequenceCameraAnsEffectiveClientType)__Params->生效客户端;
		SSequenceCamera_Settings settings = new SSequenceCamera_Settings((nint)(&__Params->settings), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		string cameraAttachSocket = FString.ToString((void*)(&__Params->cameraAttachSocket));
		string cameraDetectSocket = FString.ToString((void*)(&__Params->cameraDetectSocket));
		__Params->__Result = PlayCameraSequence(生效客户端, __Params->entityId, settings, __Params->resetLockOnCamera, __Params->additiveRotation, cameraAttachSocket, cameraDetectSocket, __Params->extraSphereLocation, __Params->extraDetectSphereRadius, __Params->isShowExtraSphere, __Params->isIgnoreCharacterCollision, __Params->disableMovementInput, __Params->disableLookAtInput, __Params->disableMotionBlur);
	}

	protected unsafe static void __CPPCALL_GetWidgetCameraActor_Implementation(__GetWidgetCameraActor_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		ACameraActor? widgetCameraActor = GetWidgetCameraActor();
		*num = ((widgetCameraActor != null) ? ((UnrealObject)widgetCameraActor).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_SetWidgetCameraBlendParams_Implementation(__SetWidgetCameraBlendParams_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		SetWidgetCameraBlendParams(__Params->blendTime, __Params->blendFunction, __Params->blendExp, __Params->blendLocation, __Params->isRelativeLocation, __Params->overrideLocation, __Params->newLocation, __Params->blendRotation, __Params->isRelativeRotation, __Params->overrideRotation, __Params->newRotation);
	}

	protected unsafe static void __CPPCALL_PlayCameraOrbital_Implementation(__PlayCameraOrbital_FunctionParams* __Params)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		PlayCameraOrbital(BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevelSequence>(__Params->levelSequence), __Params->startLocation, __Params->endLocation, __Params->blendInTime, __Params->blendOutTime);
	}

	protected unsafe static void __CPPCALL_StopCameraOrbital_Implementation(__StopCameraOrbital_FunctionParams* __Params)
	{
		StopCameraOrbital();
	}

	protected unsafe static void __CPPCALL_ResetFightCameraPitchAndArmLength_Implementation(__ResetFightCameraPitchAndArmLength_FunctionParams* __Params)
	{
		ResetFightCameraPitchAndArmLength();
	}

	protected unsafe static void __CPPCALL_EnterSequenceDialogue_Implementation(__EnterSequenceDialogue_FunctionParams* __Params)
	{
		EnterSequenceDialogue(BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->target));
	}

	protected unsafe static void __CPPCALL_ExitSequenceDialogue_Implementation(__ExitSequenceDialogue_FunctionParams* __Params)
	{
		ExitSequenceDialogue();
	}

	protected unsafe static void __CPPCALL_ReloadCameraConfig_Implementation(__ReloadCameraConfig_FunctionParams* __Params)
	{
		ReloadCameraConfig();
	}

	protected unsafe static void __CPPCALL_SetAimAssistMode_Implementation(__SetAimAssistMode_FunctionParams* __Params)
	{
		SetAimAssistMode((EAimAssistMode)__Params->mode);
	}

	protected unsafe static void __CPPCALL_IsRoleOnCameraRight_Implementation(__IsRoleOnCameraRight_FunctionParams* __Params)
	{
		__Params->__Result = IsRoleOnCameraRight();
	}

	protected unsafe static void __CPPCALL_SetCameraDebugToolEnabled_Implementation(__SetCameraDebugToolEnabled_FunctionParams* __Params)
	{
	}

	protected unsafe static void __CPPCALL_SwitchCameraDebugRotatorEnabled_Implementation(__SwitchCameraDebugRotatorEnabled_FunctionParams* __Params)
	{
	}

	protected unsafe static void __CPPCALL_SwitchCameraDebugToolDrawCameraCollision_Implementation(__SwitchCameraDebugToolDrawCameraCollision_FunctionParams* __Params)
	{
	}

	protected unsafe static void __CPPCALL_SwitchCameraDebugToolDrawSpringArm_Implementation(__SwitchCameraDebugToolDrawSpringArm_FunctionParams* __Params)
	{
	}

	protected unsafe static void __CPPCALL_SwitchCameraDebugToolDrawFocusTargetLine_Implementation(__SwitchCameraDebugToolDrawFocusTargetLine_FunctionParams* __Params)
	{
	}

	protected unsafe static void __CPPCALL_SwitchCameraDebugToolDrawSpringArmEdgeRange_Implementation(__SwitchCameraDebugToolDrawSpringArmEdgeRange_FunctionParams* __Params)
	{
	}

	protected unsafe static void __CPPCALL_SwitchCameraDebugToolDrawLockCameraMoveLine_Implementation(__SwitchCameraDebugToolDrawLockCameraMoveLine_FunctionParams* __Params)
	{
	}

	protected unsafe static void __CPPCALL_SwitchCameraDebugToolDrawSettlementCamera_Implementation(__SwitchCameraDebugToolDrawSettlementCamera_FunctionParams* __Params)
	{
	}

	protected unsafe static void __CPPCALL_SwitchCameraDebugToolDrawCameraZone_Implementation(__SwitchCameraDebugToolDrawCameraZone_FunctionParams* __Params)
	{
	}

	protected unsafe static void __CPPCALL_GetDebugDesiredCameraProps_Implementation(__GetDebugDesiredCameraProps_FunctionParams* __Params)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		TMap<string, string> debugDesiredCameraProps = GetDebugDesiredCameraProps();
		if (debugDesiredCameraProps != null)
		{
			((UnrealProxyObject)debugDesiredCameraProps).CopyTo((nint)(&__Params->__Result), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_GetSubCameraModifications_Implementation(__GetSubCameraModifications_FunctionParams* __Params)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		TArray<SCameraDebugTool_SubCameraModification> subCameraModifications = GetSubCameraModifications();
		if (subCameraModifications != null)
		{
			((UnrealProxyObject)subCameraModifications).CopyTo((nint)(&__Params->__Result), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_GetControllerModifications_Implementation(__GetControllerModifications_FunctionParams* __Params)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		TArray<SCameraDebugTool_ControllerModification> controllerModifications = GetControllerModifications();
		if (controllerModifications != null)
		{
			((UnrealProxyObject)controllerModifications).CopyTo((nint)(&__Params->__Result), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_GetCamereModeInfo_Implementation(__GetCamereModeInfo_FunctionParams* __Params)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		UScriptStructStackOnlyPtr val = SCameraDebugTool_CameraModeInfo.StaticStruct();
		byte* num = &__Params->__Result;
		SCameraDebugTool_CameraModeInfo camereModeInfo = GetCamereModeInfo();
		UnrealReflectionUtils.CopyNativeStruct(val, (nint)num, (camereModeInfo != null) ? ((UnrealObject)camereModeInfo).NativePtr : 0, 1, false);
	}

	protected unsafe static void __CPPCALL_PlaySettlementCamera_Implementation(__PlaySettlementCamera_FunctionParams* __Params)
	{
	}

	protected unsafe static void __CPPCALL_GetIsCameraTargetInScreen_Implementation(__GetIsCameraTargetInScreen_FunctionParams* __Params)
	{
		__Params->__Result = GetIsCameraTargetInScreen();
	}

	protected unsafe static void __CPPCALL_EnterSpecialGameplayCamera_Implementation(__EnterSpecialGameplayCamera_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		ACameraActor? val = EnterSpecialGameplayCamera(__Params->gameplayId);
		*num = ((val != null) ? ((UnrealObject)val).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_ExitSpecialGameplayCamera_Implementation(__ExitSpecialGameplayCamera_FunctionParams* __Params)
	{
		ExitSpecialGameplayCamera();
	}

	protected unsafe static void __CPPCALL_ExitSpecialGameplayCamera2_Implementation(__ExitSpecialGameplayCamera2_FunctionParams* __Params)
	{
		ExitSpecialGameplayCamera2();
	}

	protected unsafe static void __CPPCALL_SetAimAssistModeByKey_Implementation(__SetAimAssistModeByKey_FunctionParams* __Params)
	{
		string key = FString.ToString((void*)(&__Params->key));
		EAimAssistMode mode = (EAimAssistMode)__Params->mode;
		SetAimAssistModeByKey(key, mode);
	}

	protected unsafe static void __CPPCALL_ClearAimAssistModeByKey_Implementation(__ClearAimAssistModeByKey_FunctionParams* __Params)
	{
		ClearAimAssistModeByKey(FString.ToString((void*)(&__Params->key)));
	}

	protected unsafe static void __CPPCALL_SetSequenceCameraCollisionState_Implementation(__SetSequenceCameraCollisionState_FunctionParams* __Params)
	{
		SetSequenceCameraCollisionState(__Params->bEnable);
	}

	protected unsafe static void __CPPCALL_SetXRayState_Implementation(__SetXRayState_FunctionParams* __Params)
	{
		SetXRayState(__Params->isEnable);
	}

	protected unsafe static void __CPPCALL_EnableCameraSpecificLockTarget_Implementation(__EnableCameraSpecificLockTarget_FunctionParams* __Params)
	{
		__Params->__Result = EnableCameraSpecificLockTarget(__Params->entityId, __Params->priority);
	}

	protected unsafe static void __CPPCALL_EnableCameraSpecificLockLocation_Implementation(__EnableCameraSpecificLockLocation_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		__Params->__Result = EnableCameraSpecificLockLocation(__Params->location, __Params->priority);
	}

	protected unsafe static void __CPPCALL_DisableCameraSpecificLockOnTarget_Implementation(__DisableCameraSpecificLockOnTarget_FunctionParams* __Params)
	{
		DisableCameraSpecificLockOnTarget(__Params->id);
	}

	protected unsafe static void __CPPCALL_IsCameraSpecificLockEnable_Implementation(__IsCameraSpecificLockEnable_FunctionParams* __Params)
	{
		__Params->__Result = IsCameraSpecificLockEnable();
	}

	protected unsafe static void __CPPCALL_GetCameraSpecificLockEntityId_Implementation(__GetCameraSpecificLockEntityId_FunctionParams* __Params)
	{
		__Params->__Result = GetCameraSpecificLockEntityId();
	}

	protected unsafe static void __CPPCALL_EnableSoftLockCamera_Implementation(__EnableSoftLockCamera_FunctionParams* __Params)
	{
		__Params->__Result = EnableSoftLockCamera();
	}

	protected unsafe static void __CPPCALL_DisableSoftLockCamera_Implementation(__DisableSoftLockCamera_FunctionParams* __Params)
	{
		DisableSoftLockCamera(__Params->handle);
	}

	protected unsafe static void __CPPCALL_SetCameraGravityMode_Implementation(__SetCameraGravityMode_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		SetCameraGravityMode((ECameraGravityMode)__Params->gravityMode, __Params->gravityDirect);
	}

	protected unsafe static void __CPPCALL_GetCameraGravityMode_Implementation(__GetCameraGravityMode_FunctionParams* __Params)
	{
		__Params->__Result = (byte)GetCameraGravityMode();
	}

	protected unsafe static void __CPPCALL_GetCameraGravityDirect_Implementation(__GetCameraGravityDirect_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetCameraGravityDirect());
	}

	protected unsafe static void __CPPCALL_GetCameraGravityUp_Implementation(__GetCameraGravityUp_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetCameraGravityUp());
	}

	protected unsafe static void __CPPCALL_GetCameraRotationInGravity_Implementation(__GetCameraRotationInGravity_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetCameraRotationInGravity());
	}

	protected unsafe static void __CPPCALL_GetPlayerLocationInGravity_Implementation(__GetPlayerLocationInGravity_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetPlayerLocationInGravity());
	}

	protected unsafe static void __CPPCALL_GetPlayerRotatorInGravity_Implementation(__GetPlayerRotatorInGravity_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetPlayerRotatorInGravity());
	}

	protected unsafe static void __CPPCALL_SetUiCameraDebugToolEnabled_Implementation(__SetUiCameraDebugToolEnabled_FunctionParams* __Params)
	{
	}

	protected unsafe static void __CPPCALL_SwitchUiCameraDtSync_Implementation(__SwitchUiCameraDtSync_FunctionParams* __Params)
	{
	}

	protected unsafe static void __CPPCALL_GetDebugToolUiCameraProps_Implementation(__GetDebugToolUiCameraProps_FunctionParams* __Params)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		TMap<string, string> debugToolUiCameraProps = GetDebugToolUiCameraProps();
		if (debugToolUiCameraProps != null)
		{
			((UnrealProxyObject)debugToolUiCameraProps).CopyTo((nint)(&__Params->__Result), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_SwitchUiCameraArmLengthSync_Implementation(__SwitchUiCameraArmLengthSync_FunctionParams* __Params)
	{
	}

	protected unsafe static void __CPPCALL_OnDebugToolUiCameraArmLengthInputChanged_Implementation(__OnDebugToolUiCameraArmLengthInputChanged_FunctionParams* __Params)
	{
		FString.ToString((void*)(&__Params->armLengthStr));
	}

	protected unsafe static void __CPPCALL_InitSeparateCamera_Implementation(__InitSeparateCamera_FunctionParams* __Params)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		InitSeparateCamera(FString.ToString((void*)(&__Params->cameraName)), __Params->initLocation, __Params->initSize, __Params->enableScissorOffset);
	}

	protected unsafe static void __CPPCALL_CreateSequenceSeparateCamera_Implementation(__CreateSequenceSeparateCamera_FunctionParams* __Params)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		FKuroSeparateCameraData layout = new FKuroSeparateCameraData((nint)(&__Params->layout), true, true);
		__Params->__Result = CreateSequenceSeparateCamera(__Params->cameraName, __Params->sequenceCameraTag, layout, __Params->enableSequencePlayerLogic);
	}

	protected unsafe static void __CPPCALL_UpdateSequenceSeparateCamera_Implementation(__UpdateSequenceSeparateCamera_FunctionParams* __Params)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		FKuroSeparateCameraData layout = new FKuroSeparateCameraData((nint)(&__Params->layout), true, true);
		UpdateSequenceSeparateCamera(__Params->cameraName, layout);
	}

	protected unsafe static void __CPPCALL_DestroySequenceSeparateCamera_Implementation(__DestroySequenceSeparateCamera_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		DestroySequenceSeparateCamera(__Params->cameraName);
	}

	protected unsafe static void __CPPCALL_UpdateSequenceMainCamera_Implementation(__UpdateSequenceMainCamera_FunctionParams* __Params)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		UpdateSequenceMainCamera(new FKuroSeparateCameraData((nint)(&__Params->layout), true, true));
	}

	protected unsafe static void __CPPCALL_ResetSequenceMainCamera_Implementation(__ResetSequenceMainCamera_FunctionParams* __Params)
	{
		ResetSequenceMainCamera();
	}

	protected unsafe static void __CPPCALL_BeginSequenceSeparateCameraEditorPreview_Implementation(__BeginSequenceSeparateCameraEditorPreview_FunctionParams* __Params)
	{
		string ownerId = FString.ToString((void*)(&__Params->ownerId));
		__Params->__Result = BeginSequenceSeparateCameraEditorPreview(ownerId);
	}

	protected unsafe static void __CPPCALL_PrepareSequenceMainCameraEditorPreview_Implementation(__PrepareSequenceMainCameraEditorPreview_FunctionParams* __Params)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		string ownerId = FString.ToString((void*)(&__Params->ownerId));
		FKuroSeparateCameraData layout = new FKuroSeparateCameraData((nint)(&__Params->layout), true, true);
		nint* num = &__Params->__Result;
		ACameraActor? val = PrepareSequenceMainCameraEditorPreview(ownerId, layout);
		*num = ((val != null) ? ((UnrealObject)val).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_PrepareSequenceSeparateCameraEditorPreview_Implementation(__PrepareSequenceSeparateCameraEditorPreview_FunctionParams* __Params)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		string ownerId = FString.ToString((void*)(&__Params->ownerId));
		FKuroSeparateCameraData layout = new FKuroSeparateCameraData((nint)(&__Params->layout), true, true);
		nint* num = &__Params->__Result;
		ACameraActor? val = PrepareSequenceSeparateCameraEditorPreview(ownerId, __Params->cameraName, layout);
		*num = ((val != null) ? ((UnrealObject)val).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_EndSequenceSeparateCameraEditorPreview_Implementation(__EndSequenceSeparateCameraEditorPreview_FunctionParams* __Params)
	{
		EndSequenceSeparateCameraEditorPreview(FString.ToString((void*)(&__Params->ownerId)), __Params->deferCameraModelDestruction);
	}

	protected unsafe static void __CPPCALL_FadeSeparateCamera_Implementation(__FadeSeparateCamera_FunctionParams* __Params)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		FadeSeparateCamera(FString.ToString((void*)(&__Params->cameraName)), curve: BuiltinUtils.GetOrCreateUObjectByNativePointer<UCurveFloat>(__Params->curve), fadeTime: __Params->fadeTime, targetViewLocation: __Params->targetViewLocation, targetViewSize: __Params->targetViewSize, enableScissorOffset: __Params->enableScissorOffset);
	}

	protected unsafe static void __CPPCALL_SetOcclusionDitherState_Implementation(__SetOcclusionDitherState_FunctionParams* __Params)
	{
		SetOcclusionDitherState(__Params->isEnable);
	}
}
