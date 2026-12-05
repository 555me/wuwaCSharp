#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.HighLevelMemTrackerSubSystem")]
[UnrealStructLayout(216, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 216)]
public class UHighLevelMemTrackerSubSystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.HighLevelMemTrackerSubSystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CheckCellNum;

	internal static int __PropertyOffset_StepSizeX;

	internal static int __PropertyOffset_StepSizeY;

	internal static int __PropertyOffset_StepSizeZ;

	internal static int __PropertyOffset_StreamingSourceActor;

	internal static int __PropertyOffset_ProcessMemoryThresholds;

	internal static int __PropertyOffset_OneCellMemoryThresholds;

	internal static int __PropertyOffset_CellLoadingThresholds;

	internal static int __PropertyOffset_ActorMemoryThresholds;

	internal static int __PropertyOffset_SequenceThresholds;

	internal static int __PropertyOffset_RunMapTickCallBack;

	private FKuroRunMapTickDelegate? _RunMapTickCallBack;

	public unsafe int CheckCellNum
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CheckCellNum);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CheckCellNum) = value;
		}
	}

	public unsafe float StepSizeX
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StepSizeX);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StepSizeX) = value;
		}
	}

	public unsafe float StepSizeY
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StepSizeY);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StepSizeY) = value;
		}
	}

	public unsafe float StepSizeZ
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StepSizeZ);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StepSizeZ) = value;
		}
	}

	public unsafe AActor? StreamingSourceActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_StreamingSourceActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_StreamingSourceActor), value);
		}
	}

	public unsafe int ProcessMemoryThresholds
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ProcessMemoryThresholds);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ProcessMemoryThresholds) = value;
		}
	}

	public unsafe int OneCellMemoryThresholds
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_OneCellMemoryThresholds);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_OneCellMemoryThresholds) = value;
		}
	}

	public unsafe int CellLoadingThresholds
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CellLoadingThresholds);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CellLoadingThresholds) = value;
		}
	}

	public unsafe int ActorMemoryThresholds
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ActorMemoryThresholds);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ActorMemoryThresholds) = value;
		}
	}

	public unsafe int SequenceThresholds
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SequenceThresholds);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SequenceThresholds) = value;
		}
	}

	public FKuroRunMapTickDelegate RunMapTickCallBack
	{
		get
		{
			FastCheckIsValid();
			return _RunMapTickCallBack ?? (_RunMapTickCallBack = new FKuroRunMapTickDelegate(NativePtr + __PropertyOffset_RunMapTickCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_RunMapTickCallBack, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UHighLevelMemTrackerSubSystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UHighLevelMemTrackerSubSystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetOpenFlag(bool bFlag)
	{
		__SetOpenFlag_Internal(NativePtr, bFlag);
	}

	public bool IsRunFinish()
	{
		return __IsRunFinish_Internal(NativePtr);
	}

	public static UHighLevelMemTrackerSubSystem? GetSubSystem()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UHighLevelMemTrackerSubSystem>(__GetSubSystem_Internal());
	}

	public void CheckMemory()
	{
		__CheckMemory_Internal(NativePtr);
	}

	public bool CalculateMapBounds()
	{
		return __CalculateMapBounds_Internal(NativePtr);
	}

	public bool AutoRunMap(AActor? Actor)
	{
		return __AutoRunMap_Internal(NativePtr, Actor?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOpenFlag_Internal(nint @this, bool bFlag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsRunFinish_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSubSystem_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CheckMemory_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CalculateMapBounds_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __AutoRunMap_Internal(nint @this, nint Actor);

	static UHighLevelMemTrackerSubSystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.HighLevelMemTrackerSubSystem");
	}

	protected UHighLevelMemTrackerSubSystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
