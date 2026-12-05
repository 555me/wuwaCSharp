using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 16)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(16, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 16)]
public struct FSphere : IEquatable<FSphere>, IEqualityOperators<FSphere, FSphere, bool>
{
	[FieldOffset(0)]
	public FVector Center;

	[FieldOffset(12)]
	public float W;

	public static readonly FSphere Empty = new FSphere();

	public FSphere()
	{
		Center = FVector.ZeroVector;
		W = 0f;
	}

	public FSphere(in FVector center, float radius)
	{
		Center = center;
		W = radius;
	}

	public FSphere(FVector[] points)
		: this(points.AsSpan())
	{
	}

	public static bool operator ==(FSphere left, FSphere right)
	{
		if (left.Center == right.Center)
		{
			return left.W == right.W;
		}
		return false;
	}

	public static bool operator !=(FSphere left, FSphere right)
	{
		if (!(left.Center != right.Center))
		{
			return left.W != right.W;
		}
		return true;
	}

	public readonly bool Equals(FSphere other)
	{
		return this == other;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FSphere fSphere)
		{
			return this == fSphere;
		}
		return false;
	}

	public override readonly int GetHashCode()
	{
		return HashCode.Combine(Center, W);
	}

	public override readonly string ToString()
	{
		return $"Center={Center}, Radius={W}";
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FSphere Internal_Ctor_FVectorArr(FVector* vectors, int count);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Equals(in FSphere a, in FSphere b, float tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsInside_FSphere(in FSphere a, in FSphere b, float tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsInside_FVector(in FSphere a, in FVector vector, float tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Intersects(in FSphere a, in FSphere b, float tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FSphere Internal_TransformBy_FMatrix(in FSphere sphere, in FMatrix matrix);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FSphere Internal_TransformBy_FTransform(in FSphere sphere, in FTransform transform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_GetVolume(in FSphere sphere);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FSphere Internal_Add(in FSphere a, in FSphere b);

	public unsafe FSphere(Span<FVector> vectors)
	{
		fixed (FVector* vectors2 = vectors)
		{
			fixed (FSphere* ptr = &this)
			{
				this = Internal_Ctor_FVectorArr(vectors2, vectors.Length);
			}
		}
	}

	public unsafe readonly bool Equals(in FSphere other, float tolerance = 0.0001f)
	{
		fixed (FSphere* ptr = &this)
		{
			fixed (FSphere* ptr2 = &other)
			{
				return Internal_Equals(this, in other, tolerance);
			}
		}
	}

	public unsafe readonly bool IsInside(in FSphere other, float tolerance = 0.0001f)
	{
		fixed (FSphere* ptr = &this)
		{
			fixed (FSphere* ptr2 = &other)
			{
				return Internal_IsInside_FSphere(this, in other, tolerance);
			}
		}
	}

	public unsafe readonly bool IsInside(in FVector vector, float tolerance = 0.0001f)
	{
		fixed (FSphere* ptr = &this)
		{
			fixed (FVector* ptr2 = &vector)
			{
				return Internal_IsInside_FVector(this, in vector, tolerance);
			}
		}
	}

	public unsafe readonly bool Intersects(in FSphere other, float tolerance = 0.0001f)
	{
		fixed (FSphere* ptr = &this)
		{
			fixed (FSphere* ptr2 = &other)
			{
				return Internal_Intersects(this, in other, tolerance);
			}
		}
	}

	public unsafe readonly FSphere TransformBy(in FMatrix matrix)
	{
		fixed (FSphere* ptr = &this)
		{
			fixed (FMatrix* ptr2 = &matrix)
			{
				return Internal_TransformBy_FMatrix(this, in matrix);
			}
		}
	}

	public unsafe readonly FSphere TransformBy(in FTransform transform)
	{
		fixed (FSphere* ptr = &this)
		{
			fixed (FTransform* ptr2 = &transform)
			{
				return Internal_TransformBy_FTransform(this, in transform);
			}
		}
	}

	public unsafe readonly float GetVolume()
	{
		fixed (FSphere* ptr = &this)
		{
			return Internal_GetVolume(this);
		}
	}

	public unsafe static FSphere operator +(in FSphere a, in FSphere b)
	{
		fixed (FSphere* ptr = &a)
		{
			fixed (FSphere* ptr2 = &b)
			{
				return Internal_Add(in a, in b);
			}
		}
	}
}
