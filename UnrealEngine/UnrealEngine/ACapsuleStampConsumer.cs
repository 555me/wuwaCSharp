using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.CapsuleStampConsumer")]
[UnrealStructLayout(1592, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1592)]
public class ACapsuleStampConsumer : AKuroBPEditorTickActor, IUnrealUObject, IUnrealObject, IKuroRenderingStampConsumer, IUnrealNativeInterface, IUnrealInterface
{
	internal static int __InterfaceOffset_IKuroRenderingStampConsumer;

	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.CapsuleStampConsumer";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RTWorldCenter;

	internal static int __PropertyOffset_RTWorldRadius;

	internal static int __PropertyOffset_RenderTarget;

	internal static int __PropertyOffset_bOnlyDrawWhenDirty;

	internal static int __PropertyOffset_bEnableSmoothing;

	internal static int __PropertyOffset_SmoothingSpeed;

	internal static int __PropertyOffset_bValueOnlySmoothing;

	internal static int __PropertyOffset_bSpreadWhenUseEndValues;

	internal static int __PropertyOffset_SpreadSpeed;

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

	public unsafe bool bOnlyDrawWhenDirty
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOnlyDrawWhenDirty);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOnlyDrawWhenDirty) = value;
		}
	}

	public unsafe bool bEnableSmoothing
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableSmoothing);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableSmoothing) = value;
		}
	}

	public unsafe float SmoothingSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SmoothingSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SmoothingSpeed) = value;
		}
	}

	public unsafe bool bValueOnlySmoothing
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bValueOnlySmoothing);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bValueOnlySmoothing) = value;
		}
	}

	public unsafe bool bSpreadWhenUseEndValues
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSpreadWhenUseEndValues);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSpreadWhenUseEndValues) = value;
		}
	}

	public unsafe float SpreadSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpreadSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpreadSpeed) = value;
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

	public ACapsuleStampConsumer()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ACapsuleStampConsumer(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SnapToTargetAndDrawOnce(bool bFlush = false)
	{
		__SnapToTargetAndDrawOnce_Internal(NativePtr, bFlush);
	}

	public void SetTargetPoints(in TArray<FVectorDouble>? Points, float RadiusWorld, float Value = 1f, float SoftEdgeWidthWorld = 0f)
	{
		__SetTargetPoints_Internal(NativePtr, (Points ?? new TArray<FVectorDouble>()).NativePtr, RadiusWorld, Value, SoftEdgeWidthWorld);
	}

	public void SetTargetPoint(FVectorDouble Point, float RadiusWorld, float Value = 1f, float SoftEdgeWidthWorld = 0f)
	{
		__SetTargetPoint_Internal(NativePtr, Point, RadiusWorld, Value, SoftEdgeWidthWorld);
	}

	public void PushCapsules()
	{
		__PushCapsules_Internal(NativePtr);
	}

	public void MarkCapsulesDirty()
	{
		__MarkCapsulesDirty_Internal(NativePtr);
	}

	public void DrawOnce()
	{
		__DrawOnce_Internal(NativePtr);
	}

	public void ClearRT()
	{
		__ClearRT_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SnapToTargetAndDrawOnce_Internal(nint @this, bool bFlush);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTargetPoints_Internal(nint @this, nint Points, float RadiusWorld, float Value, float SoftEdgeWidthWorld);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTargetPoint_Internal(nint @this, FVectorDouble Point, float RadiusWorld, float Value, float SoftEdgeWidthWorld);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PushCapsules_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MarkCapsulesDirty_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DrawOnce_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearRT_Internal(nint @this);

	static ACapsuleStampConsumer()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.CapsuleStampConsumer");
	}

	protected ACapsuleStampConsumer(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
