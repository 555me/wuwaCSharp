using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSDK.BasicInfo")]
[UnrealStructLayout(72, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 72)]
public class FBasicInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroSDK.BasicInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_DeviceId;

	internal static int __PropertyOffset_Platform;

	internal static int __PropertyOffset_ModelName;

	internal static int __PropertyOffset_CPUModelName;

	internal static int __PropertyOffset_bIsValid;

	public unsafe string DeviceId
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_DeviceId));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_DeviceId), value);
		}
	}

	public unsafe string Platform
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Platform));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Platform), value);
		}
	}

	public unsafe string ModelName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_ModelName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_ModelName), value);
		}
	}

	public unsafe string CPUModelName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_CPUModelName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_CPUModelName), value);
		}
	}

	public unsafe bool bIsValid
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsValid);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsValid) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroSDK.BasicInfo", ref _ScriptStructPtr);
	}

	public FBasicInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FBasicInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FBasicInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FBasicInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FBasicInfo(Pointer, MemoryOwner);
	}
}
