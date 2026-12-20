using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.StreamableRenderAsset")]
[UnrealStructLayout(2672, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2672)]
public abstract class UStreamableRenderAsset : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.StreamableRenderAsset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ForceMipLevelsToBeResidentTimestamp;

	internal static int __PropertyOffset_NumCinematicMipLevels;

	internal static int __PropertyOffset_KuroRuntimeLODBias_PackedData;

	internal static int __PropertyOffset_KuroRuntimeLODBias_PackedData2;

	internal static int __PropertyOffset_KuroKeepRequireMipDurationWhenInit;

	internal static int __PropertyOffset_StreamingIndex;

	internal static int __PropertyOffset_CachedCombinedLODBias;

	internal static int __PropertyOffset_NeverStream;

	internal static byte __PropertyMask_NeverStream;

	internal static int __PropertyOffset_bGlobalForceMipLevelsToBeResident;

	internal static byte __PropertyMask_bGlobalForceMipLevelsToBeResident;

	internal static int __PropertyOffset_bHasStreamingUpdatePending;

	internal static byte __PropertyMask_bHasStreamingUpdatePending;

	internal static int __PropertyOffset_bForceMiplevelsToBeResident;

	internal static byte __PropertyMask_bForceMiplevelsToBeResident;

	internal static int __PropertyOffset_bIgnoreStreamingMipBias;

	internal static byte __PropertyMask_bIgnoreStreamingMipBias;

	internal static int __PropertyOffset_bUseCinematicMipLevels;

	internal static byte __PropertyMask_bUseCinematicMipLevels;

	public unsafe double ForceMipLevelsToBeResidentTimestamp
	{
		get
		{
			return *(double*)(NativePtr + __PropertyOffset_ForceMipLevelsToBeResidentTimestamp);
		}
		set
		{
			*(double*)(NativePtr + __PropertyOffset_ForceMipLevelsToBeResidentTimestamp) = value;
		}
	}

	public unsafe int NumCinematicMipLevels
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NumCinematicMipLevels);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NumCinematicMipLevels) = value;
		}
	}

	public unsafe long KuroRuntimeLODBias_PackedData
	{
		get
		{
			return *(long*)(NativePtr + __PropertyOffset_KuroRuntimeLODBias_PackedData);
		}
		set
		{
			*(long*)(NativePtr + __PropertyOffset_KuroRuntimeLODBias_PackedData) = value;
		}
	}

	public unsafe long KuroRuntimeLODBias_PackedData2
	{
		get
		{
			return *(long*)(NativePtr + __PropertyOffset_KuroRuntimeLODBias_PackedData2);
		}
		set
		{
			*(long*)(NativePtr + __PropertyOffset_KuroRuntimeLODBias_PackedData2) = value;
		}
	}

	public unsafe float KuroKeepRequireMipDurationWhenInit
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroKeepRequireMipDurationWhenInit);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroKeepRequireMipDurationWhenInit) = value;
		}
	}

	public unsafe int StreamingIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StreamingIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StreamingIndex) = value;
		}
	}

	public unsafe int CachedCombinedLODBias
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CachedCombinedLODBias);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CachedCombinedLODBias) = value;
		}
	}

	public unsafe bool NeverStream
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_NeverStream) & __PropertyMask_NeverStream) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_NeverStream) = (byte)((*(byte*)(NativePtr + __PropertyOffset_NeverStream) & ~__PropertyMask_NeverStream) | (value ? __PropertyMask_NeverStream : 0));
		}
	}

	public unsafe bool bGlobalForceMipLevelsToBeResident
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bGlobalForceMipLevelsToBeResident) & __PropertyMask_bGlobalForceMipLevelsToBeResident) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bGlobalForceMipLevelsToBeResident) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bGlobalForceMipLevelsToBeResident) & ~__PropertyMask_bGlobalForceMipLevelsToBeResident) | (value ? __PropertyMask_bGlobalForceMipLevelsToBeResident : 0));
		}
	}

	public unsafe bool bHasStreamingUpdatePending
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHasStreamingUpdatePending) & __PropertyMask_bHasStreamingUpdatePending) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHasStreamingUpdatePending) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHasStreamingUpdatePending) & ~__PropertyMask_bHasStreamingUpdatePending) | (value ? __PropertyMask_bHasStreamingUpdatePending : 0));
		}
	}

	public unsafe bool bForceMiplevelsToBeResident
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForceMiplevelsToBeResident) & __PropertyMask_bForceMiplevelsToBeResident) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForceMiplevelsToBeResident) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForceMiplevelsToBeResident) & ~__PropertyMask_bForceMiplevelsToBeResident) | (value ? __PropertyMask_bForceMiplevelsToBeResident : 0));
		}
	}

	public unsafe bool bIgnoreStreamingMipBias
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIgnoreStreamingMipBias) & __PropertyMask_bIgnoreStreamingMipBias) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIgnoreStreamingMipBias) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIgnoreStreamingMipBias) & ~__PropertyMask_bIgnoreStreamingMipBias) | (value ? __PropertyMask_bIgnoreStreamingMipBias : 0));
		}
	}

	public unsafe bool bUseCinematicMipLevels
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseCinematicMipLevels) & __PropertyMask_bUseCinematicMipLevels) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseCinematicMipLevels) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseCinematicMipLevels) & ~__PropertyMask_bUseCinematicMipLevels) | (value ? __PropertyMask_bUseCinematicMipLevels : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetKuroStreamingQualityLevel(int InQualityLevel);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetKuroStreamingLevelState(int InLevelState);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector4 GetStreamingRenderAssetsInfo();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector4 GetStreamingPoolInfo();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector4 GetStreamingExtendedBudgetInfo();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector4 GetStreamingBudgetInfo();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetKuroStreamingRuntimeLODBiasDeviceMappingIndices(int QualityLevel0 = 0, int QualityLevel1 = 1, int QualityLevel2 = 2, int QualityLevel3 = 3, int QualityLevel4 = 3, int QualityLevel5 = 4);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetKuroStreamingQualityLevel();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetKuroStreamingLevelState();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int EncodeStreamingLODBiasMapping(int QualityLevel0 = 0, int QualityLevel1 = 1, int QualityLevel2 = 2, int QualityLevel3 = 3, int QualityLevel4 = 4);

	static UStreamableRenderAsset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.StreamableRenderAsset");
	}

	protected UStreamableRenderAsset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UStreamableRenderAsset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
