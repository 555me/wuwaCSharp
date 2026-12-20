using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/SCameraModifier_Settings.SCameraModifier_Settings")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCameraModifier_Settings : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/Camera/SCameraModifier_Settings.SCameraModifier_Settings";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Priority;

	internal static int __PropertyOffset_IsModifiedArmLength;

	internal static int __PropertyOffset_ArmLength;

	internal static int __PropertyOffset_ArmLengthAdditional;

	internal static int __PropertyOffset_IsModifiedArmRotation;

	internal static int __PropertyOffset_IsModifiedArmRotationRoll;

	internal static int __PropertyOffset_IsModifiedArmRotationPitch;

	internal static int __PropertyOffset_IsModifiedArmRotationYaw;

	internal static int __PropertyOffset_ArmRotationType;

	internal static int __PropertyOffset_ArmRotation;

	internal static int __PropertyOffset_ArmRotationCurve;

	internal static int __PropertyOffset_ArmRotationAdditionalType;

	internal static int __PropertyOffset_ArmRotationAdditional;

	internal static int __PropertyOffset_ArmRotationAdditionalCurve;

	internal static int __PropertyOffset_IsModifiedCameraOffset;

	internal static int __PropertyOffset_IsModifiedCameraOffsetX;

	internal static int __PropertyOffset_IsModifiedCameraOffsetY;

	internal static int __PropertyOffset_IsModifiedCameraOffsetZ;

	internal static int __PropertyOffset_CameraOffsetType;

	internal static int __PropertyOffset_CameraOffset;

	internal static int __PropertyOffset_CameraOffsetCurve;

	internal static int __PropertyOffset_CameraOffsetAdditionalType;

	internal static int __PropertyOffset_CameraOffsetAdditional;

	internal static int __PropertyOffset_CameraOffsetAdditionalCurve;

	internal static int __PropertyOffset_IsModifiedCameraFov;

	internal static int __PropertyOffset_StopModifyOnMontageEnd;

	internal static int __PropertyOffset_CameraFov;

	internal static int __PropertyOffset_OverrideCameraInput;

	internal static int __PropertyOffset_ResetFinalArmRotation;

	internal static int __PropertyOffset_IsResetFinalArmRotationToSpecificPitch;

	internal static int __PropertyOffset_ResetFinalArmRotationToSpecificPitch;

	internal static int __PropertyOffset_IsResetFinalArmRotationToSpecificYaw;

	internal static int __PropertyOffset_ResetFinalArmRotationToSpecificYaw;

	internal static int __PropertyOffset_ResetFinalArmLength;

	internal static int __PropertyOffset_IsResetFinalArmLengthToSpecificValue;

	internal static int __PropertyOffset_ResetFinalArmLengthToSpecificValue;

	internal static int __PropertyOffset_IsResetFinalArmLengthToDynamicValue;

	internal static int __PropertyOffset_ResetFinalArmLengthToDynamicValue;

	private TArray<SCameraModifier_Settings_ArmLengthDynamicValue>? _ResetFinalArmLengthToDynamicValue;

	internal static int __PropertyOffset_IsLockInput;

	internal static int __PropertyOffset_IsLerpArmLocation;

	internal static int __PropertyOffset_IsSwitchModifier;

	internal static int __PropertyOffset_IsAiControlModifier;

	internal static int __PropertyOffset_IsForcePlayModify;

	internal static int __PropertyOffset_StopModifyOnZoomInput;

	internal static int __PropertyOffset_ModifySettingsAdditional;

	private SCameraModifier_SettingsAdditional? _ModifySettingsAdditional;

	public unsafe int Priority
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Priority);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Priority) = value;
		}
	}

	public unsafe bool IsModifiedArmLength
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsModifiedArmLength);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsModifiedArmLength) = value;
		}
	}

	public unsafe float ArmLength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmLength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmLength) = value;
		}
	}

	public unsafe float ArmLengthAdditional
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmLengthAdditional);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmLengthAdditional) = value;
		}
	}

	public unsafe bool IsModifiedArmRotation
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsModifiedArmRotation);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsModifiedArmRotation) = value;
		}
	}

	public unsafe bool IsModifiedArmRotationRoll
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsModifiedArmRotationRoll);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsModifiedArmRotationRoll) = value;
		}
	}

	public unsafe bool IsModifiedArmRotationPitch
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsModifiedArmRotationPitch);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsModifiedArmRotationPitch) = value;
		}
	}

	public unsafe bool IsModifiedArmRotationYaw
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsModifiedArmRotationYaw);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsModifiedArmRotationYaw) = value;
		}
	}

	public unsafe TEnumAsByte<ECameraModifyParamType> ArmRotationType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECameraModifyParamType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmRotationType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmRotationType), value);
		}
	}

	public unsafe FRotator ArmRotation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmRotation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmRotation), value);
		}
	}

	public unsafe UCurveVector? ArmRotationCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveVector>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmRotationCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmRotationCurve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe TEnumAsByte<ECameraModifyParamType> ArmRotationAdditionalType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECameraModifyParamType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmRotationAdditionalType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmRotationAdditionalType), value);
		}
	}

	public unsafe FRotator ArmRotationAdditional
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmRotationAdditional));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmRotationAdditional), value);
		}
	}

	public unsafe UCurveVector? ArmRotationAdditionalCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveVector>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmRotationAdditionalCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmRotationAdditionalCurve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool IsModifiedCameraOffset
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsModifiedCameraOffset);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsModifiedCameraOffset) = value;
		}
	}

	public unsafe bool IsModifiedCameraOffsetX
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsModifiedCameraOffsetX);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsModifiedCameraOffsetX) = value;
		}
	}

	public unsafe bool IsModifiedCameraOffsetY
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsModifiedCameraOffsetY);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsModifiedCameraOffsetY) = value;
		}
	}

	public unsafe bool IsModifiedCameraOffsetZ
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsModifiedCameraOffsetZ);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsModifiedCameraOffsetZ) = value;
		}
	}

	public unsafe TEnumAsByte<ECameraModifyParamType> CameraOffsetType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECameraModifyParamType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraOffsetType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraOffsetType), value);
		}
	}

	public unsafe FVector CameraOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraOffset), value);
		}
	}

	public unsafe UCurveVector? CameraOffsetCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveVector>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraOffsetCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraOffsetCurve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe TEnumAsByte<ECameraModifyParamType> CameraOffsetAdditionalType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECameraModifyParamType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraOffsetAdditionalType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraOffsetAdditionalType), value);
		}
	}

	public unsafe FVector CameraOffsetAdditional
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraOffsetAdditional));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraOffsetAdditional), value);
		}
	}

	public unsafe UCurveVector? CameraOffsetAdditionalCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveVector>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraOffsetAdditionalCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraOffsetAdditionalCurve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool IsModifiedCameraFov
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsModifiedCameraFov);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsModifiedCameraFov) = value;
		}
	}

	public unsafe bool StopModifyOnMontageEnd
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_StopModifyOnMontageEnd);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_StopModifyOnMontageEnd) = value;
		}
	}

	public unsafe float CameraFov
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraFov);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraFov) = value;
		}
	}

	public unsafe bool OverrideCameraInput
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideCameraInput);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideCameraInput) = value;
		}
	}

	public unsafe bool ResetFinalArmRotation
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResetFinalArmRotation);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResetFinalArmRotation) = value;
		}
	}

	public unsafe bool IsResetFinalArmRotationToSpecificPitch
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsResetFinalArmRotationToSpecificPitch);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsResetFinalArmRotationToSpecificPitch) = value;
		}
	}

	public unsafe float ResetFinalArmRotationToSpecificPitch
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResetFinalArmRotationToSpecificPitch);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResetFinalArmRotationToSpecificPitch) = value;
		}
	}

	public unsafe bool IsResetFinalArmRotationToSpecificYaw
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsResetFinalArmRotationToSpecificYaw);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsResetFinalArmRotationToSpecificYaw) = value;
		}
	}

	public unsafe float ResetFinalArmRotationToSpecificYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResetFinalArmRotationToSpecificYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResetFinalArmRotationToSpecificYaw) = value;
		}
	}

	public unsafe bool ResetFinalArmLength
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResetFinalArmLength);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResetFinalArmLength) = value;
		}
	}

	public unsafe bool IsResetFinalArmLengthToSpecificValue
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsResetFinalArmLengthToSpecificValue);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsResetFinalArmLengthToSpecificValue) = value;
		}
	}

	public unsafe float ResetFinalArmLengthToSpecificValue
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResetFinalArmLengthToSpecificValue);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResetFinalArmLengthToSpecificValue) = value;
		}
	}

	public unsafe bool IsResetFinalArmLengthToDynamicValue
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsResetFinalArmLengthToDynamicValue);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsResetFinalArmLengthToDynamicValue) = value;
		}
	}

	public TArray<SCameraModifier_Settings_ArmLengthDynamicValue> ResetFinalArmLengthToDynamicValue
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResetFinalArmLengthToDynamicValue ?? (_ResetFinalArmLengthToDynamicValue = new TArray<SCameraModifier_Settings_ArmLengthDynamicValue>(((UnrealObject)this).NativePtr + __PropertyOffset_ResetFinalArmLengthToDynamicValue, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SCameraModifier_Settings_ArmLengthDynamicValue>(ResetFinalArmLengthToDynamicValue, value);
		}
	}

	public unsafe bool IsLockInput
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsLockInput);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsLockInput) = value;
		}
	}

	public unsafe bool IsLerpArmLocation
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsLerpArmLocation);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsLerpArmLocation) = value;
		}
	}

	public unsafe bool IsSwitchModifier
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsSwitchModifier);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsSwitchModifier) = value;
		}
	}

	public unsafe bool IsAiControlModifier
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAiControlModifier);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAiControlModifier) = value;
		}
	}

	public unsafe bool IsForcePlayModify
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsForcePlayModify);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsForcePlayModify) = value;
		}
	}

	public unsafe bool StopModifyOnZoomInput
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_StopModifyOnZoomInput);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_StopModifyOnZoomInput) = value;
		}
	}

	public SCameraModifier_SettingsAdditional ModifySettingsAdditional
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ModifySettingsAdditional ?? (_ModifySettingsAdditional = new SCameraModifier_SettingsAdditional(((UnrealObject)this).NativePtr + __PropertyOffset_ModifySettingsAdditional, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCameraModifier_SettingsAdditional.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ModifySettingsAdditional, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/Camera/SCameraModifier_Settings.SCameraModifier_Settings", ref _ScriptStructPtr));
	}

	public SCameraModifier_Settings()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCameraModifier_Settings(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCameraModifier_Settings(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCameraModifier_Settings(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCameraModifier_Settings(Pointer, MemoryOwner);
	}
}
