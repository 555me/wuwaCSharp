using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.MeshBuildSettings")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 48)]
public class FMeshBuildSettings : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.MeshBuildSettings";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bHasKuroUVUnwrap;

	internal static byte __PropertyMask_bHasKuroUVUnwrap;

	internal static int __PropertyOffset_bHasKuroInsideCulling;

	internal static byte __PropertyMask_bHasKuroInsideCulling;

	internal static int __PropertyOffset_bKuroKeepRawMeshPrimIndex;

	internal static byte __PropertyMask_bKuroKeepRawMeshPrimIndex;

	internal static int __PropertyOffset_bUseMikkTSpace;

	internal static byte __PropertyMask_bUseMikkTSpace;

	internal static int __PropertyOffset_bRecomputeNormals;

	internal static byte __PropertyMask_bRecomputeNormals;

	internal static int __PropertyOffset_bRecomputeTangents;

	internal static byte __PropertyMask_bRecomputeTangents;

	internal static int __PropertyOffset_bComputeWeightedNormals;

	internal static byte __PropertyMask_bComputeWeightedNormals;

	internal static int __PropertyOffset_bRemoveDegenerates;

	internal static byte __PropertyMask_bRemoveDegenerates;

	internal static int __PropertyOffset_bBuildAdjacencyBuffer;

	internal static byte __PropertyMask_bBuildAdjacencyBuffer;

	internal static int __PropertyOffset_bBuildReversedIndexBuffer;

	internal static byte __PropertyMask_bBuildReversedIndexBuffer;

	internal static int __PropertyOffset_bUseHighPrecisionTangentBasis;

	internal static byte __PropertyMask_bUseHighPrecisionTangentBasis;

	internal static int __PropertyOffset_bUseFullPrecisionUVs;

	internal static byte __PropertyMask_bUseFullPrecisionUVs;

	internal static int __PropertyOffset_bGenerateLightmapUVs;

	internal static byte __PropertyMask_bGenerateLightmapUVs;

	internal static int __PropertyOffset_bUseKuroUVUnwrap;

	internal static byte __PropertyMask_bUseKuroUVUnwrap;

	internal static int __PropertyOffset_bGenerateDistanceFieldAsIfTwoSided;

	internal static byte __PropertyMask_bGenerateDistanceFieldAsIfTwoSided;

	internal static int __PropertyOffset_bSupportFaceRemap;

	internal static byte __PropertyMask_bSupportFaceRemap;

	internal static int __PropertyOffset_MinLightmapResolution;

	internal static int __PropertyOffset_SrcLightmapIndex;

	internal static int __PropertyOffset_DstLightmapIndex;

	internal static int __PropertyOffset_BuildScale_DEPRECATED;

	internal static int __PropertyOffset_BuildScale3D;

	internal static int __PropertyOffset_DistanceFieldResolutionScale;

	internal static int __PropertyOffset_DistanceFieldReplacementMesh;

	public unsafe bool bHasKuroUVUnwrap
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHasKuroUVUnwrap) & __PropertyMask_bHasKuroUVUnwrap) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHasKuroUVUnwrap) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHasKuroUVUnwrap) & ~__PropertyMask_bHasKuroUVUnwrap) | (value ? __PropertyMask_bHasKuroUVUnwrap : 0));
		}
	}

	public unsafe bool bHasKuroInsideCulling
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHasKuroInsideCulling) & __PropertyMask_bHasKuroInsideCulling) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHasKuroInsideCulling) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHasKuroInsideCulling) & ~__PropertyMask_bHasKuroInsideCulling) | (value ? __PropertyMask_bHasKuroInsideCulling : 0));
		}
	}

	public unsafe bool bKuroKeepRawMeshPrimIndex
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroKeepRawMeshPrimIndex) & __PropertyMask_bKuroKeepRawMeshPrimIndex) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroKeepRawMeshPrimIndex) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroKeepRawMeshPrimIndex) & ~__PropertyMask_bKuroKeepRawMeshPrimIndex) | (value ? __PropertyMask_bKuroKeepRawMeshPrimIndex : 0));
		}
	}

	public unsafe bool bUseMikkTSpace
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseMikkTSpace) & __PropertyMask_bUseMikkTSpace) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseMikkTSpace) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseMikkTSpace) & ~__PropertyMask_bUseMikkTSpace) | (value ? __PropertyMask_bUseMikkTSpace : 0));
		}
	}

	public unsafe bool bRecomputeNormals
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRecomputeNormals) & __PropertyMask_bRecomputeNormals) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRecomputeNormals) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRecomputeNormals) & ~__PropertyMask_bRecomputeNormals) | (value ? __PropertyMask_bRecomputeNormals : 0));
		}
	}

	public unsafe bool bRecomputeTangents
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRecomputeTangents) & __PropertyMask_bRecomputeTangents) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRecomputeTangents) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRecomputeTangents) & ~__PropertyMask_bRecomputeTangents) | (value ? __PropertyMask_bRecomputeTangents : 0));
		}
	}

	public unsafe bool bComputeWeightedNormals
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bComputeWeightedNormals) & __PropertyMask_bComputeWeightedNormals) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bComputeWeightedNormals) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bComputeWeightedNormals) & ~__PropertyMask_bComputeWeightedNormals) | (value ? __PropertyMask_bComputeWeightedNormals : 0));
		}
	}

	public unsafe bool bRemoveDegenerates
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRemoveDegenerates) & __PropertyMask_bRemoveDegenerates) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRemoveDegenerates) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRemoveDegenerates) & ~__PropertyMask_bRemoveDegenerates) | (value ? __PropertyMask_bRemoveDegenerates : 0));
		}
	}

	public unsafe bool bBuildAdjacencyBuffer
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bBuildAdjacencyBuffer) & __PropertyMask_bBuildAdjacencyBuffer) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bBuildAdjacencyBuffer) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bBuildAdjacencyBuffer) & ~__PropertyMask_bBuildAdjacencyBuffer) | (value ? __PropertyMask_bBuildAdjacencyBuffer : 0));
		}
	}

	public unsafe bool bBuildReversedIndexBuffer
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bBuildReversedIndexBuffer) & __PropertyMask_bBuildReversedIndexBuffer) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bBuildReversedIndexBuffer) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bBuildReversedIndexBuffer) & ~__PropertyMask_bBuildReversedIndexBuffer) | (value ? __PropertyMask_bBuildReversedIndexBuffer : 0));
		}
	}

	public unsafe bool bUseHighPrecisionTangentBasis
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseHighPrecisionTangentBasis) & __PropertyMask_bUseHighPrecisionTangentBasis) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseHighPrecisionTangentBasis) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseHighPrecisionTangentBasis) & ~__PropertyMask_bUseHighPrecisionTangentBasis) | (value ? __PropertyMask_bUseHighPrecisionTangentBasis : 0));
		}
	}

	public unsafe bool bUseFullPrecisionUVs
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseFullPrecisionUVs) & __PropertyMask_bUseFullPrecisionUVs) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseFullPrecisionUVs) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseFullPrecisionUVs) & ~__PropertyMask_bUseFullPrecisionUVs) | (value ? __PropertyMask_bUseFullPrecisionUVs : 0));
		}
	}

	public unsafe bool bGenerateLightmapUVs
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bGenerateLightmapUVs) & __PropertyMask_bGenerateLightmapUVs) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bGenerateLightmapUVs) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bGenerateLightmapUVs) & ~__PropertyMask_bGenerateLightmapUVs) | (value ? __PropertyMask_bGenerateLightmapUVs : 0));
		}
	}

	public unsafe bool bUseKuroUVUnwrap
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseKuroUVUnwrap) & __PropertyMask_bUseKuroUVUnwrap) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseKuroUVUnwrap) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseKuroUVUnwrap) & ~__PropertyMask_bUseKuroUVUnwrap) | (value ? __PropertyMask_bUseKuroUVUnwrap : 0));
		}
	}

	public unsafe bool bGenerateDistanceFieldAsIfTwoSided
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bGenerateDistanceFieldAsIfTwoSided) & __PropertyMask_bGenerateDistanceFieldAsIfTwoSided) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bGenerateDistanceFieldAsIfTwoSided) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bGenerateDistanceFieldAsIfTwoSided) & ~__PropertyMask_bGenerateDistanceFieldAsIfTwoSided) | (value ? __PropertyMask_bGenerateDistanceFieldAsIfTwoSided : 0));
		}
	}

	public unsafe bool bSupportFaceRemap
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSupportFaceRemap) & __PropertyMask_bSupportFaceRemap) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSupportFaceRemap) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSupportFaceRemap) & ~__PropertyMask_bSupportFaceRemap) | (value ? __PropertyMask_bSupportFaceRemap : 0));
		}
	}

	public unsafe int MinLightmapResolution
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MinLightmapResolution);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MinLightmapResolution) = value;
		}
	}

	public unsafe int SrcLightmapIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SrcLightmapIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SrcLightmapIndex) = value;
		}
	}

	public unsafe int DstLightmapIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_DstLightmapIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_DstLightmapIndex) = value;
		}
	}

	public unsafe float BuildScale_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BuildScale_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BuildScale_DEPRECATED) = value;
		}
	}

	public unsafe FVector BuildScale3D
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_BuildScale3D);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_BuildScale3D) = value;
		}
	}

	public unsafe float DistanceFieldResolutionScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DistanceFieldResolutionScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DistanceFieldResolutionScale) = value;
		}
	}

	public unsafe UStaticMesh? DistanceFieldReplacementMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMesh>((void**)(NativePtr + __PropertyOffset_DistanceFieldReplacementMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DistanceFieldReplacementMesh), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.MeshBuildSettings", ref _ScriptStructPtr);
	}

	public FMeshBuildSettings()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMeshBuildSettings(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMeshBuildSettings(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMeshBuildSettings(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMeshBuildSettings(Pointer, MemoryOwner);
	}
}
