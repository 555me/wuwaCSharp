using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Camera.PhotoCamera.Struct;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/Camera/PhotoCamera/Struct/SPhotoCameraCommonConfig.SPhotoCameraCommonConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SPhotoCameraCommonConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Camera/PhotoCamera/Struct/SPhotoCameraCommonConfig.SPhotoCameraCommonConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_CenterLocationSocketName;

	internal static int __PropertyOffset_InitCenterOffset;

	internal static int __PropertyOffset_InitPosition;

	internal static int __PropertyOffset_InitRotation;

	internal static int __PropertyOffset_InitFov;

	internal static int __PropertyOffset_FovRange;

	internal static int __PropertyOffset_ZoomSpeed;

	internal static int __PropertyOffset_PitchRange;

	internal static int __PropertyOffset_YawRange;

	internal static int __PropertyOffset_RollRange;

	internal static int __PropertyOffset_PitchRotateSpeed;

	internal static int __PropertyOffset_YawRotateSpeed;

	internal static int __PropertyOffset_RollRotateSpeed;

	internal static int __PropertyOffset_OpenCameraAdaptive;

	internal static int __PropertyOffset_AdaptiveMoveSpeed;

	internal static int __PropertyOffset_CenterRollRange;

	internal static int __PropertyOffset_IsInheritPrevModeCamera;

	internal static int __PropertyOffset_InheritCameraLocalOffset;

	internal static int __PropertyOffset_InitFocusDistance;

	internal static int __PropertyOffset_InitAperture;

	public unsafe string CenterLocationSocketName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CenterLocationSocketName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CenterLocationSocketName), value);
		}
	}

	public unsafe FVector InitCenterOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitCenterOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitCenterOffset), value);
		}
	}

	public unsafe FVector InitPosition
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitPosition));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitPosition), value);
		}
	}

	public unsafe FVector InitRotation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitRotation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitRotation), value);
		}
	}

	public unsafe float InitFov
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitFov);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitFov) = value;
		}
	}

	public unsafe FVector2D FovRange
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FovRange));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FovRange), value);
		}
	}

	public unsafe float ZoomSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ZoomSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ZoomSpeed) = value;
		}
	}

	public unsafe FVector2D PitchRange
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PitchRange));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PitchRange), value);
		}
	}

	public unsafe FVector2D YawRange
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_YawRange));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_YawRange), value);
		}
	}

	public unsafe FVector2D RollRange
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RollRange));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RollRange), value);
		}
	}

	public unsafe float PitchRotateSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PitchRotateSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PitchRotateSpeed) = value;
		}
	}

	public unsafe float YawRotateSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_YawRotateSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_YawRotateSpeed) = value;
		}
	}

	public unsafe float RollRotateSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RollRotateSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RollRotateSpeed) = value;
		}
	}

	public unsafe bool OpenCameraAdaptive
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OpenCameraAdaptive);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OpenCameraAdaptive) = value;
		}
	}

	public unsafe float AdaptiveMoveSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AdaptiveMoveSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AdaptiveMoveSpeed) = value;
		}
	}

	public unsafe FVector2D CenterRollRange
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CenterRollRange));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CenterRollRange), value);
		}
	}

	public unsafe bool IsInheritPrevModeCamera
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsInheritPrevModeCamera);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsInheritPrevModeCamera) = value;
		}
	}

	public unsafe FVector InheritCameraLocalOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InheritCameraLocalOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InheritCameraLocalOffset), value);
		}
	}

	public unsafe float InitFocusDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitFocusDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitFocusDistance) = value;
		}
	}

	public unsafe float InitAperture
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitAperture);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitAperture) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Camera/PhotoCamera/Struct/SPhotoCameraCommonConfig.SPhotoCameraCommonConfig", ref _ScriptStructPtr));
	}

	public SPhotoCameraCommonConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SPhotoCameraCommonConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SPhotoCameraCommonConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SPhotoCameraCommonConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SPhotoCameraCommonConfig(Pointer, MemoryOwner);
	}
}
