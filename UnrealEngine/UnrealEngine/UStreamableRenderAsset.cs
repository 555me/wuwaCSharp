using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.StreamableRenderAsset")]
[UnrealStructLayout(2664, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2664)]
public abstract class UStreamableRenderAsset : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetKuroStreamingQualityLevel_FunctionParams
	{
		[FieldOffset(0)]
		public int InQualityLevel;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetKuroStreamingLevelState_FunctionParams
	{
		[FieldOffset(0)]
		public int InLevelState;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetStreamingRenderAssetsInfo_FunctionParams
	{
		[FieldOffset(0)]
		public FVector4 __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetStreamingPoolInfo_FunctionParams
	{
		[FieldOffset(0)]
		public FVector4 __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetStreamingExtendedBudgetInfo_FunctionParams
	{
		[FieldOffset(0)]
		public FVector4 __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetStreamingBudgetInfo_FunctionParams
	{
		[FieldOffset(0)]
		public FVector4 __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 28)]
	protected ref struct __GetKuroStreamingRuntimeLODBiasDeviceMappingIndices_FunctionParams
	{
		[FieldOffset(0)]
		public int QualityLevel0;

		[FieldOffset(4)]
		public int QualityLevel1;

		[FieldOffset(8)]
		public int QualityLevel2;

		[FieldOffset(12)]
		public int QualityLevel3;

		[FieldOffset(16)]
		public int QualityLevel4;

		[FieldOffset(20)]
		public int QualityLevel5;

		[FieldOffset(24)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetKuroStreamingQualityLevel_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetKuroStreamingLevelState_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __EncodeStreamingLODBiasMapping_FunctionParams
	{
		[FieldOffset(0)]
		public int QualityLevel0;

		[FieldOffset(4)]
		public int QualityLevel1;

		[FieldOffset(8)]
		public int QualityLevel2;

		[FieldOffset(12)]
		public int QualityLevel3;

		[FieldOffset(16)]
		public int QualityLevel4;

		[FieldOffset(20)]
		public int __Result;
	}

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

	private static nint __SetKuroStreamingQualityLevel_NativeFunctionPtr;

	private static nint __SetKuroStreamingLevelState_NativeFunctionPtr;

	private static nint __GetStreamingRenderAssetsInfo_NativeFunctionPtr;

	private static nint __GetStreamingPoolInfo_NativeFunctionPtr;

	private static nint __GetStreamingExtendedBudgetInfo_NativeFunctionPtr;

	private static nint __GetStreamingBudgetInfo_NativeFunctionPtr;

	private static nint __GetKuroStreamingRuntimeLODBiasDeviceMappingIndices_NativeFunctionPtr;

	private static nint __GetKuroStreamingQualityLevel_NativeFunctionPtr;

	private static nint __GetKuroStreamingLevelState_NativeFunctionPtr;

	private static nint __EncodeStreamingLODBiasMapping_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe static void SetKuroStreamingQualityLevel(int InQualityLevel)
	{
		__SetKuroStreamingQualityLevel_FunctionParams* ptr = (__SetKuroStreamingQualityLevel_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetKuroStreamingQualityLevel_NativeFunctionPtr, ptr);
		ptr->InQualityLevel = InQualityLevel;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetKuroStreamingQualityLevel_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetKuroStreamingLevelState(int InLevelState)
	{
		__SetKuroStreamingLevelState_FunctionParams* ptr = (__SetKuroStreamingLevelState_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetKuroStreamingLevelState_NativeFunctionPtr, ptr);
		ptr->InLevelState = InLevelState;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetKuroStreamingLevelState_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static FVector4 GetStreamingRenderAssetsInfo()
	{
		__GetStreamingRenderAssetsInfo_FunctionParams* ptr = (__GetStreamingRenderAssetsInfo_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStreamingRenderAssetsInfo_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetStreamingRenderAssetsInfo_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static FVector4 GetStreamingPoolInfo()
	{
		__GetStreamingPoolInfo_FunctionParams* ptr = (__GetStreamingPoolInfo_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStreamingPoolInfo_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetStreamingPoolInfo_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static FVector4 GetStreamingExtendedBudgetInfo()
	{
		__GetStreamingExtendedBudgetInfo_FunctionParams* ptr = (__GetStreamingExtendedBudgetInfo_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStreamingExtendedBudgetInfo_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetStreamingExtendedBudgetInfo_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static FVector4 GetStreamingBudgetInfo()
	{
		__GetStreamingBudgetInfo_FunctionParams* ptr = (__GetStreamingBudgetInfo_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStreamingBudgetInfo_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetStreamingBudgetInfo_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static int GetKuroStreamingRuntimeLODBiasDeviceMappingIndices(int QualityLevel0 = 0, int QualityLevel1 = 1, int QualityLevel2 = 2, int QualityLevel3 = 3, int QualityLevel4 = 3, int QualityLevel5 = 4)
	{
		__GetKuroStreamingRuntimeLODBiasDeviceMappingIndices_FunctionParams* ptr = (__GetKuroStreamingRuntimeLODBiasDeviceMappingIndices_FunctionParams*)(((long)stackalloc byte[43] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetKuroStreamingRuntimeLODBiasDeviceMappingIndices_NativeFunctionPtr, ptr);
		ptr->QualityLevel0 = QualityLevel0;
		ptr->QualityLevel1 = QualityLevel1;
		ptr->QualityLevel2 = QualityLevel2;
		ptr->QualityLevel3 = QualityLevel3;
		ptr->QualityLevel4 = QualityLevel4;
		ptr->QualityLevel5 = QualityLevel5;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetKuroStreamingRuntimeLODBiasDeviceMappingIndices_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static int GetKuroStreamingQualityLevel()
	{
		__GetKuroStreamingQualityLevel_FunctionParams* ptr = (__GetKuroStreamingQualityLevel_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetKuroStreamingQualityLevel_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetKuroStreamingQualityLevel_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static int GetKuroStreamingLevelState()
	{
		__GetKuroStreamingLevelState_FunctionParams* ptr = (__GetKuroStreamingLevelState_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetKuroStreamingLevelState_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetKuroStreamingLevelState_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static int EncodeStreamingLODBiasMapping(int QualityLevel0 = 0, int QualityLevel1 = 1, int QualityLevel2 = 2, int QualityLevel3 = 3, int QualityLevel4 = 4)
	{
		__EncodeStreamingLODBiasMapping_FunctionParams* ptr = (__EncodeStreamingLODBiasMapping_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__EncodeStreamingLODBiasMapping_NativeFunctionPtr, ptr);
		ptr->QualityLevel0 = QualityLevel0;
		ptr->QualityLevel1 = QualityLevel1;
		ptr->QualityLevel2 = QualityLevel2;
		ptr->QualityLevel3 = QualityLevel3;
		ptr->QualityLevel4 = QualityLevel4;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __EncodeStreamingLODBiasMapping_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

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
