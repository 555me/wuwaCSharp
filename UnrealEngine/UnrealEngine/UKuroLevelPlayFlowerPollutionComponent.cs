#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroLevelPlayFlowerPollutionComponent")]
[UnrealStructLayout(640, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 640)]
public class UKuroLevelPlayFlowerPollutionComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroLevelPlayFlowerPollutionComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ObstaclePbDataIds;

	private TArray<int>? _ObstaclePbDataIds;

	internal static int __PropertyOffset_PointLights;

	private TMap<int, FKuroLevelPlayPointLight>? _PointLights;

	internal static int __PropertyOffset_SplineValues;

	private TMap<int, bool>? _SplineValues;

	internal static int __PropertyOffset_Consumer;

	internal static int __PropertyOffset_CircularPackingAlongSplinePrimaryDataAsset;

	internal static int __PropertyOffset_OnLightUpPointLight;

	private FLightUpPointLightSignature? _OnLightUpPointLight;

	internal static int __PropertyOffset_OnSplinePollutionStateChanged;

	private FSplinePollutionStateChangedSignature? _OnSplinePollutionStateChanged;

	internal static int __PropertyOffset_MaxFlowerRadius;

	internal static int __PropertyOffset_FlowerPartition;

	public TArray<int> ObstaclePbDataIds
	{
		get
		{
			FastCheckIsValid();
			return _ObstaclePbDataIds ?? (_ObstaclePbDataIds = new TArray<int>(NativePtr + __PropertyOffset_ObstaclePbDataIds, this));
		}
		set
		{
			ObstaclePbDataIds.CopyAssign(value);
		}
	}

	public TMap<int, FKuroLevelPlayPointLight> PointLights
	{
		get
		{
			FastCheckIsValid();
			return _PointLights ?? (_PointLights = new TMap<int, FKuroLevelPlayPointLight>(NativePtr + __PropertyOffset_PointLights, this));
		}
		set
		{
			PointLights.CopyAssign(value);
		}
	}

	public TMap<int, bool> SplineValues
	{
		get
		{
			FastCheckIsValid();
			return _SplineValues ?? (_SplineValues = new TMap<int, bool>(NativePtr + __PropertyOffset_SplineValues, this));
		}
		set
		{
			SplineValues.CopyAssign(value);
		}
	}

	public unsafe IKuroRenderingStampConsumer? Consumer
	{
		get
		{
			return (IKuroRenderingStampConsumer)BuiltinUtils.GetOrCreateUObjectByNativePointer(*(nint*)(NativePtr + __PropertyOffset_Consumer));
		}
		set
		{
			*(FScriptInterface*)(NativePtr + __PropertyOffset_Consumer) = new FScriptInterface(value, value?.InterfaceOffset() ?? 0);
		}
	}

	public unsafe UKuroLevelPlayCircularPackingAlongSplinePrimaryDataAsset? CircularPackingAlongSplinePrimaryDataAsset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroLevelPlayCircularPackingAlongSplinePrimaryDataAsset>((void**)(NativePtr + __PropertyOffset_CircularPackingAlongSplinePrimaryDataAsset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CircularPackingAlongSplinePrimaryDataAsset), value);
		}
	}

	public FLightUpPointLightSignature OnLightUpPointLight
	{
		get
		{
			FastCheckIsValid();
			return _OnLightUpPointLight ?? (_OnLightUpPointLight = new FLightUpPointLightSignature(NativePtr + __PropertyOffset_OnLightUpPointLight, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnLightUpPointLight, value?.NativePtr ?? 0);
		}
	}

	public FSplinePollutionStateChangedSignature OnSplinePollutionStateChanged
	{
		get
		{
			FastCheckIsValid();
			return _OnSplinePollutionStateChanged ?? (_OnSplinePollutionStateChanged = new FSplinePollutionStateChangedSignature(NativePtr + __PropertyOffset_OnSplinePollutionStateChanged, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnSplinePollutionStateChanged, value?.NativePtr ?? 0);
		}
	}

	public unsafe float MaxFlowerRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxFlowerRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxFlowerRadius) = value;
		}
	}

	public unsafe UGamePartition? FlowerPartition
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UGamePartition>((void**)(NativePtr + __PropertyOffset_FlowerPartition));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_FlowerPartition), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroLevelPlayFlowerPollutionComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroLevelPlayFlowerPollutionComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void Update()
	{
		__Update_Internal(NativePtr);
	}

	public bool IsPositionPolluted(double QueryRadius, in FVectorDouble Position)
	{
		return __IsPositionPolluted_Internal(NativePtr, QueryRadius, in Position);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Update_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPositionPolluted_Internal(nint @this, double QueryRadius, in FVectorDouble Position);

	static UKuroLevelPlayFlowerPollutionComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroLevelPlayFlowerPollutionComponent");
	}

	protected UKuroLevelPlayFlowerPollutionComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
