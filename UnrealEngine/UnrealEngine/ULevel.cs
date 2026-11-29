#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.Level")]
[UnrealStructLayout(2400, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2400)]
public class ULevel : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.Level";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OwningWorld;

	internal static int __PropertyOffset_LastWorldOrigin;

	internal static int __PropertyOffset_NumTextureStreamingUnbuiltComponents;

	internal static int __PropertyOffset_NumTextureStreamingDirtyResources;

	internal static int __PropertyOffset_NavListStart;

	internal static int __PropertyOffset_NavListEnd;

	internal static int __PropertyOffset_LightmapTotalSize;

	internal static int __PropertyOffset_ShadowmapTotalSize;

	internal static int __PropertyOffset_StaticNavigableGeometry;

	private TArray<FVector>? _StaticNavigableGeometry;

	internal static int __PropertyOffset_StreamingTextureGuids;

	private TArray<FGuid>? _StreamingTextureGuids;

	internal static int __PropertyOffset_LevelBuildDataId;

	internal static int __PropertyOffset_LightBuildLevelOffset;

	internal static int __PropertyOffset_bIsLightingScenario;

	internal static byte __PropertyMask_bIsLightingScenario;

	internal static int __PropertyOffset_bTextureStreamingRotationChanged;

	internal static byte __PropertyMask_bTextureStreamingRotationChanged;

	internal static int __PropertyOffset_bStaticComponentsRegisteredInStreamingManager;

	internal static byte __PropertyMask_bStaticComponentsRegisteredInStreamingManager;

	internal static int __PropertyOffset_bIsVisible;

	internal static byte __PropertyMask_bIsVisible;

	internal static int __PropertyOffset_bIsPartitioned;

	internal static byte __PropertyMask_bIsPartitioned;

	internal static int __PropertyOffset_bTickEvenPaused;

	internal static byte __PropertyMask_bTickEvenPaused;

	internal static int __PropertyOffset_WorldSettings;

	public unsafe UWorld? OwningWorld
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UWorld>((void**)(NativePtr + __PropertyOffset_OwningWorld));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_OwningWorld), value);
		}
	}

	public unsafe FIntVector LastWorldOrigin
	{
		get
		{
			return *(FIntVector*)(NativePtr + __PropertyOffset_LastWorldOrigin);
		}
		set
		{
			*(FIntVector*)(NativePtr + __PropertyOffset_LastWorldOrigin) = value;
		}
	}

	public unsafe int NumTextureStreamingUnbuiltComponents
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NumTextureStreamingUnbuiltComponents);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NumTextureStreamingUnbuiltComponents) = value;
		}
	}

	public unsafe int NumTextureStreamingDirtyResources
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NumTextureStreamingDirtyResources);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NumTextureStreamingDirtyResources) = value;
		}
	}

	public unsafe ANavigationObjectBase? NavListStart
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ANavigationObjectBase>((void**)(NativePtr + __PropertyOffset_NavListStart));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NavListStart), value);
		}
	}

	public unsafe ANavigationObjectBase? NavListEnd
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ANavigationObjectBase>((void**)(NativePtr + __PropertyOffset_NavListEnd));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NavListEnd), value);
		}
	}

	public unsafe float LightmapTotalSize
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LightmapTotalSize);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LightmapTotalSize) = value;
		}
	}

	public unsafe float ShadowmapTotalSize
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ShadowmapTotalSize);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ShadowmapTotalSize) = value;
		}
	}

	public TArray<FVector> StaticNavigableGeometry
	{
		get
		{
			FastCheckIsValid();
			return _StaticNavigableGeometry ?? (_StaticNavigableGeometry = new TArray<FVector>(NativePtr + __PropertyOffset_StaticNavigableGeometry, this));
		}
		set
		{
			StaticNavigableGeometry.CopyAssign(value);
		}
	}

	public TArray<FGuid> StreamingTextureGuids
	{
		get
		{
			FastCheckIsValid();
			return _StreamingTextureGuids ?? (_StreamingTextureGuids = new TArray<FGuid>(NativePtr + __PropertyOffset_StreamingTextureGuids, this));
		}
		set
		{
			StreamingTextureGuids.CopyAssign(value);
		}
	}

	public unsafe FGuid LevelBuildDataId
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_LevelBuildDataId);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_LevelBuildDataId) = value;
		}
	}

	public unsafe FIntVector LightBuildLevelOffset
	{
		get
		{
			return *(FIntVector*)(NativePtr + __PropertyOffset_LightBuildLevelOffset);
		}
		set
		{
			*(FIntVector*)(NativePtr + __PropertyOffset_LightBuildLevelOffset) = value;
		}
	}

	public unsafe bool bIsLightingScenario
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsLightingScenario) & __PropertyMask_bIsLightingScenario) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsLightingScenario) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsLightingScenario) & ~__PropertyMask_bIsLightingScenario) | (value ? __PropertyMask_bIsLightingScenario : 0));
		}
	}

	public unsafe bool bTextureStreamingRotationChanged
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bTextureStreamingRotationChanged) & __PropertyMask_bTextureStreamingRotationChanged) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bTextureStreamingRotationChanged) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bTextureStreamingRotationChanged) & ~__PropertyMask_bTextureStreamingRotationChanged) | (value ? __PropertyMask_bTextureStreamingRotationChanged : 0));
		}
	}

	public unsafe bool bStaticComponentsRegisteredInStreamingManager
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bStaticComponentsRegisteredInStreamingManager) & __PropertyMask_bStaticComponentsRegisteredInStreamingManager) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bStaticComponentsRegisteredInStreamingManager) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bStaticComponentsRegisteredInStreamingManager) & ~__PropertyMask_bStaticComponentsRegisteredInStreamingManager) | (value ? __PropertyMask_bStaticComponentsRegisteredInStreamingManager : 0));
		}
	}

	public unsafe bool bIsVisible
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsVisible) & __PropertyMask_bIsVisible) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsVisible) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsVisible) & ~__PropertyMask_bIsVisible) | (value ? __PropertyMask_bIsVisible : 0));
		}
	}

	public unsafe bool bIsPartitioned
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsPartitioned) & __PropertyMask_bIsPartitioned) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsPartitioned) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsPartitioned) & ~__PropertyMask_bIsPartitioned) | (value ? __PropertyMask_bIsPartitioned : 0));
		}
	}

	public unsafe bool bTickEvenPaused
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bTickEvenPaused) & __PropertyMask_bTickEvenPaused) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bTickEvenPaused) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bTickEvenPaused) & ~__PropertyMask_bTickEvenPaused) | (value ? __PropertyMask_bTickEvenPaused : 0));
		}
	}

	public unsafe AWorldSettings? WorldSettings
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AWorldSettings>((void**)(NativePtr + __PropertyOffset_WorldSettings));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_WorldSettings), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULevel()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULevel(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static ULevel()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.Level");
	}

	protected ULevel(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
