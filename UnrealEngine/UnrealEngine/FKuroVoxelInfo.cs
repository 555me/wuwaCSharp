using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroVoxelRuntime.KuroVoxelInfo")]
[UnrealStructLayout(2, 1, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 2)]
public class FKuroVoxelInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroVoxelRuntime.KuroVoxelInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_MtlID;

	internal static int __PropertyOffset_EnvType;

	public unsafe byte MtlID
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_MtlID);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_MtlID) = value;
		}
	}

	public unsafe byte EnvType
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_EnvType);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_EnvType) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroVoxelRuntime.KuroVoxelInfo", ref _ScriptStructPtr);
	}

	public FKuroVoxelInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroVoxelInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroVoxelInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroVoxelInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroVoxelInfo(Pointer, MemoryOwner);
	}
}
