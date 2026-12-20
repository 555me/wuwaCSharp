using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMovement.KuroDebugMovementComponent")]
[UnrealStructLayout(2256, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2256)]
public class UKuroDebugMovementComponent : UPrimitiveComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroMovement.KuroDebugMovementComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DrawDebugCount;

	internal static int __PropertyOffset_bShowLog;

	internal static byte __PropertyMask_bShowLog;

	internal static int __PropertyOffset_bRecording;

	internal static byte __PropertyMask_bRecording;

	internal static int __PropertyOffset_bHasPersistentRecord;

	internal static byte __PropertyMask_bHasPersistentRecord;

	public unsafe int DrawDebugCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_DrawDebugCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_DrawDebugCount) = value;
		}
	}

	public unsafe bool bShowLog
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bShowLog) & __PropertyMask_bShowLog) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bShowLog) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bShowLog) & ~__PropertyMask_bShowLog) | (value ? __PropertyMask_bShowLog : 0));
		}
	}

	public unsafe bool bRecording
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRecording) & __PropertyMask_bRecording) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRecording) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRecording) & ~__PropertyMask_bRecording) | (value ? __PropertyMask_bRecording : 0));
		}
	}

	public unsafe bool bHasPersistentRecord
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHasPersistentRecord) & __PropertyMask_bHasPersistentRecord) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHasPersistentRecord) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHasPersistentRecord) & ~__PropertyMask_bHasPersistentRecord) | (value ? __PropertyMask_bHasPersistentRecord : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroDebugMovementComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroDebugMovementComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UnResigter()
	{
		__UnResigter_Internal(NativePtr);
	}

	public void SetDebug(bool bDebug, bool bDetial)
	{
		__SetDebug_Internal(NativePtr, bDebug, bDetial);
	}

	public void Resigter()
	{
		__Resigter_Internal(NativePtr);
	}

	public unsafe void RecordModifyInfo(string Context, FVector CustomVector, EKDMRecordType Type = EKDMRecordType.KDM_ALL)
	{
		FString Context2 = FString.AllocTemp(Context);
		__RecordModifyInfo_Internal(NativePtr, in Context2, CustomVector, Type);
		FString.NativeDestruct(&Context2);
	}

	public int GetRecordFrames()
	{
		return __GetRecordFrames_Internal(NativePtr);
	}

	public int GetMaxRecordFrameCount()
	{
		return __GetMaxRecordFrameCount_Internal(NativePtr);
	}

	public unsafe string GetFrameCountInfo()
	{
		return FString.ToStringAndDeleteNativePtr(__GetFrameCountInfo_Internal(NativePtr));
	}

	public int GetCurrentFrameIndex()
	{
		return __GetCurrentFrameIndex_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnResigter_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDebug_Internal(nint @this, bool bDebug, bool bDetial);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Resigter_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RecordModifyInfo_Internal(nint @this, in FString Context, FVector CustomVector, TEnumAsByte<EKDMRecordType> Type);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetRecordFrames_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetMaxRecordFrameCount_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetFrameCountInfo_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetCurrentFrameIndex_Internal(nint @this);

	static UKuroDebugMovementComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroMovement.KuroDebugMovementComponent");
	}

	protected UKuroDebugMovementComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
