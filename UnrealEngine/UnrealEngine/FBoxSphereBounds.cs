using System;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 28)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(28, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 28)]
[UnrealObjectPath("/Script/CoreUObject.BoxSphereBounds")]
public struct FBoxSphereBounds : IEquatable<FBoxSphereBounds>, IEqualityOperators<FBoxSphereBounds, FBoxSphereBounds, bool>, IUnrealScriptStruct
{
	public static readonly FBoxSphereBounds Empty = new FBoxSphereBounds();

	[FieldOffset(0)]
	public FVector Origin;

	[FieldOffset(12)]
	public FVector BoxExtent;

	[FieldOffset(24)]
	public float SphereRadius;

	public const string __ObjectPath = "/Script/CoreUObject.BoxSphereBounds";

	private static nint _ScriptStructPtr;

	public FBoxSphereBounds()
	{
		Origin = default;
		BoxExtent = default;
		SphereRadius = 0f;
	}

	public FBoxSphereBounds(FVector[] points)
		: this(points.AsSpan())
	{
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FBoxSphereBounds fBoxSphereBounds)
		{
			return this == fBoxSphereBounds;
		}
		return false;
	}

	public readonly bool Equals(FBoxSphereBounds other)
	{
		return this == other;
	}

	public override readonly int GetHashCode()
	{
		return HashCode.Combine(Origin, BoxExtent, SphereRadius);
	}

	public override readonly string ToString()
	{
		return $"Origin={Origin}, BoxExtent=({BoxExtent}), SphereRadius={SphereRadius}";
	}

	[Conditional("ENABLE_NAN_DIAGNOSTIC")]
	public void DiagnosticCheckNaN()
	{
		if (!SharpherealAssert.Ensure(!Origin.ContainsNaN(), "Origin contains NaN: {0}", Origin))
		{
			Origin = FVector.ZeroVector;
		}
		if (!SharpherealAssert.Ensure(!BoxExtent.ContainsNaN(), "BoxExtent contains NaN: {0}", BoxExtent))
		{
			BoxExtent = FVector.ZeroVector;
		}
		if (!SharpherealAssert.Ensure(!float.IsNaN(SphereRadius) && float.IsFinite(SphereRadius), "SphereRadius contains NaN: {0}", SphereRadius))
		{
			SphereRadius = 0f;
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBoxSphereBounds Internal_Ctor_FBox(in FBox box);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBoxSphereBounds Internal_Ctor_FSphere(in FSphere s);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBoxSphereBounds Internal_Ctor_FBox_FSphere(in FBox box, in FSphere s);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBoxSphereBounds Internal_Ctor_FVector_FVector_float(in FVector origin, in FVector extent, float radius);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FBoxSphereBounds Internal_Ctor_FVectorArr(FVector* data, int num);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Eq(in FBoxSphereBounds a, in FBoxSphereBounds b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_NotEq(in FBoxSphereBounds a, in FBoxSphereBounds b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_ContainsNaN(in FBoxSphereBounds a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBoxSphereBounds Internal_Add_FBoxSphereBounds(in FBoxSphereBounds a, in FBoxSphereBounds b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBoxSphereBounds Internal_Mul_float(in FBoxSphereBounds a, float f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_ComputeSquaredDistanceFromBoxToPoint(in FBoxSphereBounds a, in FVector v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_SpheresIntersect(in FBoxSphereBounds a, in FBoxSphereBounds b, float tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_BoxesIntersect(in FBoxSphereBounds a, in FBoxSphereBounds b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox Internal_GetBox(in FBoxSphereBounds a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetBoxExtrema(in FBoxSphereBounds a, uint u);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FSphere Internal_GetSphere(in FBoxSphereBounds a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBoxSphereBounds Internal_ExpandBy(in FBoxSphereBounds a, float fAbs);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBoxSphereBounds Internal_TransformBy_FMatrix(in FBoxSphereBounds a, in FMatrix m);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBoxSphereBounds Internal_TransformBy_FTransform(in FBoxSphereBounds a, in FTransform tf);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBoxSphereBounds Internal_Union(in FBoxSphereBounds a, in FBoxSphereBounds b);

	public unsafe FBoxSphereBounds(in FBox box)
	{
		fixed (FBoxSphereBounds* ptr = &this)
		{
			fixed (FBox* ptr2 = &box)
			{
				this = Internal_Ctor_FBox(in box);
			}
		}
	}

	public unsafe FBoxSphereBounds(in FSphere sphere)
	{
		fixed (FBoxSphereBounds* ptr = &this)
		{
			fixed (FSphere* ptr2 = &sphere)
			{
				this = Internal_Ctor_FSphere(in sphere);
			}
		}
	}

	public unsafe FBoxSphereBounds(in FBox box, in FSphere sphere)
	{
		fixed (FBoxSphereBounds* ptr = &this)
		{
			fixed (FBox* ptr2 = &box)
			{
				fixed (FSphere* ptr3 = &sphere)
				{
					this = Internal_Ctor_FBox_FSphere(in box, in sphere);
				}
			}
		}
	}

	public FBoxSphereBounds(in FVector inOrigin, in FVector inBoxExtent, float inSphereRadius)
	{
		Origin = inOrigin;
		BoxExtent = inBoxExtent;
		SphereRadius = inSphereRadius;
	}

	public unsafe FBoxSphereBounds(Span<FVector> points)
	{
		fixed (FBoxSphereBounds* ptr = &this)
		{
			fixed (FVector* data = points)
			{
				this = Internal_Ctor_FVectorArr(data, points.Length);
			}
		}
	}

	public static bool operator ==(FBoxSphereBounds left, FBoxSphereBounds right)
	{
		return Internal_Eq(in left, in right);
	}

	public static bool operator !=(FBoxSphereBounds left, FBoxSphereBounds right)
	{
		return Internal_NotEq(in left, in right);
	}

	public unsafe readonly bool ContainsNaN()
	{
		fixed (FBoxSphereBounds* ptr = &this)
		{
			return Internal_ContainsNaN(this);
		}
	}

	public unsafe static FBoxSphereBounds operator +(in FBoxSphereBounds a, in FBoxSphereBounds b)
	{
		fixed (FBoxSphereBounds* ptr = &a)
		{
			fixed (FBoxSphereBounds* ptr2 = &b)
			{
				return Internal_Add_FBoxSphereBounds(in a, in b);
			}
		}
	}

	public unsafe static FBoxSphereBounds operator *(in FBoxSphereBounds a, float scale)
	{
		fixed (FBoxSphereBounds* ptr = &a)
		{
			return Internal_Mul_float(in a, scale);
		}
	}

	public unsafe readonly float ComputeSquaredDistanceFromBoxToPoint(in FVector point)
	{
		fixed (FBoxSphereBounds* ptr = &this)
		{
			fixed (FVector* ptr2 = &point)
			{
				return Internal_ComputeSquaredDistanceFromBoxToPoint(this, in point);
			}
		}
	}

	public unsafe static bool SpheresIntersect(in FBoxSphereBounds a, in FBoxSphereBounds b, float tolerance = 0.0001f)
	{
		fixed (FBoxSphereBounds* ptr = &a)
		{
			fixed (FBoxSphereBounds* ptr2 = &b)
			{
				return Internal_SpheresIntersect(in a, in b, tolerance);
			}
		}
	}

	public unsafe static bool BoxesIntersect(in FBoxSphereBounds a, in FBoxSphereBounds b)
	{
		fixed (FBoxSphereBounds* ptr = &a)
		{
			fixed (FBoxSphereBounds* ptr2 = &b)
			{
				return Internal_BoxesIntersect(in a, in b);
			}
		}
	}

	public unsafe readonly FBox GetBox()
	{
		fixed (FBoxSphereBounds* ptr = &this)
		{
			return Internal_GetBox(this);
		}
	}

	public unsafe readonly FVector GetBoxExtrema(uint extrema)
	{
		fixed (FBoxSphereBounds* ptr = &this)
		{
			return Internal_GetBoxExtrema(this, extrema);
		}
	}

	public unsafe readonly FSphere GetSphere()
	{
		fixed (FBoxSphereBounds* ptr = &this)
		{
			return Internal_GetSphere(this);
		}
	}

	public unsafe readonly FBoxSphereBounds ExpandBy(float amount)
	{
		fixed (FBoxSphereBounds* ptr = &this)
		{
			return Internal_ExpandBy(this, amount);
		}
	}

	public unsafe readonly FBoxSphereBounds TransformBy(in FMatrix matrix)
	{
		fixed (FBoxSphereBounds* ptr = &this)
		{
			fixed (FMatrix* ptr2 = &matrix)
			{
				return Internal_TransformBy_FMatrix(this, in matrix);
			}
		}
	}

	public unsafe readonly FBoxSphereBounds TransformBy(in FTransform transform)
	{
		fixed (FBoxSphereBounds* ptr = &this)
		{
			fixed (FTransform* ptr2 = &transform)
			{
				return Internal_TransformBy_FTransform(this, in transform);
			}
		}
	}

	public unsafe static FBoxSphereBounds Union(in FBoxSphereBounds a, in FBoxSphereBounds b)
	{
		fixed (FBoxSphereBounds* ptr = &a)
		{
			fixed (FBoxSphereBounds* ptr2 = &b)
			{
				return Internal_Union(in a, in b);
			}
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.BoxSphereBounds", ref _ScriptStructPtr);
	}
}
