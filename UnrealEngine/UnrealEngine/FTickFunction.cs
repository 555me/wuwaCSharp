using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.TickFunction")]
[UnrealStructLayout(40, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 40)]
public class FTickFunction : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.TickFunction";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_TickGroup;

	internal static int __PropertyOffset_EndTickGroup;

	internal static int __PropertyOffset_bTickEvenWhenPaused;

	internal static byte __PropertyMask_bTickEvenWhenPaused;

	internal static int __PropertyOffset_bCanEverTick;

	internal static byte __PropertyMask_bCanEverTick;

	internal static int __PropertyOffset_bStartWithTickEnabled;

	internal static byte __PropertyMask_bStartWithTickEnabled;

	internal static int __PropertyOffset_bAllowTickOnDedicatedServer;

	internal static byte __PropertyMask_bAllowTickOnDedicatedServer;

	internal static int __PropertyOffset_TickInterval;

	public unsafe TEnumAsByte<ETickingGroup> TickGroup
	{
		get
		{
			return *(TEnumAsByte<ETickingGroup>*)(NativePtr + __PropertyOffset_TickGroup);
		}
		set
		{
			*(TEnumAsByte<ETickingGroup>*)(NativePtr + __PropertyOffset_TickGroup) = value;
		}
	}

	public unsafe TEnumAsByte<ETickingGroup> EndTickGroup
	{
		get
		{
			return *(TEnumAsByte<ETickingGroup>*)(NativePtr + __PropertyOffset_EndTickGroup);
		}
		set
		{
			*(TEnumAsByte<ETickingGroup>*)(NativePtr + __PropertyOffset_EndTickGroup) = value;
		}
	}

	public unsafe bool bTickEvenWhenPaused
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bTickEvenWhenPaused) & __PropertyMask_bTickEvenWhenPaused) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bTickEvenWhenPaused) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bTickEvenWhenPaused) & ~__PropertyMask_bTickEvenWhenPaused) | (value ? __PropertyMask_bTickEvenWhenPaused : 0));
		}
	}

	public unsafe bool bCanEverTick
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCanEverTick) & __PropertyMask_bCanEverTick) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCanEverTick) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCanEverTick) & ~__PropertyMask_bCanEverTick) | (value ? __PropertyMask_bCanEverTick : 0));
		}
	}

	public unsafe bool bStartWithTickEnabled
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bStartWithTickEnabled) & __PropertyMask_bStartWithTickEnabled) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bStartWithTickEnabled) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bStartWithTickEnabled) & ~__PropertyMask_bStartWithTickEnabled) | (value ? __PropertyMask_bStartWithTickEnabled : 0));
		}
	}

	public unsafe bool bAllowTickOnDedicatedServer
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAllowTickOnDedicatedServer) & __PropertyMask_bAllowTickOnDedicatedServer) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAllowTickOnDedicatedServer) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAllowTickOnDedicatedServer) & ~__PropertyMask_bAllowTickOnDedicatedServer) | (value ? __PropertyMask_bAllowTickOnDedicatedServer : 0));
		}
	}

	public unsafe float TickInterval
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TickInterval);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TickInterval) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.TickFunction", ref _ScriptStructPtr);
	}

	public FTickFunction()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FTickFunction(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FTickFunction(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FTickFunction(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FTickFunction(Pointer, MemoryOwner);
	}
}
