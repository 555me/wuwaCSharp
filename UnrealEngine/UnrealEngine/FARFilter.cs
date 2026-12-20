#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.ARFilter")]
[UnrealStructLayout(240, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 240)]
public class FARFilter : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/CoreUObject.ARFilter";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_PackageNames;

	private TArray<FName>? _PackageNames;

	internal static int __PropertyOffset_PackagePaths;

	private TArray<FName>? _PackagePaths;

	internal static int __PropertyOffset_ObjectPaths;

	private TArray<FName>? _ObjectPaths;

	internal static int __PropertyOffset_ClassNames;

	private TArray<FName>? _ClassNames;

	internal static int __PropertyOffset_RecursiveClassesExclusionSet;

	private TSet<FName>? _RecursiveClassesExclusionSet;

	internal static int __PropertyOffset_bRecursivePaths;

	internal static int __PropertyOffset_bRecursiveClasses;

	internal static int __PropertyOffset_bIncludeOnlyOnDiskAssets;

	public TArray<FName> PackageNames
	{
		get
		{
			FastCheckIsValid();
			return _PackageNames ?? (_PackageNames = new TArray<FName>(NativePtr + __PropertyOffset_PackageNames, MemoryOwner ?? this));
		}
		set
		{
			PackageNames.CopyAssign(value);
		}
	}

	public TArray<FName> PackagePaths
	{
		get
		{
			FastCheckIsValid();
			return _PackagePaths ?? (_PackagePaths = new TArray<FName>(NativePtr + __PropertyOffset_PackagePaths, MemoryOwner ?? this));
		}
		set
		{
			PackagePaths.CopyAssign(value);
		}
	}

	public TArray<FName> ObjectPaths
	{
		get
		{
			FastCheckIsValid();
			return _ObjectPaths ?? (_ObjectPaths = new TArray<FName>(NativePtr + __PropertyOffset_ObjectPaths, MemoryOwner ?? this));
		}
		set
		{
			ObjectPaths.CopyAssign(value);
		}
	}

	public TArray<FName> ClassNames
	{
		get
		{
			FastCheckIsValid();
			return _ClassNames ?? (_ClassNames = new TArray<FName>(NativePtr + __PropertyOffset_ClassNames, MemoryOwner ?? this));
		}
		set
		{
			ClassNames.CopyAssign(value);
		}
	}

	public TSet<FName> RecursiveClassesExclusionSet
	{
		get
		{
			FastCheckIsValid();
			return _RecursiveClassesExclusionSet ?? (_RecursiveClassesExclusionSet = new TSet<FName>(NativePtr + __PropertyOffset_RecursiveClassesExclusionSet, MemoryOwner ?? this));
		}
		set
		{
			RecursiveClassesExclusionSet.CopyAssign(value);
		}
	}

	public unsafe bool bRecursivePaths
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRecursivePaths);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRecursivePaths) = value;
		}
	}

	public unsafe bool bRecursiveClasses
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRecursiveClasses);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRecursiveClasses) = value;
		}
	}

	public unsafe bool bIncludeOnlyOnDiskAssets
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIncludeOnlyOnDiskAssets);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIncludeOnlyOnDiskAssets) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.ARFilter", ref _ScriptStructPtr);
	}

	public FARFilter()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FARFilter(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FARFilter(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FARFilter(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FARFilter(Pointer, MemoryOwner);
	}
}
