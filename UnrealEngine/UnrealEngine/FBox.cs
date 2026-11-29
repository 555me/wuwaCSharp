using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 28)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(28, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 28)]
[UnrealObjectPath("/Script/CoreUObject.Box")]
public struct FBox : IEquatable<FBox>, IEqualityOperators<FBox, FBox, bool>, IUnrealScriptStruct
{
	public static readonly FBox ForceInit = new FBox
	{
		IsValid = 0
	};

	[FieldOffset(0)]
	public FVector Min;

	[FieldOffset(12)]
	public FVector Max;

	[FieldOffset(24)]
	public byte IsValid;

	public const string __ObjectPath = "/Script/CoreUObject.Box";

	private static nint _ScriptStructPtr;

	public FBox()
	{
		Min = FVector.ZeroVector;
		Max = FVector.ZeroVector;
		IsValid = 0;
	}

	public FBox(in FVector min, in FVector max)
	{
		Min = min;
		Max = max;
		IsValid = 1;
	}

	public FBox(in FBox other)
	{
		Min = other.Min;
		Max = other.Max;
		IsValid = other.IsValid;
	}

	public FBox(IEnumerable<FVector> points)
	{
		Min = default;
		Max = default;
		IsValid = 0;
		foreach (FVector point in points)
		{
			this += point;
		}
	}

	public FBox(FVector[] points)
		: this(points.AsSpan())
	{
	}

	public FBox(Span<FVector> points)
	{
		Min = default;
		Max = default;
		IsValid = 0;
		for (int i = 0; i < points.Length; i++)
		{
			this += points[i];
		}
	}

	public readonly bool Equals(FBox other)
	{
		return this == other;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FBox fBox)
		{
			return this == fBox;
		}
		return false;
	}

	public override readonly string ToString()
	{
		return $"IsValid={IsValid != 0}, Min=({Min}), Max=({Max})";
	}

	public override readonly int GetHashCode()
	{
		return ((17 * 31 + Min.GetHashCode()) * 31 + Max.GetHashCode()) * 31 + IsValid.GetHashCode();
	}

	public void Init()
	{
		Min = FVector.ZeroVector;
		Max = FVector.ZeroVector;
		IsValid = 0;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Eq(in FBox a, in FBox b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_NotEq(in FBox a, in FBox b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox Internal_Add_FVector(in FBox a, in FVector v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox Internal_Add_FBox(in FBox a, in FBox b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Equals(in FBox a, in FBox b, float tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_ComputeSquaredDistanceToPoint(in FBox a, in FVector v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox Internal_ExpandBy_float(in FBox a, float fAbs);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox Internal_ExpandBy_FVector(in FBox a, in FVector v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox Internal_ExpandBy_FVector_FVector(in FBox a, in FVector v, in FVector v2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox Internal_ShiftBy(in FBox a, in FVector v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox Internal_MoveTo(in FBox a, in FVector v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetCenter(in FBox a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_GetCenterAndExtents(in FBox a, out FVector outCenter, out FVector outExtents);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetClosestPointTo(in FBox a, in FVector v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetExtent(in FBox a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetSize(in FBox a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_GetVolume(in FBox a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Intersect(in FBox a, in FBox r);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IntersectXY(in FBox a, in FBox r);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsInside_FVector(in FBox a, in FVector v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsInsideOrOn(in FBox a, in FVector v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsInside_FBox(in FBox a, in FBox r);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsInsideXY_FVector(in FBox a, in FVector v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsInsideOrOnXY(in FBox a, in FVector v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsInsideXY_FBox(in FBox a, in FBox r);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox Internal_TransformBy_FMatrix(in FBox a, in FMatrix m);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox Internal_TransformBy_FTransform(in FBox a, in FTransform tf);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox Internal_InverseTransformBy(in FBox a, in FTransform tf);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox Internal_TransformProjectBy(in FBox a, in FMatrix m);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox Internal_Overlap(in FBox a, in FBox r);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox Internal_BuildAABB(in FVector a, in FVector r);

	public static bool operator ==(FBox left, FBox right)
	{
		return Internal_Eq(in left, in right);
	}

	public static bool operator !=(FBox left, FBox right)
	{
		return Internal_NotEq(in left, in right);
	}

	public unsafe readonly bool Equals(in FBox a, float tolerance = 0.0001f)
	{
		fixed (FBox* ptr = &this)
		{
			fixed (FBox* ptr2 = &a)
			{
				return Internal_Equals(this, in a, tolerance);
			}
		}
	}

	public unsafe static FBox operator +(in FBox left, in FVector right)
	{
		fixed (FBox* ptr = &left)
		{
			fixed (FVector* ptr2 = &right)
			{
				return Internal_Add_FVector(in left, in right);
			}
		}
	}

	public unsafe static FBox operator +(in FBox left, in FBox right)
	{
		fixed (FBox* ptr = &left)
		{
			fixed (FBox* ptr2 = &right)
			{
				return Internal_Add_FBox(in left, in right);
			}
		}
	}

	public unsafe readonly float ComputeSquaredDistanceToPoint(in FVector point)
	{
		fixed (FBox* ptr = &this)
		{
			fixed (FVector* ptr2 = &point)
			{
				return Internal_ComputeSquaredDistanceToPoint(this, in point);
			}
		}
	}

	public unsafe readonly FBox ExpandBy(float w)
	{
		fixed (FBox* ptr = &this)
		{
			return Internal_ExpandBy_float(this, w);
		}
	}

	public unsafe readonly FBox ExpandBy(in FVector v)
	{
		fixed (FBox* ptr = &this)
		{
			fixed (FVector* ptr2 = &v)
			{
				return Internal_ExpandBy_FVector(this, in v);
			}
		}
	}

	public unsafe readonly FBox ExpandBy(in FVector neg, in FVector pos)
	{
		fixed (FBox* ptr = &this)
		{
			fixed (FVector* ptr2 = &neg)
			{
				fixed (FVector* ptr3 = &pos)
				{
					return Internal_ExpandBy_FVector_FVector(this, in neg, in pos);
				}
			}
		}
	}

	public unsafe readonly FBox ShiftBy(in FVector offset)
	{
		fixed (FBox* ptr = &this)
		{
			fixed (FVector* ptr2 = &offset)
			{
				return Internal_ShiftBy(this, in offset);
			}
		}
	}

	public unsafe readonly FBox MoveTo(in FVector destination)
	{
		fixed (FBox* ptr = &this)
		{
			fixed (FVector* ptr2 = &destination)
			{
				return Internal_MoveTo(this, in destination);
			}
		}
	}

	public unsafe readonly FVector GetCenter()
	{
		fixed (FBox* ptr = &this)
		{
			return Internal_GetCenter(this);
		}
	}

	public unsafe readonly void GetCenterAndExtents(out FVector outCenter, out FVector outExtents)
	{
		fixed (FBox* ptr = &this)
		{
			fixed (FVector* ptr2 = &outCenter)
			{
				fixed (FVector* ptr3 = &outExtents)
				{
					Internal_GetCenterAndExtents(this, out outCenter, out outExtents);
				}
			}
		}
	}

	public unsafe readonly FVector GetClosestPointTo(in FVector point)
	{
		fixed (FBox* ptr = &this)
		{
			fixed (FVector* ptr2 = &point)
			{
				return Internal_GetClosestPointTo(this, in point);
			}
		}
	}

	public unsafe readonly FVector GetExtent()
	{
		fixed (FBox* ptr = &this)
		{
			return Internal_GetExtent(this);
		}
	}

	public unsafe readonly FVector GetSize()
	{
		fixed (FBox* ptr = &this)
		{
			return Internal_GetSize(this);
		}
	}

	public unsafe readonly float GetVolume()
	{
		fixed (FBox* ptr = &this)
		{
			return Internal_GetVolume(this);
		}
	}

	public unsafe readonly bool Intersect(in FBox other)
	{
		fixed (FBox* ptr = &this)
		{
			fixed (FBox* ptr2 = &other)
			{
				return Internal_Intersect(this, in other);
			}
		}
	}

	public unsafe readonly bool IntersectXY(in FBox other)
	{
		fixed (FBox* ptr = &this)
		{
			fixed (FBox* ptr2 = &other)
			{
				return Internal_IntersectXY(this, in other);
			}
		}
	}

	public unsafe readonly bool IsInside(in FVector v)
	{
		fixed (FBox* ptr = &this)
		{
			fixed (FVector* ptr2 = &v)
			{
				return Internal_IsInside_FVector(this, in v);
			}
		}
	}

	public unsafe readonly bool IsInsideOrOn(in FVector v)
	{
		fixed (FBox* ptr = &this)
		{
			fixed (FVector* ptr2 = &v)
			{
				return Internal_IsInsideOrOn(this, in v);
			}
		}
	}

	public unsafe readonly bool IsInside(in FBox r)
	{
		fixed (FBox* ptr = &this)
		{
			fixed (FBox* ptr2 = &r)
			{
				return Internal_IsInside_FBox(this, in r);
			}
		}
	}

	public unsafe readonly bool IsInsideXY(in FVector v)
	{
		fixed (FBox* ptr = &this)
		{
			fixed (FVector* ptr2 = &v)
			{
				return Internal_IsInsideXY_FVector(this, in v);
			}
		}
	}

	public unsafe readonly bool IsInsideOrOnXY(in FVector v)
	{
		fixed (FBox* ptr = &this)
		{
			fixed (FVector* ptr2 = &v)
			{
				return Internal_IsInsideOrOnXY(this, in v);
			}
		}
	}

	public unsafe readonly bool IsInsideXY(in FBox other)
	{
		fixed (FBox* ptr = &this)
		{
			fixed (FBox* ptr2 = &other)
			{
				return Internal_IsInsideXY_FBox(this, in other);
			}
		}
	}

	public unsafe readonly FBox TransformBy(in FMatrix m)
	{
		fixed (FBox* ptr = &this)
		{
			fixed (FMatrix* ptr2 = &m)
			{
				return Internal_TransformBy_FMatrix(this, in m);
			}
		}
	}

	public unsafe readonly FBox TransformBy(in FTransform tf)
	{
		fixed (FBox* ptr = &this)
		{
			fixed (FTransform* ptr2 = &tf)
			{
				return Internal_TransformBy_FTransform(this, in tf);
			}
		}
	}

	public unsafe readonly FBox InverseTransformBy(in FTransform tf)
	{
		fixed (FBox* ptr = &this)
		{
			fixed (FTransform* ptr2 = &tf)
			{
				return Internal_InverseTransformBy(this, in tf);
			}
		}
	}

	public unsafe readonly FBox TransformProjectBy(in FMatrix projM)
	{
		fixed (FBox* ptr = &this)
		{
			fixed (FMatrix* ptr2 = &projM)
			{
				return Internal_TransformProjectBy(this, in projM);
			}
		}
	}

	public unsafe readonly FBox Overlap(in FBox other)
	{
		fixed (FBox* ptr = &this)
		{
			fixed (FBox* ptr2 = &other)
			{
				return Internal_Overlap(this, in other);
			}
		}
	}

	public unsafe static FBox BuildAABB(in FVector origin, in FVector extent)
	{
		fixed (FVector* ptr = &origin)
		{
			fixed (FVector* ptr2 = &extent)
			{
				return Internal_BuildAABB(in origin, in extent);
			}
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.Box", ref _ScriptStructPtr);
	}
}
