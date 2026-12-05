#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.HexagonConsumer")]
[UnrealStructLayout(1696, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1696)]
public class AHexagonConsumer : AFSRayCastingActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.HexagonConsumer";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Root;

	internal static int __PropertyOffset_RenderTarget;

	internal static int __PropertyOffset_Center;

	internal static int __PropertyOffset_Color;

	internal static int __PropertyOffset_ActorCenterWorld;

	internal static int __PropertyOffset_NewPointWorld;

	internal static int __PropertyOffset_RayCount;

	internal static int __PropertyOffset_RayLengths;

	private TArray<float>? _RayLengths;

	internal static int __PropertyOffset_MaxDis;

	internal static int __PropertyOffset_Dirs;

	private TArray<FVector>? _Dirs;

	internal static int __PropertyOffset_renderOrder;

	internal static int __PropertyOffset_bUseDistanceBasedRenderOrder;

	internal static int __PropertyOffset_MaxColor;

	internal static int __PropertyOffset_FadeRate;

	private static nint __afterBeginPlay_NativeFunctionPtr;

	public unsafe USceneComponent? Root
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_Root));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Root), value);
		}
	}

	public unsafe UTextureRenderTarget2D? RenderTarget
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(NativePtr + __PropertyOffset_RenderTarget));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RenderTarget), value);
		}
	}

	public unsafe FVector2D Center
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_Center);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_Center) = value;
		}
	}

	public unsafe FLinearColor Color
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_Color);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_Color) = value;
		}
	}

	public unsafe FVector ActorCenterWorld
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_ActorCenterWorld);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_ActorCenterWorld) = value;
		}
	}

	public unsafe FVector NewPointWorld
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_NewPointWorld);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_NewPointWorld) = value;
		}
	}

	public unsafe int RayCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_RayCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_RayCount) = value;
		}
	}

	public TArray<float> RayLengths
	{
		get
		{
			FastCheckIsValid();
			return _RayLengths ?? (_RayLengths = new TArray<float>(NativePtr + __PropertyOffset_RayLengths, this));
		}
		set
		{
			RayLengths.CopyAssign(value);
		}
	}

	public unsafe float MaxDis
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxDis);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxDis) = value;
		}
	}

	public TArray<FVector> Dirs
	{
		get
		{
			FastCheckIsValid();
			return _Dirs ?? (_Dirs = new TArray<FVector>(NativePtr + __PropertyOffset_Dirs, this));
		}
		set
		{
			Dirs.CopyAssign(value);
		}
	}

	public unsafe int renderOrder
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_renderOrder);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_renderOrder) = value;
		}
	}

	public unsafe bool bUseDistanceBasedRenderOrder
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseDistanceBasedRenderOrder);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseDistanceBasedRenderOrder) = value;
		}
	}

	public unsafe FLinearColor MaxColor
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_MaxColor);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_MaxColor) = value;
		}
	}

	public unsafe float FadeRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FadeRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FadeRate) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AHexagonConsumer()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AHexagonConsumer(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe void afterBeginPlay()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __afterBeginPlay_NativeFunctionPtr, null);
	}

	static AHexagonConsumer()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.HexagonConsumer");
	}

	protected AHexagonConsumer(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
