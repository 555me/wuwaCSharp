using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Camera.PhotoCamera.Struct;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/Camera/PhotoCamera/Struct/SPhotoCameraMorphDeltaConfig.SPhotoCameraMorphDeltaConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SPhotoCameraMorphDeltaConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Camera/PhotoCamera/Struct/SPhotoCameraMorphDeltaConfig.SPhotoCameraMorphDeltaConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_CenterLocationSocketNameOverride;

	internal static int __PropertyOffset_InitCenterOffsetDelta;

	internal static int __PropertyOffset_InitPositionDelta;

	internal static int __PropertyOffset_InitRotationDelta;

	internal static int __PropertyOffset_InitFocusDistanceDelta;

	internal static int __PropertyOffset_InitApertureDelta;

	internal static int __PropertyOffset_ForwardAndBackDistanceRangeDelta;

	internal static int __PropertyOffset_LeftAndRightDistanceRangeDelta;

	internal static int __PropertyOffset_UpAndDownDistanceRangeDelta;

	public unsafe string CenterLocationSocketNameOverride
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CenterLocationSocketNameOverride));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CenterLocationSocketNameOverride), value);
		}
	}

	public unsafe FVector InitCenterOffsetDelta
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitCenterOffsetDelta));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitCenterOffsetDelta), value);
		}
	}

	public unsafe FVector InitPositionDelta
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitPositionDelta));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitPositionDelta), value);
		}
	}

	public unsafe FVector InitRotationDelta
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitRotationDelta));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitRotationDelta), value);
		}
	}

	public unsafe float InitFocusDistanceDelta
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitFocusDistanceDelta);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitFocusDistanceDelta) = value;
		}
	}

	public unsafe float InitApertureDelta
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitApertureDelta);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitApertureDelta) = value;
		}
	}

	public unsafe FVector2D ForwardAndBackDistanceRangeDelta
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForwardAndBackDistanceRangeDelta));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForwardAndBackDistanceRangeDelta), value);
		}
	}

	public unsafe FVector2D LeftAndRightDistanceRangeDelta
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeftAndRightDistanceRangeDelta));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeftAndRightDistanceRangeDelta), value);
		}
	}

	public unsafe FVector2D UpAndDownDistanceRangeDelta
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpAndDownDistanceRangeDelta));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpAndDownDistanceRangeDelta), value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Camera/PhotoCamera/Struct/SPhotoCameraMorphDeltaConfig.SPhotoCameraMorphDeltaConfig", ref _ScriptStructPtr));
	}

	public SPhotoCameraMorphDeltaConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SPhotoCameraMorphDeltaConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SPhotoCameraMorphDeltaConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SPhotoCameraMorphDeltaConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SPhotoCameraMorphDeltaConfig(Pointer, MemoryOwner);
	}
}
