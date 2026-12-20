using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/RawInput.RegisteredDeviceInfo")]
[UnrealStructLayout(32, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 32)]
public class FRegisteredDeviceInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/RawInput.RegisteredDeviceInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Handle;

	internal static int __PropertyOffset_VendorID;

	internal static int __PropertyOffset_ProductID;

	internal static int __PropertyOffset_DeviceName;

	public unsafe int Handle
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Handle);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Handle) = value;
		}
	}

	public unsafe int VendorID
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_VendorID);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_VendorID) = value;
		}
	}

	public unsafe int ProductID
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ProductID);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ProductID) = value;
		}
	}

	public unsafe string DeviceName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_DeviceName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_DeviceName), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/RawInput.RegisteredDeviceInfo", ref _ScriptStructPtr);
	}

	public FRegisteredDeviceInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FRegisteredDeviceInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FRegisteredDeviceInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FRegisteredDeviceInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FRegisteredDeviceInfo(Pointer, MemoryOwner);
	}
}
