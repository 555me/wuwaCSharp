using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[HasGetTypeHash]
[UnrealObjectPath("/Script/CoreUObject.SoftClassPath")]
[UnrealStructLayout(32, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 32)]
public class FSoftClassPath : FSoftObjectPath, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.SoftClassPath";

	private static nint _ScriptStructPtr;

	public FSoftClassPath(UClassStackOnlyPtr Class)
	{
		AssetPathName = Class.GetPathName();
	}

	public FSoftClassPath(UClassStackOnlyPtr Class, string SubPath)
	{
		AssetPathName = Class.GetPathName();
		SubPathString = SubPath;
	}

	public FSoftClassPath(FName InAssetPathName, string SubPath)
	{
		AssetPathName = InAssetPathName;
		SubPathString = SubPath;
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.SoftClassPath", ref _ScriptStructPtr);
	}

	public FSoftClassPath()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSoftClassPath(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSoftClassPath(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSoftClassPath(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSoftClassPath(Pointer, MemoryOwner);
	}
}
