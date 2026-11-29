using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 20)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(20, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 20)]
[UnrealObjectPath("/Script/CoreUObject.Box2D")]
public struct FBox2D : IEquatable<FBox2D>, IEqualityOperators<FBox2D, FBox2D, bool>, IUnrealScriptStruct
{
	public static readonly FBox2D Empty = new FBox2D
	{
		bIsValid = false
	};

	[FieldOffset(0)]
	public FVector2D Min;

	[FieldOffset(8)]
	public FVector2D Max;

	[FieldOffset(16)]
	public bool bIsValid;

	public const string __ObjectPath = "/Script/CoreUObject.Box2D";

	private static nint _ScriptStructPtr;

	public FBox2D()
	{
		Min = FVector2D.ZeroVector;
		Max = FVector2D.ZeroVector;
		bIsValid = false;
	}

	public FBox2D(in FVector2D inMin, in FVector2D inMax)
	{
		Min = inMin;
		Max = inMax;
		bIsValid = true;
	}

	public FBox2D(Span<FVector2D> points)
		: this()
	{
		for (int i = 0; i < points.Length; i++)
		{
			this += points[i];
		}
	}

	public FBox2D(FVector2D[] points)
		: this(points.AsSpan())
	{
	}

	public FBox2D(IEnumerable<FVector2D> points)
		: this()
	{
		foreach (FVector2D point in points)
		{
			this += point;
		}
	}

	public void Init()
	{
		Min = FVector2D.ZeroVector;
		Max = FVector2D.ZeroVector;
		bIsValid = false;
	}

	public readonly bool Equals(FBox2D other)
	{
		return this == other;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FBox2D fBox2D)
		{
			return this == fBox2D;
		}
		return false;
	}

	public override readonly int GetHashCode()
	{
		return HashCode.Combine(Min, Max, bIsValid);
	}

	public override readonly string ToString()
	{
		return $"bIsValid={bIsValid}, Min=({Min}), Max=({Max})";
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Eq(in FBox2D a, in FBox2D b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox2D Internal_Add_FVector2D(in FBox2D a, in FVector2D b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox2D Internal_Add_FBox2D(in FBox2D a, in FBox2D b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_ComputeSquaredDistanceToPoint(in FBox2D a, in FVector2D b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox2D Internal_ExpandBy_Float(in FBox2D a, float b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox2D Internal_ExpandBy_FVector2D(in FBox2D a, in FVector2D b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_GetArea(in FBox2D a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D Internal_GetCenter(in FBox2D a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_GetCenterAndExtents(in FBox2D a, out FVector2D b, out FVector2D c);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D Internal_GetClosestPointTo(in FBox2D a, in FVector2D b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D Internal_GetExtent(in FBox2D a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D Internal_GetSize(in FBox2D a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox2D Internal_Overlap(in FBox2D a, in FBox2D b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Intersect(in FBox2D a, in FBox2D b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsInsideOrOn(in FBox2D a, in FVector2D b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsInside_FVector2D(in FBox2D a, in FVector2D b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsInside_FBox2D(in FBox2D a, in FBox2D b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox2D Internal_ShiftBy(in FBox2D a, in FVector2D b);

	public static bool operator ==(FBox2D a, FBox2D b)
	{
		return Internal_Eq(in a, in b);
	}

	public static bool operator !=(FBox2D a, FBox2D b)
	{
		return !Internal_Eq(in a, in b);
	}

	public unsafe static FBox2D operator +(in FBox2D a, in FVector2D b)
	{
		fixed (FBox2D* ptr = &a)
		{
			fixed (FVector2D* ptr2 = &b)
			{
				return Internal_Add_FVector2D(in a, in b);
			}
		}
	}

	public unsafe static FBox2D operator +(in FBox2D a, in FBox2D b)
	{
		fixed (FBox2D* ptr = &a)
		{
			fixed (FBox2D* ptr2 = &b)
			{
				return Internal_Add_FBox2D(in a, in b);
			}
		}
	}

	public unsafe readonly float ComputeSquaredDistanceToPoint(in FVector2D point)
	{
		fixed (FBox2D* ptr = &this)
		{
			fixed (FVector2D* ptr2 = &point)
			{
				return Internal_ComputeSquaredDistanceToPoint(this, in point);
			}
		}
	}

	public unsafe readonly FBox2D ExpandBy(float w)
	{
		fixed (FBox2D* ptr = &this)
		{
			return Internal_ExpandBy_Float(this, w);
		}
	}

	public unsafe readonly FBox2D ExpandBy(in FVector2D v)
	{
		fixed (FBox2D* ptr = &this)
		{
			fixed (FVector2D* ptr2 = &v)
			{
				return Internal_ExpandBy_FVector2D(this, in v);
			}
		}
	}

	public unsafe readonly float GetArea()
	{
		fixed (FBox2D* ptr = &this)
		{
			return Internal_GetArea(this);
		}
	}

	public unsafe readonly FVector2D GetCenter()
	{
		fixed (FBox2D* ptr = &this)
		{
			return Internal_GetCenter(this);
		}
	}

	public unsafe readonly void GetCenterAndExtents(out FVector2D center, out FVector2D extents)
	{
		fixed (FBox2D* ptr = &this)
		{
			fixed (FVector2D* ptr2 = &center)
			{
				fixed (FVector2D* ptr3 = &extents)
				{
					Internal_GetCenterAndExtents(this, out center, out extents);
				}
			}
		}
	}

	public unsafe readonly FVector2D GetClosestPointTo(in FVector2D point)
	{
		fixed (FBox2D* ptr = &this)
		{
			fixed (FVector2D* ptr2 = &point)
			{
				return Internal_GetClosestPointTo(this, in point);
			}
		}
	}

	public unsafe readonly FVector2D GetExtent()
	{
		fixed (FBox2D* ptr = &this)
		{
			return Internal_GetExtent(this);
		}
	}

	public unsafe readonly FVector2D GetSize()
	{
		fixed (FBox2D* ptr = &this)
		{
			return Internal_GetSize(this);
		}
	}

	public unsafe readonly FBox2D Overlap(in FBox2D other)
	{
		fixed (FBox2D* ptr = &this)
		{
			fixed (FBox2D* ptr2 = &other)
			{
				return Internal_Overlap(this, in other);
			}
		}
	}

	public unsafe readonly bool Intersect(in FBox2D other)
	{
		fixed (FBox2D* ptr = &this)
		{
			fixed (FBox2D* ptr2 = &other)
			{
				return Internal_Intersect(this, in other);
			}
		}
	}

	public unsafe readonly bool IsInsideOrOn(in FVector2D point)
	{
		fixed (FBox2D* ptr = &this)
		{
			fixed (FVector2D* ptr2 = &point)
			{
				return Internal_IsInsideOrOn(this, in point);
			}
		}
	}

	public unsafe readonly bool IsInside(in FVector2D point)
	{
		fixed (FBox2D* ptr = &this)
		{
			fixed (FVector2D* ptr2 = &point)
			{
				return Internal_IsInside_FVector2D(this, in point);
			}
		}
	}

	public unsafe readonly bool IsInside(in FBox2D other)
	{
		fixed (FBox2D* ptr = &this)
		{
			fixed (FBox2D* ptr2 = &other)
			{
				return Internal_IsInside_FBox2D(this, in other);
			}
		}
	}

	public unsafe readonly FBox2D ShiftBy(in FVector2D offset)
	{
		fixed (FBox2D* ptr = &this)
		{
			fixed (FVector2D* ptr2 = &offset)
			{
				return Internal_ShiftBy(this, in offset);
			}
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.Box2D", ref _ScriptStructPtr);
	}
}
