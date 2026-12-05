using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 24)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(24, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 24)]
[UnrealObjectPath("/Script/CoreUObject.TwoVectors")]
public struct FTwoVectors : IEquatable<FTwoVectors>, IEqualityOperators<FTwoVectors, FTwoVectors, bool>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public FVector v1;

	[FieldOffset(12)]
	public FVector v2;

	public const string __ObjectPath = "/Script/CoreUObject.TwoVectors";

	private static nint _ScriptStructPtr;

	public float this[int index]
	{
		readonly get
		{
			return index switch
			{
				0 => v1.X, 
				1 => v2.X, 
				2 => v1.Y, 
				3 => v2.Y, 
				4 => v1.Z, 
				5 => v2.Z, 
				_ => throw new IndexOutOfRangeException(), 
			};
		}
		set
		{
			switch (index)
			{
			case 0:
				v1.X = value;
				break;
			case 1:
				v2.X = value;
				break;
			case 2:
				v1.Y = value;
				break;
			case 3:
				v2.Y = value;
				break;
			case 4:
				v1.Z = value;
				break;
			case 5:
				v2.Z = value;
				break;
			default:
				throw new IndexOutOfRangeException();
			}
		}
	}

	public FTwoVectors(in FVector in1, in FVector in2)
	{
		v1 = in1;
		v2 = in2;
	}

	public FTwoVectors()
	{
		v1 = default;
		v2 = default;
	}

	public static FTwoVectors operator *(float scale, in FTwoVectors v)
	{
		return v * scale;
	}

	public static FTwoVectors operator -(in FTwoVectors v)
	{
		return new FTwoVectors(-v.v1, -v.v2);
	}

	public static bool operator ==(FTwoVectors a, FTwoVectors b)
	{
		if (a.v1 == b.v1)
		{
			return a.v2 == b.v2;
		}
		return false;
	}

	public static bool operator !=(FTwoVectors a, FTwoVectors b)
	{
		if (!(a.v1 != b.v1))
		{
			return a.v2 != b.v2;
		}
		return true;
	}

	public override readonly string ToString()
	{
		return $"V1=({v1}) V2=({v2})";
	}

	public readonly bool Equals(FTwoVectors other)
	{
		return this == other;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FTwoVectors fTwoVectors)
		{
			return this == fTwoVectors;
		}
		return false;
	}

	public override readonly int GetHashCode()
	{
		return HashCode.Combine(v1, v2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTwoVectors Internal_Add(in FTwoVectors a, in FTwoVectors b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTwoVectors Internal_Sub(in FTwoVectors a, in FTwoVectors b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTwoVectors Internal_Mul(in FTwoVectors a, in FTwoVectors b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTwoVectors Internal_MulFloat(in FTwoVectors a, float b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTwoVectors Internal_Div(in FTwoVectors a, in FTwoVectors b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTwoVectors Internal_DivFloat(in FTwoVectors a, float b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Equals(in FTwoVectors a, in FTwoVectors b, float tolerance = 0.0001f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_GetMax(in FTwoVectors a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_GetMin(in FTwoVectors a);

	public unsafe static FTwoVectors operator +(in FTwoVectors a, in FTwoVectors b)
	{
		fixed (FTwoVectors* ptr = &a)
		{
			fixed (FTwoVectors* ptr2 = &b)
			{
				return Internal_Add(in a, in b);
			}
		}
	}

	public unsafe static FTwoVectors operator -(in FTwoVectors a, in FTwoVectors b)
	{
		fixed (FTwoVectors* ptr = &a)
		{
			fixed (FTwoVectors* ptr2 = &b)
			{
				return Internal_Sub(in a, in b);
			}
		}
	}

	public unsafe static FTwoVectors operator *(in FTwoVectors a, in FTwoVectors b)
	{
		fixed (FTwoVectors* ptr = &a)
		{
			fixed (FTwoVectors* ptr2 = &b)
			{
				return Internal_Mul(in a, in b);
			}
		}
	}

	public unsafe static FTwoVectors operator *(in FTwoVectors a, float b)
	{
		fixed (FTwoVectors* ptr = &a)
		{
			return Internal_MulFloat(in a, b);
		}
	}

	public unsafe static FTwoVectors operator /(in FTwoVectors a, in FTwoVectors b)
	{
		fixed (FTwoVectors* ptr = &a)
		{
			fixed (FTwoVectors* ptr2 = &b)
			{
				return Internal_Div(in a, in b);
			}
		}
	}

	public unsafe static FTwoVectors operator /(in FTwoVectors a, float b)
	{
		fixed (FTwoVectors* ptr = &a)
		{
			return Internal_DivFloat(in a, b);
		}
	}

	public unsafe readonly bool Equals(in FTwoVectors b, float tolerance = 0.0001f)
	{
		fixed (FTwoVectors* ptr = &this)
		{
			fixed (FTwoVectors* ptr2 = &b)
			{
				return Internal_Equals(this, in b, tolerance);
			}
		}
	}

	public unsafe readonly float GetMax()
	{
		fixed (FTwoVectors* ptr = &this)
		{
			return Internal_GetMax(this);
		}
	}

	public unsafe readonly float GetMin()
	{
		fixed (FTwoVectors* ptr = &this)
		{
			return Internal_GetMin(this);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.TwoVectors", ref _ScriptStructPtr);
	}
}
