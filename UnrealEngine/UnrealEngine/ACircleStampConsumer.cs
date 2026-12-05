using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.CircleStampConsumer")]
[UnrealStructLayout(1584, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1584)]
public class ACircleStampConsumer : AKuroBPActor, IUnrealUObject, IUnrealObject, IKuroRenderingStampConsumer, IUnrealNativeInterface, IUnrealInterface
{
	internal static int __InterfaceOffset_IKuroRenderingStampConsumer;

	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.CircleStampConsumer";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RTWorldCenter;

	internal static int __PropertyOffset_RTWorldRadius;

	internal static int __PropertyOffset_RenderTarget;

	internal static int __PropertyOffset_RenderTargetSizeX;

	internal static int __PropertyOffset_RenderTargetSizeY;

	internal static int __PropertyOffset_ClearColor;

	internal static int __PropertyOffset_bAutoFadeOnValueChange;

	internal static int __PropertyOffset_DefaultFadeDuration;

	internal static int __PropertyOffset_Root;

	public unsafe FVectorDouble RTWorldCenter
	{
		get
		{
			return *(FVectorDouble*)(NativePtr + __PropertyOffset_RTWorldCenter);
		}
		set
		{
			*(FVectorDouble*)(NativePtr + __PropertyOffset_RTWorldCenter) = value;
		}
	}

	public unsafe float RTWorldRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RTWorldRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RTWorldRadius) = value;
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

	public unsafe int RenderTargetSizeX
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_RenderTargetSizeX);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_RenderTargetSizeX) = value;
		}
	}

	public unsafe int RenderTargetSizeY
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_RenderTargetSizeY);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_RenderTargetSizeY) = value;
		}
	}

	public unsafe FLinearColor ClearColor
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_ClearColor);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_ClearColor) = value;
		}
	}

	public unsafe bool bAutoFadeOnValueChange
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAutoFadeOnValueChange);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAutoFadeOnValueChange) = value;
		}
	}

	public unsafe float DefaultFadeDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DefaultFadeDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DefaultFadeDuration) = value;
		}
	}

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

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	int IKuroRenderingStampConsumer.InterfaceOffset()
	{
		return __InterfaceOffset_IKuroRenderingStampConsumer;
	}

	public ACircleStampConsumer()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ACircleStampConsumer(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetRenderTargetWorldRadius(float InRadius)
	{
		__SetRenderTargetWorldRadius_Internal(NativePtr, InRadius);
	}

	public void SetRenderTargetWorldCenter(in FVectorDouble InCenter)
	{
		__SetRenderTargetWorldCenter_Internal(NativePtr, in InCenter);
	}

	public void SetRenderTargetSize(int InSizeX, int InSizeY)
	{
		__SetRenderTargetSize_Internal(NativePtr, InSizeX, InSizeY);
	}

	public void SetRenderTarget(UTextureRenderTarget2D? InRenderTarget)
	{
		__SetRenderTarget_Internal(NativePtr, InRenderTarget?.NativePtr ?? IntPtr.Zero);
	}

	public void SetClearColor(in FLinearColor InClearColor)
	{
		__SetClearColor_Internal(NativePtr, in InClearColor);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRenderTargetWorldRadius_Internal(nint @this, float InRadius);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRenderTargetWorldCenter_Internal(nint @this, in FVectorDouble InCenter);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRenderTargetSize_Internal(nint @this, int InSizeX, int InSizeY);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRenderTarget_Internal(nint @this, nint InRenderTarget);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetClearColor_Internal(nint @this, in FLinearColor InClearColor);

	static ACircleStampConsumer()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.CircleStampConsumer");
	}

	protected ACircleStampConsumer(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	void IKuroRenderingStampConsumer.SetRenderTargetWorldCenter(in FVectorDouble InCenter)
	{
		SetRenderTargetWorldCenter(in InCenter);
	}

	void IKuroRenderingStampConsumer.SetClearColor(in FLinearColor InClearColor)
	{
		SetClearColor(in InClearColor);
	}
}
