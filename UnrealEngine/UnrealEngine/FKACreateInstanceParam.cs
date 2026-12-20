using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KRDataAnalyticsPlugin.KACreateInstanceParam")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 144)]
public class FKACreateInstanceParam : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KRDataAnalyticsPlugin.KACreateInstanceParam";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Index;

	internal static int __PropertyOffset_ServerUrl;

	internal static int __PropertyOffset_AppId;

	internal static int __PropertyOffset_DistinctId;

	internal static int __PropertyOffset_AccountId;

	internal static int __PropertyOffset_LogDisplayName;

	internal static int __PropertyOffset_SaveDBPath;

	internal static int __PropertyOffset_MaxNumInBatch;

	internal static int __PropertyOffset_Mode;

	internal static int __PropertyOffset_SaveMode;

	internal static int __PropertyOffset_FlushTimeInterval;

	internal static int __PropertyOffset_bUseUtf8;

	internal static byte __PropertyMask_bUseUtf8;

	internal static int __PropertyOffset_bLogInitEnable;

	internal static byte __PropertyMask_bLogInitEnable;

	internal static int __PropertyOffset_bImmediateSave;

	internal static byte __PropertyMask_bImmediateSave;

	internal static int __PropertyOffset_bRuntimeInstance;

	internal static byte __PropertyMask_bRuntimeInstance;

	internal static int __PropertyOffset_ExitWaitTime;

	internal static int __PropertyOffset_MaxPendingLog;

	internal static int __PropertyOffset_SendHttpTimeout;

	internal static int __PropertyOffset_bExitFlush;

	internal static byte __PropertyMask_bExitFlush;

	internal static int __PropertyOffset_CalibrateIntervalTime;

	internal static int __PropertyOffset_bCalibratedStopTimer;

	internal static byte __PropertyMask_bCalibratedStopTimer;

	internal static int __PropertyOffset_bEnableCompressPlusOneLen;

	public unsafe int Index
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Index);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Index) = value;
		}
	}

	public unsafe string ServerUrl
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_ServerUrl));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_ServerUrl), value);
		}
	}

	public unsafe string AppId
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_AppId));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_AppId), value);
		}
	}

	public unsafe string DistinctId
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_DistinctId));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_DistinctId), value);
		}
	}

	public unsafe string AccountId
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_AccountId));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_AccountId), value);
		}
	}

	public unsafe string LogDisplayName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_LogDisplayName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_LogDisplayName), value);
		}
	}

	public unsafe string SaveDBPath
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_SaveDBPath));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_SaveDBPath), value);
		}
	}

	public unsafe int MaxNumInBatch
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxNumInBatch);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxNumInBatch) = value;
		}
	}

	public unsafe KAMode Mode
	{
		get
		{
			return *(KAMode*)(NativePtr + __PropertyOffset_Mode);
		}
		set
		{
			*(KAMode*)(NativePtr + __PropertyOffset_Mode) = value;
		}
	}

	public unsafe EKASaveMode SaveMode
	{
		get
		{
			return *(EKASaveMode*)(NativePtr + __PropertyOffset_SaveMode);
		}
		set
		{
			*(EKASaveMode*)(NativePtr + __PropertyOffset_SaveMode) = value;
		}
	}

	public unsafe float FlushTimeInterval
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FlushTimeInterval);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FlushTimeInterval) = value;
		}
	}

	public unsafe bool bUseUtf8
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseUtf8) & __PropertyMask_bUseUtf8) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseUtf8) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseUtf8) & ~__PropertyMask_bUseUtf8) | (value ? __PropertyMask_bUseUtf8 : 0));
		}
	}

	public unsafe bool bLogInitEnable
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bLogInitEnable) & __PropertyMask_bLogInitEnable) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bLogInitEnable) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bLogInitEnable) & ~__PropertyMask_bLogInitEnable) | (value ? __PropertyMask_bLogInitEnable : 0));
		}
	}

	public unsafe bool bImmediateSave
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bImmediateSave) & __PropertyMask_bImmediateSave) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bImmediateSave) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bImmediateSave) & ~__PropertyMask_bImmediateSave) | (value ? __PropertyMask_bImmediateSave : 0));
		}
	}

	public unsafe bool bRuntimeInstance
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRuntimeInstance) & __PropertyMask_bRuntimeInstance) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRuntimeInstance) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRuntimeInstance) & ~__PropertyMask_bRuntimeInstance) | (value ? __PropertyMask_bRuntimeInstance : 0));
		}
	}

	public unsafe float ExitWaitTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ExitWaitTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ExitWaitTime) = value;
		}
	}

	public unsafe int MaxPendingLog
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxPendingLog);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxPendingLog) = value;
		}
	}

	public unsafe float SendHttpTimeout
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SendHttpTimeout);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SendHttpTimeout) = value;
		}
	}

	public unsafe bool bExitFlush
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bExitFlush) & __PropertyMask_bExitFlush) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bExitFlush) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bExitFlush) & ~__PropertyMask_bExitFlush) | (value ? __PropertyMask_bExitFlush : 0));
		}
	}

	public unsafe float CalibrateIntervalTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CalibrateIntervalTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CalibrateIntervalTime) = value;
		}
	}

	public unsafe bool bCalibratedStopTimer
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCalibratedStopTimer) & __PropertyMask_bCalibratedStopTimer) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCalibratedStopTimer) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCalibratedStopTimer) & ~__PropertyMask_bCalibratedStopTimer) | (value ? __PropertyMask_bCalibratedStopTimer : 0));
		}
	}

	public unsafe bool bEnableCompressPlusOneLen
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableCompressPlusOneLen);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableCompressPlusOneLen) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KRDataAnalyticsPlugin.KACreateInstanceParam", ref _ScriptStructPtr);
	}

	public FKACreateInstanceParam()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKACreateInstanceParam(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKACreateInstanceParam(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKACreateInstanceParam(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKACreateInstanceParam(Pointer, MemoryOwner);
	}
}
