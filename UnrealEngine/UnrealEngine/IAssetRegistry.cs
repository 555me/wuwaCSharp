using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AssetRegistry.AssetRegistry")]
public interface IAssetRegistry : IUnrealNativeInterface, IUnrealInterface, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 256)]
	protected ref struct __UseFilterToExcludeAssets_FunctionParams
	{
		[FieldOffset(0)]
		public byte AssetDataList;

		[FieldOffset(16)]
		public byte Filter;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SearchAllAssets_FunctionParams
	{
		[FieldOffset(0)]
		public bool bSynchronousSearch;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ScanPathsSynchronous_FunctionParams
	{
		[FieldOffset(0)]
		public byte InPaths;

		[FieldOffset(16)]
		public bool bForceRescan;

		[FieldOffset(17)]
		public bool bIgnoreBlackListScanFilters;

		[FieldOffset(18)]
		public bool bUseParallelScan;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ScanModifiedAssetFiles_FunctionParams
	{
		[FieldOffset(0)]
		public byte InFilePaths;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ScanFilesSynchronous_FunctionParams
	{
		[FieldOffset(0)]
		public byte InFilePaths;

		[FieldOffset(16)]
		public bool bForceRescan;
	}

	[StructLayout(LayoutKind.Explicit, Size = 256)]
	protected ref struct __RunAssetsThroughFilter_FunctionParams
	{
		[FieldOffset(0)]
		public byte AssetDataList;

		[FieldOffset(16)]
		public byte Filter;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __PrioritizeSearchPath_FunctionParams
	{
		[FieldOffset(0)]
		public FString PathToPrioritize;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __K2_GetReferencers_FunctionParams
	{
		[FieldOffset(0)]
		public FName PackageName;

		[FieldOffset(12)]
		public byte ReferenceOptions;

		[FieldOffset(24)]
		public byte OutReferencers;

		[FieldOffset(40)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __K2_GetDependencies_FunctionParams
	{
		[FieldOffset(0)]
		public FName PackageName;

		[FieldOffset(12)]
		public byte DependencyOptions;

		[FieldOffset(24)]
		public byte OutDependencies;

		[FieldOffset(40)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __IsPathsForceScanned_FunctionParams
	{
		[FieldOffset(0)]
		public byte InPaths;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __IsPathForceScanned_FunctionParams
	{
		[FieldOffset(0)]
		public FString InPath;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsLoadingAssets_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __IsAssetPathLoaded_FunctionParams
	{
		[FieldOffset(0)]
		public FString Path;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __HasAssets_FunctionParams
	{
		[FieldOffset(0)]
		public FName PackagePath;

		[FieldOffset(12)]
		public bool bRecursive;

		[FieldOffset(13)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetSubPaths_FunctionParams
	{
		[FieldOffset(0)]
		public FString InBasePath;

		[FieldOffset(16)]
		public byte OutPathList;

		[FieldOffset(32)]
		public bool bInRecurse;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetAssetsByPath_FunctionParams
	{
		[FieldOffset(0)]
		public FName PackagePath;

		[FieldOffset(16)]
		public byte OutAssetData;

		[FieldOffset(32)]
		public bool bRecursive;

		[FieldOffset(33)]
		public bool bIncludeOnlyOnDiskAssets;

		[FieldOffset(34)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetAssetsByPackageName_FunctionParams
	{
		[FieldOffset(0)]
		public FName PackageName;

		[FieldOffset(16)]
		public byte OutAssetData;

		[FieldOffset(32)]
		public bool bIncludeOnlyOnDiskAssets;

		[FieldOffset(33)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetAssetsByClass_FunctionParams
	{
		[FieldOffset(0)]
		public FName ClassName;

		[FieldOffset(16)]
		public byte OutAssetData;

		[FieldOffset(32)]
		public bool bSearchSubClasses;

		[FieldOffset(33)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 264)]
	protected ref struct __GetAssets_FunctionParams
	{
		[FieldOffset(0)]
		public byte Filter;

		[FieldOffset(240)]
		public byte OutAssetData;

		[FieldOffset(256)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 128)]
	protected ref struct __GetAssetByObjectPath_FunctionParams
	{
		[FieldOffset(0)]
		public FName ObjectPath;

		[FieldOffset(12)]
		public bool bIncludeOnlyOnDiskAssets;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetAllCachedPaths_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutPathList;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetAllAssets_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutAssetData;

		[FieldOffset(16)]
		public bool bIncludeOnlyOnDiskAssets;

		[FieldOffset(17)]
		public bool __Result;
	}

	const string __ObjectPath = "/Script/AssetRegistry.AssetRegistry";

	int InterfaceOffset();

	[SkipLocalsInit]
	unsafe void WaitForCompletion()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, IAssetRegistry_ReflectionImplementationFields.__WaitForCompletion_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	unsafe void UseFilterToExcludeAssets(ref TArray<FAssetData>? AssetDataList, in FARFilter? Filter)
	{
		__UseFilterToExcludeAssets_FunctionParams* ptr = (__UseFilterToExcludeAssets_FunctionParams*)(((long)stackalloc byte[271] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IAssetRegistry_ReflectionImplementationFields.__UseFilterToExcludeAssets_NativeFunctionPtr, ptr);
		TArray<FAssetData>? obj = AssetDataList;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->AssetDataList));
		}
		if (Filter != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FARFilter.StaticStruct(), (nint)(&ptr->Filter), Filter.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, IAssetRegistry_ReflectionImplementationFields.__UseFilterToExcludeAssets_NativeFunctionPtr, ptr);
		AssetDataList?.MoveAssign((nint)(&ptr->AssetDataList));
		UnrealReflectionUtils.DestroyStruct(IAssetRegistry_ReflectionImplementationFields.__UseFilterToExcludeAssets_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	unsafe void SearchAllAssets(bool bSynchronousSearch)
	{
		__SearchAllAssets_FunctionParams* ptr = (__SearchAllAssets_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IAssetRegistry_ReflectionImplementationFields.__SearchAllAssets_NativeFunctionPtr, ptr);
		ptr->bSynchronousSearch = bSynchronousSearch;
		UnrealReflectionUtils.CallUFunction(NativePtr, IAssetRegistry_ReflectionImplementationFields.__SearchAllAssets_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	unsafe void ScanPathsSynchronous(in TArray<string>? InPaths, bool bForceRescan = false, bool bIgnoreBlackListScanFilters = false, bool bUseParallelScan = false)
	{
		__ScanPathsSynchronous_FunctionParams* ptr = (__ScanPathsSynchronous_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IAssetRegistry_ReflectionImplementationFields.__ScanPathsSynchronous_NativeFunctionPtr, ptr);
		TArray<string>? obj = InPaths;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InPaths));
		}
		ptr->bForceRescan = bForceRescan;
		ptr->bIgnoreBlackListScanFilters = bIgnoreBlackListScanFilters;
		ptr->bUseParallelScan = bUseParallelScan;
		UnrealReflectionUtils.CallUFunction(NativePtr, IAssetRegistry_ReflectionImplementationFields.__ScanPathsSynchronous_NativeFunctionPtr, ptr);
		InPaths?.MoveAssign((nint)(&ptr->InPaths));
		UnrealReflectionUtils.DestroyStruct(IAssetRegistry_ReflectionImplementationFields.__ScanPathsSynchronous_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	unsafe void ScanModifiedAssetFiles(in TArray<string>? InFilePaths)
	{
		__ScanModifiedAssetFiles_FunctionParams* ptr = (__ScanModifiedAssetFiles_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IAssetRegistry_ReflectionImplementationFields.__ScanModifiedAssetFiles_NativeFunctionPtr, ptr);
		TArray<string>? obj = InFilePaths;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InFilePaths));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, IAssetRegistry_ReflectionImplementationFields.__ScanModifiedAssetFiles_NativeFunctionPtr, ptr);
		InFilePaths?.MoveAssign((nint)(&ptr->InFilePaths));
		UnrealReflectionUtils.DestroyStruct(IAssetRegistry_ReflectionImplementationFields.__ScanModifiedAssetFiles_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	unsafe void ScanFilesSynchronous(in TArray<string>? InFilePaths, bool bForceRescan = false)
	{
		__ScanFilesSynchronous_FunctionParams* ptr = (__ScanFilesSynchronous_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IAssetRegistry_ReflectionImplementationFields.__ScanFilesSynchronous_NativeFunctionPtr, ptr);
		TArray<string>? obj = InFilePaths;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InFilePaths));
		}
		ptr->bForceRescan = bForceRescan;
		UnrealReflectionUtils.CallUFunction(NativePtr, IAssetRegistry_ReflectionImplementationFields.__ScanFilesSynchronous_NativeFunctionPtr, ptr);
		InFilePaths?.MoveAssign((nint)(&ptr->InFilePaths));
		UnrealReflectionUtils.DestroyStruct(IAssetRegistry_ReflectionImplementationFields.__ScanFilesSynchronous_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	unsafe void RunAssetsThroughFilter(ref TArray<FAssetData>? AssetDataList, in FARFilter? Filter)
	{
		__RunAssetsThroughFilter_FunctionParams* ptr = (__RunAssetsThroughFilter_FunctionParams*)(((long)stackalloc byte[271] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IAssetRegistry_ReflectionImplementationFields.__RunAssetsThroughFilter_NativeFunctionPtr, ptr);
		TArray<FAssetData>? obj = AssetDataList;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->AssetDataList));
		}
		if (Filter != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FARFilter.StaticStruct(), (nint)(&ptr->Filter), Filter.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, IAssetRegistry_ReflectionImplementationFields.__RunAssetsThroughFilter_NativeFunctionPtr, ptr);
		AssetDataList?.MoveAssign((nint)(&ptr->AssetDataList));
		UnrealReflectionUtils.DestroyStruct(IAssetRegistry_ReflectionImplementationFields.__RunAssetsThroughFilter_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	unsafe void PrioritizeSearchPath(string PathToPrioritize)
	{
		__PrioritizeSearchPath_FunctionParams* ptr = (__PrioritizeSearchPath_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IAssetRegistry_ReflectionImplementationFields.__PrioritizeSearchPath_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->PathToPrioritize, PathToPrioritize);
		UnrealReflectionUtils.CallUFunction(NativePtr, IAssetRegistry_ReflectionImplementationFields.__PrioritizeSearchPath_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(IAssetRegistry_ReflectionImplementationFields.__PrioritizeSearchPath_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	unsafe bool K2_GetReferencers(FName PackageName, in FAssetRegistryDependencyOptions? ReferenceOptions, ref TArray<FName>? OutReferencers)
	{
		__K2_GetReferencers_FunctionParams* ptr = (__K2_GetReferencers_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IAssetRegistry_ReflectionImplementationFields.__K2_GetReferencers_NativeFunctionPtr, ptr);
		ptr->PackageName = PackageName;
		if (ReferenceOptions != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FAssetRegistryDependencyOptions.StaticStruct(), (nint)(&ptr->ReferenceOptions), ReferenceOptions.NativePtr);
		}
		TArray<FName>? obj = OutReferencers;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutReferencers));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, IAssetRegistry_ReflectionImplementationFields.__K2_GetReferencers_NativeFunctionPtr, ptr);
		OutReferencers?.MoveAssign((nint)(&ptr->OutReferencers));
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(IAssetRegistry_ReflectionImplementationFields.__K2_GetReferencers_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	unsafe bool K2_GetDependencies(FName PackageName, in FAssetRegistryDependencyOptions? DependencyOptions, ref TArray<FName>? OutDependencies)
	{
		__K2_GetDependencies_FunctionParams* ptr = (__K2_GetDependencies_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IAssetRegistry_ReflectionImplementationFields.__K2_GetDependencies_NativeFunctionPtr, ptr);
		ptr->PackageName = PackageName;
		if (DependencyOptions != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FAssetRegistryDependencyOptions.StaticStruct(), (nint)(&ptr->DependencyOptions), DependencyOptions.NativePtr);
		}
		TArray<FName>? obj = OutDependencies;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutDependencies));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, IAssetRegistry_ReflectionImplementationFields.__K2_GetDependencies_NativeFunctionPtr, ptr);
		OutDependencies?.MoveAssign((nint)(&ptr->OutDependencies));
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(IAssetRegistry_ReflectionImplementationFields.__K2_GetDependencies_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	unsafe bool IsPathsForceScanned(in TArray<string>? InPaths)
	{
		__IsPathsForceScanned_FunctionParams* ptr = (__IsPathsForceScanned_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IAssetRegistry_ReflectionImplementationFields.__IsPathsForceScanned_NativeFunctionPtr, ptr);
		TArray<string>? obj = InPaths;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InPaths));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, IAssetRegistry_ReflectionImplementationFields.__IsPathsForceScanned_NativeFunctionPtr, ptr);
		InPaths?.MoveAssign((nint)(&ptr->InPaths));
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(IAssetRegistry_ReflectionImplementationFields.__IsPathsForceScanned_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	unsafe bool IsPathForceScanned(string InPath)
	{
		__IsPathForceScanned_FunctionParams* ptr = (__IsPathForceScanned_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IAssetRegistry_ReflectionImplementationFields.__IsPathForceScanned_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->InPath, InPath);
		UnrealReflectionUtils.CallUFunction(NativePtr, IAssetRegistry_ReflectionImplementationFields.__IsPathForceScanned_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(IAssetRegistry_ReflectionImplementationFields.__IsPathForceScanned_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	unsafe bool IsLoadingAssets()
	{
		__IsLoadingAssets_FunctionParams* ptr = (__IsLoadingAssets_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IAssetRegistry_ReflectionImplementationFields.__IsLoadingAssets_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, IAssetRegistry_ReflectionImplementationFields.__IsLoadingAssets_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	unsafe bool IsAssetPathLoaded(ref string Path)
	{
		__IsAssetPathLoaded_FunctionParams* ptr = (__IsAssetPathLoaded_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IAssetRegistry_ReflectionImplementationFields.__IsAssetPathLoaded_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Path, Path);
		UnrealReflectionUtils.CallUFunction(NativePtr, IAssetRegistry_ReflectionImplementationFields.__IsAssetPathLoaded_NativeFunctionPtr, ptr);
		Path = FString.ToString(&ptr->Path);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(IAssetRegistry_ReflectionImplementationFields.__IsAssetPathLoaded_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	unsafe bool HasAssets(FName PackagePath, bool bRecursive = false)
	{
		__HasAssets_FunctionParams* ptr = (__HasAssets_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IAssetRegistry_ReflectionImplementationFields.__HasAssets_NativeFunctionPtr, ptr);
		ptr->PackagePath = PackagePath;
		ptr->bRecursive = bRecursive;
		UnrealReflectionUtils.CallUFunction(NativePtr, IAssetRegistry_ReflectionImplementationFields.__HasAssets_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	unsafe void GetSubPaths(string InBasePath, ref TArray<string>? OutPathList, bool bInRecurse)
	{
		__GetSubPaths_FunctionParams* ptr = (__GetSubPaths_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IAssetRegistry_ReflectionImplementationFields.__GetSubPaths_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->InBasePath, InBasePath);
		TArray<string>? obj = OutPathList;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutPathList));
		}
		ptr->bInRecurse = bInRecurse;
		UnrealReflectionUtils.CallUFunction(NativePtr, IAssetRegistry_ReflectionImplementationFields.__GetSubPaths_NativeFunctionPtr, ptr);
		OutPathList?.MoveAssign((nint)(&ptr->OutPathList));
		UnrealReflectionUtils.DestroyStruct(IAssetRegistry_ReflectionImplementationFields.__GetSubPaths_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	unsafe bool GetAssetsByPath(FName PackagePath, ref TArray<FAssetData>? OutAssetData, bool bRecursive = false, bool bIncludeOnlyOnDiskAssets = false)
	{
		__GetAssetsByPath_FunctionParams* ptr = (__GetAssetsByPath_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IAssetRegistry_ReflectionImplementationFields.__GetAssetsByPath_NativeFunctionPtr, ptr);
		ptr->PackagePath = PackagePath;
		TArray<FAssetData>? obj = OutAssetData;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutAssetData));
		}
		ptr->bRecursive = bRecursive;
		ptr->bIncludeOnlyOnDiskAssets = bIncludeOnlyOnDiskAssets;
		UnrealReflectionUtils.CallUFunction(NativePtr, IAssetRegistry_ReflectionImplementationFields.__GetAssetsByPath_NativeFunctionPtr, ptr);
		OutAssetData?.MoveAssign((nint)(&ptr->OutAssetData));
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(IAssetRegistry_ReflectionImplementationFields.__GetAssetsByPath_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	unsafe bool GetAssetsByPackageName(FName PackageName, ref TArray<FAssetData>? OutAssetData, bool bIncludeOnlyOnDiskAssets = false)
	{
		__GetAssetsByPackageName_FunctionParams* ptr = (__GetAssetsByPackageName_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IAssetRegistry_ReflectionImplementationFields.__GetAssetsByPackageName_NativeFunctionPtr, ptr);
		ptr->PackageName = PackageName;
		TArray<FAssetData>? obj = OutAssetData;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutAssetData));
		}
		ptr->bIncludeOnlyOnDiskAssets = bIncludeOnlyOnDiskAssets;
		UnrealReflectionUtils.CallUFunction(NativePtr, IAssetRegistry_ReflectionImplementationFields.__GetAssetsByPackageName_NativeFunctionPtr, ptr);
		OutAssetData?.MoveAssign((nint)(&ptr->OutAssetData));
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(IAssetRegistry_ReflectionImplementationFields.__GetAssetsByPackageName_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	unsafe bool GetAssetsByClass(FName ClassName, ref TArray<FAssetData>? OutAssetData, bool bSearchSubClasses = false)
	{
		__GetAssetsByClass_FunctionParams* ptr = (__GetAssetsByClass_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IAssetRegistry_ReflectionImplementationFields.__GetAssetsByClass_NativeFunctionPtr, ptr);
		ptr->ClassName = ClassName;
		TArray<FAssetData>? obj = OutAssetData;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutAssetData));
		}
		ptr->bSearchSubClasses = bSearchSubClasses;
		UnrealReflectionUtils.CallUFunction(NativePtr, IAssetRegistry_ReflectionImplementationFields.__GetAssetsByClass_NativeFunctionPtr, ptr);
		OutAssetData?.MoveAssign((nint)(&ptr->OutAssetData));
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(IAssetRegistry_ReflectionImplementationFields.__GetAssetsByClass_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	unsafe bool GetAssets(in FARFilter? Filter, ref TArray<FAssetData>? OutAssetData)
	{
		__GetAssets_FunctionParams* ptr = (__GetAssets_FunctionParams*)(((long)stackalloc byte[279] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IAssetRegistry_ReflectionImplementationFields.__GetAssets_NativeFunctionPtr, ptr);
		if (Filter != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FARFilter.StaticStruct(), (nint)(&ptr->Filter), Filter.NativePtr);
		}
		TArray<FAssetData>? obj = OutAssetData;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutAssetData));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, IAssetRegistry_ReflectionImplementationFields.__GetAssets_NativeFunctionPtr, ptr);
		OutAssetData?.MoveAssign((nint)(&ptr->OutAssetData));
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(IAssetRegistry_ReflectionImplementationFields.__GetAssets_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	unsafe FAssetData GetAssetByObjectPath(FName ObjectPath, bool bIncludeOnlyOnDiskAssets = false)
	{
		__GetAssetByObjectPath_FunctionParams* ptr = (__GetAssetByObjectPath_FunctionParams*)(((long)stackalloc byte[143] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IAssetRegistry_ReflectionImplementationFields.__GetAssetByObjectPath_NativeFunctionPtr, ptr);
		ptr->ObjectPath = ObjectPath;
		ptr->bIncludeOnlyOnDiskAssets = bIncludeOnlyOnDiskAssets;
		UnrealReflectionUtils.CallUFunction(NativePtr, IAssetRegistry_ReflectionImplementationFields.__GetAssetByObjectPath_NativeFunctionPtr, ptr);
		FAssetData result = new FAssetData((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(IAssetRegistry_ReflectionImplementationFields.__GetAssetByObjectPath_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	unsafe void GetAllCachedPaths(ref TArray<string>? OutPathList)
	{
		__GetAllCachedPaths_FunctionParams* ptr = (__GetAllCachedPaths_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IAssetRegistry_ReflectionImplementationFields.__GetAllCachedPaths_NativeFunctionPtr, ptr);
		TArray<string>? obj = OutPathList;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutPathList));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, IAssetRegistry_ReflectionImplementationFields.__GetAllCachedPaths_NativeFunctionPtr, ptr);
		OutPathList?.MoveAssign((nint)(&ptr->OutPathList));
		UnrealReflectionUtils.DestroyStruct(IAssetRegistry_ReflectionImplementationFields.__GetAllCachedPaths_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	unsafe bool GetAllAssets(ref TArray<FAssetData>? OutAssetData, bool bIncludeOnlyOnDiskAssets = false)
	{
		__GetAllAssets_FunctionParams* ptr = (__GetAllAssets_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IAssetRegistry_ReflectionImplementationFields.__GetAllAssets_NativeFunctionPtr, ptr);
		TArray<FAssetData>? obj = OutAssetData;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutAssetData));
		}
		ptr->bIncludeOnlyOnDiskAssets = bIncludeOnlyOnDiskAssets;
		UnrealReflectionUtils.CallUFunction(NativePtr, IAssetRegistry_ReflectionImplementationFields.__GetAllAssets_NativeFunctionPtr, ptr);
		OutAssetData?.MoveAssign((nint)(&ptr->OutAssetData));
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(IAssetRegistry_ReflectionImplementationFields.__GetAllAssets_NativeFunctionPtr, ptr);
		return _Result;
	}
}
