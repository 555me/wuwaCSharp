using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.CapsuleComponent")]
[UnrealStructLayout(1600, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1600)]
public class UCapsuleComponent : UShapeComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.CapsuleComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CapsuleHalfHeight;

	internal static int __PropertyOffset_CapsuleRadius;

	public unsafe float CapsuleHalfHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CapsuleHalfHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CapsuleHalfHeight) = value;
		}
	}

	public unsafe float CapsuleRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CapsuleRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CapsuleRadius) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UCapsuleComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UCapsuleComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetCapsuleSize(float InRadius, float InHalfHeight, bool bUpdateOverlaps = true)
	{
		__SetCapsuleSize_Internal(NativePtr, InRadius, InHalfHeight, bUpdateOverlaps);
	}

	public void SetCapsuleRadius(float Radius, bool bUpdateOverlaps = true)
	{
		__SetCapsuleRadius_Internal(NativePtr, Radius, bUpdateOverlaps);
	}

	public void SetCapsuleHalfHeight(float HalfHeight, bool bUpdateOverlaps = true)
	{
		__SetCapsuleHalfHeight_Internal(NativePtr, HalfHeight, bUpdateOverlaps);
	}

	public unsafe void GetUnscaledCapsuleSize_WithoutHemisphere(ref float OutRadius, ref float OutHalfHeightWithoutHemisphere)
	{
		fixed (float* ptr = &OutRadius)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &OutHalfHeightWithoutHemisphere)
			{
				void* ptr4 = ptr3;
				__GetUnscaledCapsuleSize_WithoutHemisphere_Internal(NativePtr, ref OutRadius, ref OutHalfHeightWithoutHemisphere);
			}
		}
	}

	public unsafe void GetUnscaledCapsuleSize(ref float OutRadius, ref float OutHalfHeight)
	{
		fixed (float* ptr = &OutRadius)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &OutHalfHeight)
			{
				void* ptr4 = ptr3;
				__GetUnscaledCapsuleSize_Internal(NativePtr, ref OutRadius, ref OutHalfHeight);
			}
		}
	}

	public float GetUnscaledCapsuleRadius()
	{
		return __GetUnscaledCapsuleRadius_Internal(NativePtr);
	}

	public float GetUnscaledCapsuleHalfHeight_WithoutHemisphere()
	{
		return __GetUnscaledCapsuleHalfHeight_WithoutHemisphere_Internal(NativePtr);
	}

	public float GetUnscaledCapsuleHalfHeight()
	{
		return __GetUnscaledCapsuleHalfHeight_Internal(NativePtr);
	}

	public float GetShapeScale()
	{
		return __GetShapeScale_Internal(NativePtr);
	}

	public unsafe void GetScaledCapsuleSize_WithoutHemisphere(ref float OutRadius, ref float OutHalfHeightWithoutHemisphere)
	{
		fixed (float* ptr = &OutRadius)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &OutHalfHeightWithoutHemisphere)
			{
				void* ptr4 = ptr3;
				__GetScaledCapsuleSize_WithoutHemisphere_Internal(NativePtr, ref OutRadius, ref OutHalfHeightWithoutHemisphere);
			}
		}
	}

	public unsafe void GetScaledCapsuleSize(ref float OutRadius, ref float OutHalfHeight)
	{
		fixed (float* ptr = &OutRadius)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &OutHalfHeight)
			{
				void* ptr4 = ptr3;
				__GetScaledCapsuleSize_Internal(NativePtr, ref OutRadius, ref OutHalfHeight);
			}
		}
	}

	public float GetScaledCapsuleRadius()
	{
		return __GetScaledCapsuleRadius_Internal(NativePtr);
	}

	public float GetScaledCapsuleHalfHeight_WithoutHemisphere()
	{
		return __GetScaledCapsuleHalfHeight_WithoutHemisphere_Internal(NativePtr);
	}

	public float GetScaledCapsuleHalfHeight()
	{
		return __GetScaledCapsuleHalfHeight_Internal(NativePtr);
	}

	public double D_GetScaledCapsuleHalfHeight()
	{
		return __D_GetScaledCapsuleHalfHeight_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCapsuleSize_Internal(nint @this, float InRadius, float InHalfHeight, bool bUpdateOverlaps);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCapsuleRadius_Internal(nint @this, float Radius, bool bUpdateOverlaps);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCapsuleHalfHeight_Internal(nint @this, float HalfHeight, bool bUpdateOverlaps);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetUnscaledCapsuleSize_WithoutHemisphere_Internal(nint @this, ref float OutRadius, ref float OutHalfHeightWithoutHemisphere);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetUnscaledCapsuleSize_Internal(nint @this, ref float OutRadius, ref float OutHalfHeight);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetUnscaledCapsuleRadius_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetUnscaledCapsuleHalfHeight_WithoutHemisphere_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetUnscaledCapsuleHalfHeight_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetShapeScale_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetScaledCapsuleSize_WithoutHemisphere_Internal(nint @this, ref float OutRadius, ref float OutHalfHeightWithoutHemisphere);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetScaledCapsuleSize_Internal(nint @this, ref float OutRadius, ref float OutHalfHeight);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetScaledCapsuleRadius_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetScaledCapsuleHalfHeight_WithoutHemisphere_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetScaledCapsuleHalfHeight_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double __D_GetScaledCapsuleHalfHeight_Internal(nint @this);

	static UCapsuleComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.CapsuleComponent");
	}

	protected UCapsuleComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
