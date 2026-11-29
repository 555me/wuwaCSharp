using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroMeshTextureFunctionLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroMeshTextureFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroMeshTextureFunctionLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroMeshTextureFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroMeshTextureFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool UnbindStaticMeshStreamedAllMipsDelegate();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool UnbindSkeletalStreamedAllMipsDelegate();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool UnbindMeshesBundleStreamedAllMipsDelegate();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool StopMeshesBundleStreamingInAllMips(int UniqueInstanceID);

	public static bool IsStaticMeshComponentStreamingComplete(UStaticMesh? staticMesh)
	{
		return __IsStaticMeshComponentStreamingComplete_Internal(staticMesh?.NativePtr ?? IntPtr.Zero);
	}

	public static bool IsSkeletalMeshComponentStreamingComplete(USkeletalMesh? skeletalMesh)
	{
		return __IsSkeletalMeshComponentStreamingComplete_Internal(skeletalMesh?.NativePtr ?? IntPtr.Zero);
	}

	public static void HandleStaticMeshComponentStreaming(UStaticMesh? staticMesh, bool bStartForceStreamIn)
	{
		__HandleStaticMeshComponentStreaming_Internal(staticMesh?.NativePtr ?? IntPtr.Zero, bStartForceStreamIn);
	}

	public static void HandleSkeletalMeshComponentStreaming(USkeletalMesh? skeletalMesh, bool bStartForceStreamIn)
	{
		__HandleSkeletalMeshComponentStreaming_Internal(skeletalMesh?.NativePtr ?? IntPtr.Zero, bStartForceStreamIn);
	}

	public static void HandleMeshesComponentsBundleStreaming(in TArray<USkeletalMesh>? MeshBundleSkeletalMeshes, in TArray<UStaticMesh>? MeshBundleStaticMeshes, bool bStartForceStreamIn)
	{
		__HandleMeshesComponentsBundleStreaming_Internal((MeshBundleSkeletalMeshes ?? new TArray<USkeletalMesh>()).NativePtr, (MeshBundleStaticMeshes ?? new TArray<UStaticMesh>()).NativePtr, bStartForceStreamIn);
	}

	public static int ForceMeshesBundleStreamingInAllMips(in TArray<USkeletalMesh>? MeshBundleSkeletalMeshes, in TArray<UStaticMesh>? MeshBundleStaticMeshes, in FOnStreamedMeshesCompBundleAllMips? InDelegate)
	{
		return __ForceMeshesBundleStreamingInAllMips_Internal((MeshBundleSkeletalMeshes ?? new TArray<USkeletalMesh>()).NativePtr, (MeshBundleStaticMeshes ?? new TArray<UStaticMesh>()).NativePtr, InDelegate?.NativePtr ?? 0);
	}

	public static bool AddStaticMeshStreamedAllMipsDelegate(in FOnStreamedAllStaticMeshCompMips? InDelegate)
	{
		return __AddStaticMeshStreamedAllMipsDelegate_Internal(InDelegate?.NativePtr ?? 0);
	}

	public static bool AddSkeletalStreamedAllMipsDelegate(in FOnStreamedAllSkeletalCompMips? InDelegate)
	{
		return __AddSkeletalStreamedAllMipsDelegate_Internal(InDelegate?.NativePtr ?? 0);
	}

	public static bool AddMeshesBundleStreamedAllMipsDelegate(in FOnStreamedMeshesCompBundleAllMips? InDelegate)
	{
		return __AddMeshesBundleStreamedAllMipsDelegate_Internal(InDelegate?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsStaticMeshComponentStreamingComplete_Internal(nint staticMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsSkeletalMeshComponentStreamingComplete_Internal(nint skeletalMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HandleStaticMeshComponentStreaming_Internal(nint staticMesh, bool bStartForceStreamIn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HandleSkeletalMeshComponentStreaming_Internal(nint skeletalMesh, bool bStartForceStreamIn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HandleMeshesComponentsBundleStreaming_Internal(nint MeshBundleSkeletalMeshes, nint MeshBundleStaticMeshes, bool bStartForceStreamIn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __ForceMeshesBundleStreamingInAllMips_Internal(nint MeshBundleSkeletalMeshes, nint MeshBundleStaticMeshes, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __AddStaticMeshStreamedAllMipsDelegate_Internal(nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __AddSkeletalStreamedAllMipsDelegate_Internal(nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __AddMeshesBundleStreamedAllMipsDelegate_Internal(nint InDelegate);

	static UKuroMeshTextureFunctionLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroMeshTextureFunctionLibrary");
	}

	protected UKuroMeshTextureFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
