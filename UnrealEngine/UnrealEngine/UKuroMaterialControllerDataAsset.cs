#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroMaterialControllerDataAsset")]
[UnrealStructLayout(3176, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 3176)]
public class UKuroMaterialControllerDataAsset : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroMaterialControllerDataAsset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bUseAbsoluteSpaceCurve;

	internal static int __PropertyOffset_CleanOriginEffect;

	internal static int __PropertyOffset_NeverBeCleanedByOthers;

	internal static int __PropertyOffset_HighPriority;

	internal static int __PropertyOffset_bReceiveLogicalTimeDilation;

	internal static int __PropertyOffset_ForceBattle;

	internal static int __PropertyOffset_ForceBattleMask;

	internal static int __PropertyOffset_ForceAlphaTest;

	internal static int __PropertyOffset_bAllowMaterialUnreverted;

	internal static int __PropertyOffset_bMaterialReplaceReceiveEffects;

	internal static int __PropertyOffset_ExtraBodyNames;

	private TArray<FName>? _ExtraBodyNames;

	internal static int __PropertyOffset_AlwaysApplyToExtraBodies;

	internal static int __PropertyOffset_SyncTargetNames;

	private TArray<FName>? _SyncTargetNames;

	internal static int __PropertyOffset_ReplaceMaterialMac;

	internal static int __PropertyOffset_bMatchMaterialIndex;

	internal static int __PropertyOffset_ReplaceBaseMaterials;

	private TArray<UMaterialInterface>? _ReplaceBaseMaterials;

	internal static int __PropertyOffset_ReplaceBaseMaterialsMobile;

	private TArray<UMaterialInterface>? _ReplaceBaseMaterialsMobile;

	internal static int __PropertyOffset_bUseBodyOpacity;

	internal static int __PropertyOffset_bUseXRay;

	public unsafe bool bUseAbsoluteSpaceCurve
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseAbsoluteSpaceCurve);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseAbsoluteSpaceCurve) = value;
		}
	}

	public unsafe bool CleanOriginEffect
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_CleanOriginEffect);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_CleanOriginEffect) = value;
		}
	}

	public unsafe bool NeverBeCleanedByOthers
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_NeverBeCleanedByOthers);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_NeverBeCleanedByOthers) = value;
		}
	}

	public unsafe bool HighPriority
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_HighPriority);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_HighPriority) = value;
		}
	}

	public unsafe bool bReceiveLogicalTimeDilation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bReceiveLogicalTimeDilation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bReceiveLogicalTimeDilation) = value;
		}
	}

	public unsafe bool ForceBattle
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ForceBattle);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ForceBattle) = value;
		}
	}

	public unsafe bool ForceBattleMask
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ForceBattleMask);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ForceBattleMask) = value;
		}
	}

	public unsafe bool ForceAlphaTest
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ForceAlphaTest);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ForceAlphaTest) = value;
		}
	}

	public unsafe bool bAllowMaterialUnreverted
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAllowMaterialUnreverted);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAllowMaterialUnreverted) = value;
		}
	}

	public unsafe bool bMaterialReplaceReceiveEffects
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bMaterialReplaceReceiveEffects);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bMaterialReplaceReceiveEffects) = value;
		}
	}

	public TArray<FName> ExtraBodyNames
	{
		get
		{
			FastCheckIsValid();
			return _ExtraBodyNames ?? (_ExtraBodyNames = new TArray<FName>(NativePtr + __PropertyOffset_ExtraBodyNames, this));
		}
		set
		{
			ExtraBodyNames.CopyAssign(value);
		}
	}

	public unsafe bool AlwaysApplyToExtraBodies
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_AlwaysApplyToExtraBodies);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_AlwaysApplyToExtraBodies) = value;
		}
	}

	public TArray<FName> SyncTargetNames
	{
		get
		{
			FastCheckIsValid();
			return _SyncTargetNames ?? (_SyncTargetNames = new TArray<FName>(NativePtr + __PropertyOffset_SyncTargetNames, this));
		}
		set
		{
			SyncTargetNames.CopyAssign(value);
		}
	}

	public unsafe UMaterialInterface? ReplaceMaterialMac
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_ReplaceMaterialMac));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ReplaceMaterialMac), value);
		}
	}

	public unsafe bool bMatchMaterialIndex
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bMatchMaterialIndex);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bMatchMaterialIndex) = value;
		}
	}

	public TArray<UMaterialInterface> ReplaceBaseMaterials
	{
		get
		{
			FastCheckIsValid();
			return _ReplaceBaseMaterials ?? (_ReplaceBaseMaterials = new TArray<UMaterialInterface>(NativePtr + __PropertyOffset_ReplaceBaseMaterials, this));
		}
		set
		{
			ReplaceBaseMaterials.CopyAssign(value);
		}
	}

	public TArray<UMaterialInterface> ReplaceBaseMaterialsMobile
	{
		get
		{
			FastCheckIsValid();
			return _ReplaceBaseMaterialsMobile ?? (_ReplaceBaseMaterialsMobile = new TArray<UMaterialInterface>(NativePtr + __PropertyOffset_ReplaceBaseMaterialsMobile, this));
		}
		set
		{
			ReplaceBaseMaterialsMobile.CopyAssign(value);
		}
	}

	public unsafe bool bUseBodyOpacity
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseBodyOpacity);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseBodyOpacity) = value;
		}
	}

	public unsafe bool bUseXRay
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseXRay);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseXRay) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroMaterialControllerDataAsset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroMaterialControllerDataAsset(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void ResetDataCache(bool bForce = false)
	{
		__ResetDataCache_Internal(NativePtr, bForce);
	}

	public bool IsDataCacheValid()
	{
		return __IsDataCacheValid_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetDataCache_Internal(nint @this, bool bForce);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsDataCacheValid_Internal(nint @this);

	static UKuroMaterialControllerDataAsset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroMaterialControllerDataAsset");
	}

	protected UKuroMaterialControllerDataAsset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
