using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 16)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(16, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 16)]
public struct FIntVector4 : IEquatable<FIntVector4>, IEqualityOperators<FIntVector4, FIntVector4, bool>
{
	[FieldOffset(0)]
	public int X;

	[FieldOffset(4)]
	public int Y;

	[FieldOffset(8)]
	public int Z;

	[FieldOffset(12)]
	public int W;

	public int this[int index]
	{
		readonly get
		{
			return index switch
			{
				0 => X, 
				1 => Y, 
				2 => Z, 
				3 => W, 
				_ => throw new IndexOutOfRangeException(), 
			};
		}
		set
		{
			switch (index)
			{
			case 0:
				X = value;
				break;
			case 1:
				Y = value;
				break;
			case 2:
				Z = value;
				break;
			case 3:
				W = value;
				break;
			default:
				throw new IndexOutOfRangeException();
			}
		}
	}

	public FIntVector4()
	{
		X = 0;
		Y = 0;
		Z = 0;
		W = 0;
	}

	public FIntVector4(int x, int y, int z, int w)
	{
		X = x;
		Y = y;
		Z = z;
		W = w;
	}

	public FIntVector4(int value)
	{
		X = value;
		Y = value;
		Z = value;
		W = value;
	}

	public FIntVector4(FVector4 value)
	{
		X = (int)value.X;
		Y = (int)value.Y;
		Z = (int)value.Z;
		W = (int)value.W;
	}

	public static bool operator ==(FIntVector4 a, FIntVector4 b)
	{
		if (a.X == b.X && a.Y == b.Y && a.Z == b.Z)
		{
			return a.W == b.W;
		}
		return false;
	}

	public static bool operator !=(FIntVector4 a, FIntVector4 b)
	{
		if (a.X == b.X && a.Y == b.Y && a.Z == b.Z)
		{
			return a.W != b.W;
		}
		return true;
	}

	public readonly bool Equals(FIntVector4 other)
	{
		return this == other;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FIntVector4 fIntVector)
		{
			return this == fIntVector;
		}
		return false;
	}

	public override readonly int GetHashCode()
	{
		return HashCode.Combine(X, Y, Z, W);
	}

	public override readonly string ToString()
	{
		return $"({X}, {Y}, {Z}, {W})";
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntVector4 Internal_Add(in FIntVector4 a, in FIntVector4 b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntVector4 Internal_Sub(in FIntVector4 a, in FIntVector4 b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntVector4 Internal_Mul(in FIntVector4 a, int b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntVector4 Internal_Div(in FIntVector4 a, int b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntVector4 Internal_LShift(in FIntVector4 a, int b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntVector4 Internal_RShift(in FIntVector4 a, int b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntVector4 Internal_And(in FIntVector4 a, int b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntVector4 Internal_Or(in FIntVector4 a, int b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntVector4 Internal_Xor(in FIntVector4 a, int b);

	public unsafe static FIntVector4 operator +(in FIntVector4 a, in FIntVector4 b)
	{
		fixed (FIntVector4* ptr = &a)
		{
			fixed (FIntVector4* ptr2 = &b)
			{
				return Internal_Add(in a, in b);
			}
		}
	}

	public unsafe static FIntVector4 operator -(in FIntVector4 a, in FIntVector4 b)
	{
		fixed (FIntVector4* ptr = &a)
		{
			fixed (FIntVector4* ptr2 = &b)
			{
				return Internal_Sub(in a, in b);
			}
		}
	}

	public unsafe static FIntVector4 operator *(in FIntVector4 a, int b)
	{
		fixed (FIntVector4* ptr = &a)
		{
			return Internal_Mul(in a, b);
		}
	}

	public unsafe static FIntVector4 operator /(in FIntVector4 a, int b)
	{
		fixed (FIntVector4* ptr = &a)
		{
			return Internal_Div(in a, b);
		}
	}

	public unsafe static FIntVector4 operator <<(in FIntVector4 a, int b)
	{
		fixed (FIntVector4* ptr = &a)
		{
			return Internal_LShift(in a, b);
		}
	}

	public unsafe static FIntVector4 operator >>(in FIntVector4 a, int b)
	{
		fixed (FIntVector4* ptr = &a)
		{
			return Internal_RShift(in a, b);
		}
	}

	public unsafe static FIntVector4 operator &(in FIntVector4 a, int b)
	{
		fixed (FIntVector4* ptr = &a)
		{
			return Internal_And(in a, b);
		}
	}

	public unsafe static FIntVector4 operator |(in FIntVector4 a, int b)
	{
		fixed (FIntVector4* ptr = &a)
		{
			return Internal_Or(in a, b);
		}
	}

	public unsafe static FIntVector4 operator ^(in FIntVector4 a, int b)
	{
		fixed (FIntVector4* ptr = &a)
		{
			return Internal_Xor(in a, b);
		}
	}
}
