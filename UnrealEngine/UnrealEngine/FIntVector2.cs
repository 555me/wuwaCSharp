using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 8)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(8, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 8)]
public struct FIntVector2 : IEquatable<FIntVector2>, IEqualityOperators<FIntVector2, FIntVector2, bool>
{
	[FieldOffset(0)]
	public int X;

	[FieldOffset(4)]
	public int Y;

	public int this[int index]
	{
		readonly get
		{
			return index switch
			{
				0 => X, 
				1 => Y, 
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
			default:
				throw new IndexOutOfRangeException();
			}
		}
	}

	public FIntVector2()
	{
		X = 0;
		Y = 0;
	}

	public FIntVector2(int x, int y)
	{
		X = x;
		Y = y;
	}

	public FIntVector2(int value)
	{
		X = value;
		Y = value;
	}

	public static bool operator ==(FIntVector2 a, FIntVector2 b)
	{
		if (a.X == b.X)
		{
			return a.Y == b.Y;
		}
		return false;
	}

	public static bool operator !=(FIntVector2 a, FIntVector2 b)
	{
		if (a.X == b.X)
		{
			return a.Y != b.Y;
		}
		return true;
	}

	public readonly bool Equals(FIntVector2 other)
	{
		return this == other;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FIntVector2 fIntVector)
		{
			return this == fIntVector;
		}
		return false;
	}

	public override readonly int GetHashCode()
	{
		return HashCode.Combine(X, Y);
	}
}
