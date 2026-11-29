using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Enum;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;

[UnrealObjectPath("/Game/Aki/Data/UiCameraAnimation/Struct/SUiCameraAnimationSettings.SUiCameraAnimationSettings")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SUiCameraAnimationSettings : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/UiCameraAnimation/Struct/SUiCameraAnimationSettings.SUiCameraAnimationSettings";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_IsEmptyState;

	internal static int __PropertyOffset_ReplaceCameraTag;

	internal static int __PropertyOffset_Description;

	internal static int __PropertyOffset_SocketName;

	internal static int __PropertyOffset_TargetType;

	internal static int __PropertyOffset_TargetActorTag;

	internal static int __PropertyOffset_LocationType;

	internal static int __PropertyOffset_Location;

	internal static int __PropertyOffset_RotationType;

	internal static int __PropertyOffset_Rotation;

	internal static int __PropertyOffset_IsTrack;

	internal static int __PropertyOffset_IsTrackWorldLocation;

	internal static int __PropertyOffset_bOverrideTrackPitch;

	internal static int __PropertyOffset_TrackPitchOverride;

	internal static int __PropertyOffset_bTargetActorAsCenter;

	internal static int __PropertyOffset_TrackLocation;

	internal static int __PropertyOffset_ArmLength;

	internal static int __PropertyOffset_ArmOffsetLocation;

	internal static int __PropertyOffset_ArmOffsetRotation;

	internal static int __PropertyOffset_IsDynamicFov;

	internal static int __PropertyOffset_DynamicBaseResolution;

	internal static int __PropertyOffset_CameraFieldOfView;

	internal static int __PropertyOffset_ArmCollisionTest;

	internal static int __PropertyOffset_FocalDistance;

	internal static int __PropertyOffset_Aperture;

	internal static int __PropertyOffset_FocalRegion;

	internal static int __PropertyOffset_PostProcessBlendWeight;

	internal static int __PropertyOffset_BlendInTime;

	internal static int __PropertyOffset_BlendInExp;

	internal static int __PropertyOffset_BlendInCameraSequence;

	internal static int __PropertyOffset_BlendInCameraSequencePlayRate;

	internal static int __PropertyOffset_bRevertBlendInCameraSequence;

	internal static int __PropertyOffset_BlendOutCameraSequence;

	internal static int __PropertyOffset_BlendOutCameraSequencePlayRate;

	internal static int __PropertyOffset_bRevertBlendOutCameraSequence;

	internal static int __PropertyOffset_BlendInFunction;

	internal static int __PropertyOffset_BlendInSequence;

	internal static int __PropertyOffset_bBlendInSequenceReverse;

	internal static int __PropertyOffset_BlendInPlayRate;

	internal static int __PropertyOffset_BlendOutTime;

	internal static int __PropertyOffset_BlendOutExp;

	internal static int __PropertyOffset_BlendOutFunction;

	internal static int __PropertyOffset_BlendOutSequence;

	internal static int __PropertyOffset_BlendOutPlayRate;

	internal static int __PropertyOffset_bBlendOutSequenceReverse;

	internal static int __PropertyOffset_bResetCameraTransform;

	public unsafe bool IsEmptyState
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsEmptyState);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsEmptyState) = value;
		}
	}

	public unsafe string ReplaceCameraTag
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ReplaceCameraTag));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ReplaceCameraTag), value);
		}
	}

	public unsafe string Description
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Description));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Description), value);
		}
	}

	public unsafe string SocketName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SocketName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SocketName), value);
		}
	}

	public unsafe TEnumAsByte<EUiCameraAnimationTargetType> TargetType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EUiCameraAnimationTargetType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetType), value);
		}
	}

	public unsafe string TargetActorTag
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetActorTag));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetActorTag), value);
		}
	}

	public unsafe TEnumAsByte<EUiCameraAnimationLocationType> LocationType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EUiCameraAnimationLocationType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocationType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocationType), value);
		}
	}

	public unsafe FVector Location
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Location));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Location), value);
		}
	}

	public unsafe TEnumAsByte<EUiCameraAnimationRotationType> RotationType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EUiCameraAnimationRotationType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotationType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotationType), value);
		}
	}

	public unsafe FRotator Rotation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Rotation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Rotation), value);
		}
	}

	public unsafe bool IsTrack
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsTrack);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsTrack) = value;
		}
	}

	public unsafe bool IsTrackWorldLocation
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsTrackWorldLocation);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsTrackWorldLocation) = value;
		}
	}

	public unsafe bool bOverrideTrackPitch
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bOverrideTrackPitch);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bOverrideTrackPitch) = value;
		}
	}

	public unsafe float TrackPitchOverride
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TrackPitchOverride);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TrackPitchOverride) = value;
		}
	}

	public unsafe bool bTargetActorAsCenter
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bTargetActorAsCenter);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bTargetActorAsCenter) = value;
		}
	}

	public unsafe FVector TrackLocation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TrackLocation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TrackLocation), value);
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

	public unsafe FVector ArmOffsetLocation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmOffsetLocation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmOffsetLocation), value);
		}
	}

	public unsafe FRotator ArmOffsetRotation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmOffsetRotation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmOffsetRotation), value);
		}
	}

	public unsafe bool IsDynamicFov
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsDynamicFov);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsDynamicFov) = value;
		}
	}

	public unsafe FIntPoint DynamicBaseResolution
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FIntPoint>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DynamicBaseResolution));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DynamicBaseResolution), value);
		}
	}

	public unsafe float CameraFieldOfView
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraFieldOfView);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraFieldOfView) = value;
		}
	}

	public unsafe bool ArmCollisionTest
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmCollisionTest);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmCollisionTest) = value;
		}
	}

	public unsafe float FocalDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FocalDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FocalDistance) = value;
		}
	}

	public unsafe float Aperture
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Aperture);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Aperture) = value;
		}
	}

	public unsafe float FocalRegion
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FocalRegion);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FocalRegion) = value;
		}
	}

	public unsafe float PostProcessBlendWeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PostProcessBlendWeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PostProcessBlendWeight) = value;
		}
	}

	public unsafe float BlendInTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInTime) = value;
		}
	}

	public unsafe float BlendInExp
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInExp);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInExp) = value;
		}
	}

	public TSoftObjectPtr<ULevelSequence> BlendInCameraSequence
	{
		get
		{
			return new TSoftObjectPtr<ULevelSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInCameraSequence, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInCameraSequence, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe float BlendInCameraSequencePlayRate
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInCameraSequencePlayRate);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInCameraSequencePlayRate) = value;
		}
	}

	public unsafe bool bRevertBlendInCameraSequence
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bRevertBlendInCameraSequence);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bRevertBlendInCameraSequence) = value;
		}
	}

	public TSoftObjectPtr<ULevelSequence> BlendOutCameraSequence
	{
		get
		{
			return new TSoftObjectPtr<ULevelSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutCameraSequence, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutCameraSequence, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe float BlendOutCameraSequencePlayRate
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutCameraSequencePlayRate);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutCameraSequencePlayRate) = value;
		}
	}

	public unsafe bool bRevertBlendOutCameraSequence
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bRevertBlendOutCameraSequence);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bRevertBlendOutCameraSequence) = value;
		}
	}

	public unsafe TEnumAsByte<EViewTargetBlendFunction> BlendInFunction
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EViewTargetBlendFunction>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInFunction));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInFunction), value);
		}
	}

	public TSoftObjectPtr<ULevelSequence> BlendInSequence
	{
		get
		{
			return new TSoftObjectPtr<ULevelSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInSequence, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInSequence, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe bool bBlendInSequenceReverse
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bBlendInSequenceReverse);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bBlendInSequenceReverse) = value;
		}
	}

	public unsafe float BlendInPlayRate
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInPlayRate);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInPlayRate) = value;
		}
	}

	public unsafe float BlendOutTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutTime) = value;
		}
	}

	public unsafe float BlendOutExp
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutExp);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutExp) = value;
		}
	}

	public unsafe TEnumAsByte<EViewTargetBlendFunction> BlendOutFunction
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EViewTargetBlendFunction>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutFunction));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutFunction), value);
		}
	}

	public TSoftObjectPtr<ULevelSequence> BlendOutSequence
	{
		get
		{
			return new TSoftObjectPtr<ULevelSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutSequence, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutSequence, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe float BlendOutPlayRate
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutPlayRate);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutPlayRate) = value;
		}
	}

	public unsafe bool bBlendOutSequenceReverse
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bBlendOutSequenceReverse);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bBlendOutSequenceReverse) = value;
		}
	}

	public unsafe bool bResetCameraTransform
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bResetCameraTransform);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bResetCameraTransform) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/UiCameraAnimation/Struct/SUiCameraAnimationSettings.SUiCameraAnimationSettings", ref _ScriptStructPtr));
	}

	public SUiCameraAnimationSettings()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SUiCameraAnimationSettings(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SUiCameraAnimationSettings(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SUiCameraAnimationSettings(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SUiCameraAnimationSettings(Pointer, MemoryOwner);
	}
}
