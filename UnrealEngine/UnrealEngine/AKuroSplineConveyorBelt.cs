#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroSplineConveyorBelt")]
[UnrealStructLayout(1432, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1432)]
public class AKuroSplineConveyorBelt : AKuroSplineCylinderTriggerActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroSplineConveyorBelt";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SplineComponent;

	internal static int __PropertyOffset_ConveryWidth;

	internal static int __PropertyOffset_ConveyorSpeed;

	internal static int __PropertyOffset_ConveyorAdsorbDistance;

	internal static int __PropertyOffset_ConveyorAdsorbSpeed;

	internal static int __PropertyOffset_bIsReverse;

	internal static int __PropertyOffset_IgnoreActorList;

	private TArray<AActor>? _IgnoreActorList;

	internal static int __PropertyOffset_ReverseTime;

	public unsafe USplineComponent? SplineComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USplineComponent>((void**)(NativePtr + __PropertyOffset_SplineComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SplineComponent), value);
		}
	}

	public unsafe float ConveryWidth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ConveryWidth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ConveryWidth) = value;
		}
	}

	public unsafe float ConveyorSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ConveyorSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ConveyorSpeed) = value;
		}
	}

	public unsafe float ConveyorAdsorbDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ConveyorAdsorbDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ConveyorAdsorbDistance) = value;
		}
	}

	public unsafe float ConveyorAdsorbSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ConveyorAdsorbSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ConveyorAdsorbSpeed) = value;
		}
	}

	public unsafe bool bIsReverse
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsReverse);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsReverse) = value;
		}
	}

	public TArray<AActor> IgnoreActorList
	{
		get
		{
			FastCheckIsValid();
			return _IgnoreActorList ?? (_IgnoreActorList = new TArray<AActor>(NativePtr + __PropertyOffset_IgnoreActorList, this));
		}
		set
		{
			IgnoreActorList.CopyAssign(value);
		}
	}

	public unsafe float ReverseTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ReverseTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ReverseTime) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroSplineConveyorBelt()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroSplineConveyorBelt(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void ToggleEnableConveyorBelt(bool Enable)
	{
		__ToggleEnableConveyorBelt_Internal(NativePtr, Enable);
	}

	public void SetConveyorTriggerZScale(float ZScale)
	{
		__SetConveyorTriggerZScale_Internal(NativePtr, ZScale);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ToggleEnableConveyorBelt_Internal(nint @this, bool Enable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetConveyorTriggerZScale_Internal(nint @this, float ZScale);

	static AKuroSplineConveyorBelt()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroSplineConveyorBelt");
	}

	protected AKuroSplineConveyorBelt(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
