using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[HasGetTypeHash]
[UnrealObjectPath("/Script/CoreUObject.AssetData")]
[UnrealStructLayout(112, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 112)]
public class FAssetData : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/CoreUObject.AssetData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ObjectPath;

	internal static int __PropertyOffset_PackageName;

	internal static int __PropertyOffset_PackagePath;

	internal static int __PropertyOffset_AssetName;

	internal static int __PropertyOffset_AssetClass;

	public unsafe FName ObjectPath
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_ObjectPath);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_ObjectPath) = value;
		}
	}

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

	public unsafe FName PackagePath
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_PackagePath);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_PackagePath) = value;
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

	public unsafe FName AssetClass
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_AssetClass);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_AssetClass) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.AssetData", ref _ScriptStructPtr);
	}

	public FAssetData()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FAssetData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FAssetData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FAssetData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FAssetData(Pointer, MemoryOwner);
	}
}
