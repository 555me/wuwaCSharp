using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[HasGetTypeHash]
[UnrealObjectPath("/Script/CoreUObject.TopLevelAssetPath")]
[UnrealStructLayout(24, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FTopLevelAssetPath : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/CoreUObject.TopLevelAssetPath";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_PackageName;

	internal static int __PropertyOffset_AssetName;

	public unsafe FName PackageName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_PackageName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_PackageName) = value;
		}
	}

	public unsafe FName AssetName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_AssetName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_AssetName) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.TopLevelAssetPath", ref _ScriptStructPtr);
	}

	public FTopLevelAssetPath()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FTopLevelAssetPath(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FTopLevelAssetPath(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FTopLevelAssetPath(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FTopLevelAssetPath(Pointer, MemoryOwner);
	}
}
