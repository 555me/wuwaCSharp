using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AssetRegistry.AssetRegistryDependencyOptions")]
[UnrealStructLayout(5, 1, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 5)]
public class FAssetRegistryDependencyOptions : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/AssetRegistry.AssetRegistryDependencyOptions";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bIncludeSoftPackageReferences;

	internal static int __PropertyOffset_bIncludeHardPackageReferences;

	internal static int __PropertyOffset_bIncludeSearchableNames;

	internal static int __PropertyOffset_bIncludeSoftManagementReferences;

	internal static int __PropertyOffset_bIncludeHardManagementReferences;

	public unsafe bool bIncludeSoftPackageReferences
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIncludeSoftPackageReferences);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIncludeSoftPackageReferences) = value;
		}
	}

	public unsafe bool bIncludeHardPackageReferences
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIncludeHardPackageReferences);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIncludeHardPackageReferences) = value;
		}
	}

	public unsafe bool bIncludeSearchableNames
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIncludeSearchableNames);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIncludeSearchableNames) = value;
		}
	}

	public unsafe bool bIncludeSoftManagementReferences
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIncludeSoftManagementReferences);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIncludeSoftManagementReferences) = value;
		}
	}

	public unsafe bool bIncludeHardManagementReferences
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIncludeHardManagementReferences);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIncludeHardManagementReferences) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/AssetRegistry.AssetRegistryDependencyOptions", ref _ScriptStructPtr);
	}

	public FAssetRegistryDependencyOptions()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FAssetRegistryDependencyOptions(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FAssetRegistryDependencyOptions(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FAssetRegistryDependencyOptions(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FAssetRegistryDependencyOptions(Pointer, MemoryOwner);
	}
}
