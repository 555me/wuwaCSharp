#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.StaticMesh")]
[UnrealStructLayout(4152, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 4152)]
public class UStaticMesh : UStreamableRenderAsset, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetMinimumLODForPlatforms_FunctionParams
	{
		[FieldOffset(0)]
		public byte PlatformMinimumLODs;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetMinimumLODForPlatform_FunctionParams
	{
		[FieldOffset(0)]
		public FName PlatformName;

		[FieldOffset(12)]
		public int __Result;
	}

	public new const string __ObjectPath = "/Script/Engine.StaticMesh";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bUseKuroLODDistance;

	internal static int __PropertyOffset_bBakeImposter;

	internal static int __PropertyOffset_BakeImposterType;

	internal static int __PropertyOffset_bCastRasterShadowsInRaytracing;

	internal static int __PropertyOffset_bUseCustomDataForWorldMap;

	internal static int __PropertyOffset_ScreenSizeCullRatio;

	internal static int __PropertyOffset_Tags;

	private TArray<FName>? _Tags;

	internal static int __PropertyOffset_LpvBiasMultiplier;

	internal static int __PropertyOffset_LightmapUVDensity;

	internal static int __PropertyOffset_LightMapResolution;

	internal static int __PropertyOffset_LightMapCoordinateIndex;

	internal static int __PropertyOffset_DistanceFieldSelfShadowBias;

	internal static int __PropertyOffset_BodySetup;

	internal static int __PropertyOffset_LODForCollision;

	internal static int __PropertyOffset_StandaloneBodySetup;

	internal static int __PropertyOffset_bUseStandaloneBodySetup;

	internal static byte __PropertyMask_bUseStandaloneBodySetup;

	internal static int __PropertyOffset_bGenerateMeshDistanceField;

	internal static byte __PropertyMask_bGenerateMeshDistanceField;

	internal static int __PropertyOffset_bStripComplexCollisionForConsole_DEPRECATED;

	internal static byte __PropertyMask_bStripComplexCollisionForConsole_DEPRECATED;

	internal static int __PropertyOffset_bHasNavigationData;

	internal static byte __PropertyMask_bHasNavigationData;

	internal static int __PropertyOffset_bSupportUniformlyDistributedSampling;

	internal static byte __PropertyMask_bSupportUniformlyDistributedSampling;

	internal static int __PropertyOffset_bSupportPhysicalMaterialMasks;

	internal static byte __PropertyMask_bSupportPhysicalMaterialMasks;

	internal static int __PropertyOffset_bIsBuiltAtRuntime;

	internal static byte __PropertyMask_bIsBuiltAtRuntime;

	internal static int __PropertyOffset_bAllowCPUAccess;

	internal static byte __PropertyMask_bAllowCPUAccess;

	internal static int __PropertyOffset_bSupportGpuUniformlyDistributedSampling;

	internal static byte __PropertyMask_bSupportGpuUniformlyDistributedSampling;

	internal static int __PropertyOffset_bAllowVertexCompress;

	internal static byte __PropertyMask_bAllowVertexCompress;

	internal static int __PropertyOffset_bPreviewVertexCompressed;

	internal static byte __PropertyMask_bPreviewVertexCompressed;

	internal static int __PropertyOffset_bAfterVertexCompress;

	internal static byte __PropertyMask_bAfterVertexCompress;

	internal static int __PropertyOffset_bBasePassVelocity;

	internal static byte __PropertyMask_bBasePassVelocity;

	internal static int __PropertyOffset_PositiveBoundsExtension;

	internal static int __PropertyOffset_NegativeBoundsExtension;

	internal static int __PropertyOffset_ExtendedBounds;

	internal static int __PropertyOffset_ElementToIgnoreForTexFactor;

	internal static int __PropertyOffset_EditableMesh;

	internal static int __PropertyOffset_bUseSpecialBodySetup;

	internal static int __PropertyOffset_bOnlyUseSimpleCollision;

	internal static int __PropertyOffset_bKuroAutoReduce;

	private static nint __GetMinimumLODForPlatforms_NativeFunctionPtr;

	private static nint __GetMinimumLODForPlatform_NativeFunctionPtr;

	public unsafe bool bUseKuroLODDistance
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseKuroLODDistance);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseKuroLODDistance) = value;
		}
	}

	public unsafe bool bBakeImposter
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bBakeImposter);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bBakeImposter) = value;
		}
	}

	public unsafe int BakeImposterType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_BakeImposterType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_BakeImposterType) = value;
		}
	}

	public unsafe bool bCastRasterShadowsInRaytracing
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCastRasterShadowsInRaytracing);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCastRasterShadowsInRaytracing) = value;
		}
	}

	public unsafe bool bUseCustomDataForWorldMap
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseCustomDataForWorldMap);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseCustomDataForWorldMap) = value;
		}
	}

	public unsafe float ScreenSizeCullRatio
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ScreenSizeCullRatio);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ScreenSizeCullRatio) = value;
		}
	}

	public TArray<FName> Tags
	{
		get
		{
			FastCheckIsValid();
			return _Tags ?? (_Tags = new TArray<FName>(NativePtr + __PropertyOffset_Tags, this));
		}
		set
		{
			Tags.CopyAssign(value);
		}
	}

	public unsafe float LpvBiasMultiplier
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LpvBiasMultiplier);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LpvBiasMultiplier) = value;
		}
	}

	public unsafe float LightmapUVDensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LightmapUVDensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LightmapUVDensity) = value;
		}
	}

	public unsafe int LightMapResolution
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LightMapResolution);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LightMapResolution) = value;
		}
	}

	public unsafe int LightMapCoordinateIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LightMapCoordinateIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LightMapCoordinateIndex) = value;
		}
	}

	public unsafe float DistanceFieldSelfShadowBias
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DistanceFieldSelfShadowBias);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DistanceFieldSelfShadowBias) = value;
		}
	}

	public unsafe UBodySetup? BodySetup
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBodySetup>((void**)(NativePtr + __PropertyOffset_BodySetup));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BodySetup), value);
		}
	}

	public unsafe int LODForCollision
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LODForCollision);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LODForCollision) = value;
		}
	}

	public unsafe UBodySetup? StandaloneBodySetup
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBodySetup>((void**)(NativePtr + __PropertyOffset_StandaloneBodySetup));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_StandaloneBodySetup), value);
		}
	}

	public unsafe bool bUseStandaloneBodySetup
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseStandaloneBodySetup) & __PropertyMask_bUseStandaloneBodySetup) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseStandaloneBodySetup) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseStandaloneBodySetup) & ~__PropertyMask_bUseStandaloneBodySetup) | (value ? __PropertyMask_bUseStandaloneBodySetup : 0));
		}
	}

	public unsafe bool bGenerateMeshDistanceField
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bGenerateMeshDistanceField) & __PropertyMask_bGenerateMeshDistanceField) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bGenerateMeshDistanceField) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bGenerateMeshDistanceField) & ~__PropertyMask_bGenerateMeshDistanceField) | (value ? __PropertyMask_bGenerateMeshDistanceField : 0));
		}
	}

	public unsafe bool bStripComplexCollisionForConsole_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bStripComplexCollisionForConsole_DEPRECATED) & __PropertyMask_bStripComplexCollisionForConsole_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bStripComplexCollisionForConsole_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bStripComplexCollisionForConsole_DEPRECATED) & ~__PropertyMask_bStripComplexCollisionForConsole_DEPRECATED) | (value ? __PropertyMask_bStripComplexCollisionForConsole_DEPRECATED : 0));
		}
	}

	public unsafe bool bHasNavigationData
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHasNavigationData) & __PropertyMask_bHasNavigationData) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHasNavigationData) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHasNavigationData) & ~__PropertyMask_bHasNavigationData) | (value ? __PropertyMask_bHasNavigationData : 0));
		}
	}

	public unsafe bool bSupportUniformlyDistributedSampling
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSupportUniformlyDistributedSampling) & __PropertyMask_bSupportUniformlyDistributedSampling) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSupportUniformlyDistributedSampling) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSupportUniformlyDistributedSampling) & ~__PropertyMask_bSupportUniformlyDistributedSampling) | (value ? __PropertyMask_bSupportUniformlyDistributedSampling : 0));
		}
	}

	public unsafe bool bSupportPhysicalMaterialMasks
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSupportPhysicalMaterialMasks) & __PropertyMask_bSupportPhysicalMaterialMasks) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSupportPhysicalMaterialMasks) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSupportPhysicalMaterialMasks) & ~__PropertyMask_bSupportPhysicalMaterialMasks) | (value ? __PropertyMask_bSupportPhysicalMaterialMasks : 0));
		}
	}

	public unsafe bool bIsBuiltAtRuntime
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsBuiltAtRuntime) & __PropertyMask_bIsBuiltAtRuntime) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsBuiltAtRuntime) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsBuiltAtRuntime) & ~__PropertyMask_bIsBuiltAtRuntime) | (value ? __PropertyMask_bIsBuiltAtRuntime : 0));
		}
	}

	public unsafe bool bAllowCPUAccess
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAllowCPUAccess) & __PropertyMask_bAllowCPUAccess) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAllowCPUAccess) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAllowCPUAccess) & ~__PropertyMask_bAllowCPUAccess) | (value ? __PropertyMask_bAllowCPUAccess : 0));
		}
	}

	public unsafe bool bSupportGpuUniformlyDistributedSampling
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSupportGpuUniformlyDistributedSampling) & __PropertyMask_bSupportGpuUniformlyDistributedSampling) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSupportGpuUniformlyDistributedSampling) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSupportGpuUniformlyDistributedSampling) & ~__PropertyMask_bSupportGpuUniformlyDistributedSampling) | (value ? __PropertyMask_bSupportGpuUniformlyDistributedSampling : 0));
		}
	}

	public unsafe bool bAllowVertexCompress
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAllowVertexCompress) & __PropertyMask_bAllowVertexCompress) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAllowVertexCompress) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAllowVertexCompress) & ~__PropertyMask_bAllowVertexCompress) | (value ? __PropertyMask_bAllowVertexCompress : 0));
		}
	}

	public unsafe bool bPreviewVertexCompressed
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bPreviewVertexCompressed) & __PropertyMask_bPreviewVertexCompressed) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bPreviewVertexCompressed) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bPreviewVertexCompressed) & ~__PropertyMask_bPreviewVertexCompressed) | (value ? __PropertyMask_bPreviewVertexCompressed : 0));
		}
	}

	public unsafe bool bAfterVertexCompress
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAfterVertexCompress) & __PropertyMask_bAfterVertexCompress) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAfterVertexCompress) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAfterVertexCompress) & ~__PropertyMask_bAfterVertexCompress) | (value ? __PropertyMask_bAfterVertexCompress : 0));
		}
	}

	public unsafe bool bBasePassVelocity
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bBasePassVelocity) & __PropertyMask_bBasePassVelocity) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bBasePassVelocity) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bBasePassVelocity) & ~__PropertyMask_bBasePassVelocity) | (value ? __PropertyMask_bBasePassVelocity : 0));
		}
	}

	public unsafe FVector PositiveBoundsExtension
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_PositiveBoundsExtension);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_PositiveBoundsExtension) = value;
		}
	}

	public unsafe FVector NegativeBoundsExtension
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_NegativeBoundsExtension);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_NegativeBoundsExtension) = value;
		}
	}

	public unsafe FBoxSphereBounds ExtendedBounds
	{
		get
		{
			return *(FBoxSphereBounds*)(NativePtr + __PropertyOffset_ExtendedBounds);
		}
		set
		{
			*(FBoxSphereBounds*)(NativePtr + __PropertyOffset_ExtendedBounds) = value;
		}
	}

	public unsafe int ElementToIgnoreForTexFactor
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ElementToIgnoreForTexFactor);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ElementToIgnoreForTexFactor) = value;
		}
	}

	public unsafe UObject? EditableMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UObject>((void**)(NativePtr + __PropertyOffset_EditableMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_EditableMesh), value);
		}
	}

	public unsafe bool bUseSpecialBodySetup
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseSpecialBodySetup);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseSpecialBodySetup) = value;
		}
	}

	public unsafe bool bOnlyUseSimpleCollision
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOnlyUseSimpleCollision);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOnlyUseSimpleCollision) = value;
		}
	}

	public unsafe bool bKuroAutoReduce
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bKuroAutoReduce);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bKuroAutoReduce) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UStaticMesh()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UStaticMesh(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public int GetNumTriangles(int LODIndex)
	{
		return __GetNumTriangles_Internal(NativePtr, LODIndex);
	}

	public int GetNumSections(int InLOD)
	{
		return __GetNumSections_Internal(NativePtr, InLOD);
	}

	public int GetNumLODs()
	{
		return __GetNumLODs_Internal(NativePtr);
	}

	[SkipLocalsInit]
	public unsafe void GetMinimumLODForPlatforms(ref TMap<FName, int>? PlatformMinimumLODs)
	{
		__GetMinimumLODForPlatforms_FunctionParams* ptr = (__GetMinimumLODForPlatforms_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetMinimumLODForPlatforms_NativeFunctionPtr, ptr);
		TMap<FName, int>? obj = PlatformMinimumLODs;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->PlatformMinimumLODs));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetMinimumLODForPlatforms_NativeFunctionPtr, ptr);
		PlatformMinimumLODs?.MoveAssign((nint)(&ptr->PlatformMinimumLODs));
		UnrealReflectionUtils.DestroyStruct(__GetMinimumLODForPlatforms_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe int GetMinimumLODForPlatform(in FName PlatformName)
	{
		__GetMinimumLODForPlatform_FunctionParams* ptr = (__GetMinimumLODForPlatform_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetMinimumLODForPlatform_NativeFunctionPtr, ptr);
		ptr->PlatformName = PlatformName;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetMinimumLODForPlatform_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	public unsafe int GetMaterialIndexByDisplayName(string DiaplayName)
	{
		FString DiaplayName2 = FString.AllocTemp(DiaplayName);
		int result = __GetMaterialIndexByDisplayName_Internal(NativePtr, in DiaplayName2);
		FString.NativeDestruct(&DiaplayName2);
		return result;
	}

	public int GetMaterialIndex(FName MaterialSlotName)
	{
		return __GetMaterialIndex_Internal(NativePtr, MaterialSlotName);
	}

	public UMaterialInterface? GetMaterial(int MaterialIndex)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInterface>(__GetMaterial_Internal(NativePtr, MaterialIndex));
	}

	public FBoxSphereBounds GetBounds()
	{
		return __GetBounds_Internal(NativePtr);
	}

	public FBox GetBoundingBox()
	{
		return __GetBoundingBox_Internal(NativePtr);
	}

	public bool GetAllowVertexCompress()
	{
		return __GetAllowVertexCompress_Internal(NativePtr);
	}

	public FName AddMaterial(UMaterialInterface? Material)
	{
		return __AddMaterial_Internal(NativePtr, Material?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetNumTriangles_Internal(nint @this, int LODIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetNumSections_Internal(nint @this, int InLOD);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetNumLODs_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetMaterialIndexByDisplayName_Internal(nint @this, in FString DiaplayName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetMaterialIndex_Internal(nint @this, FName MaterialSlotName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetMaterial_Internal(nint @this, int MaterialIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBoxSphereBounds __GetBounds_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox __GetBoundingBox_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetAllowVertexCompress_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FName __AddMaterial_Internal(nint @this, nint Material);

	static UStaticMesh()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.StaticMesh");
	}

	protected UStaticMesh(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
