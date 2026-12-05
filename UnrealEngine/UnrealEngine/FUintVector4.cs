using System;
using System.Runtime.InteropServices;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 16)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(16, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 16)]
public struct FUintVector4 : IEquatable<FUintVector4>
{
	[FieldOffset(0)]
	public uint X;

	[FieldOffset(4)]
	public uint Y;

	[FieldOffset(8)]
	public uint Z;

	[FieldOffset(12)]
	public uint W;

	public uint this[int index]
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

	public FUintVector4()
	{
		X = 0u;
		Y = 0u;
		Z = 0u;
		W = 0u;
	}

	public FUintVector4(uint x, uint y, uint z, uint w)
	{
		X = x;
		Y = y;
		Z = z;
		W = w;
	}

	public FUintVector4(uint value)
	{
		X = value;
		Y = value;
		Z = value;
		W = value;
	}

	public static bool operator ==(FUintVector4 a, FUintVector4 b)
	{
		if (a.X == b.X && a.Y == b.Y && a.Z == b.Z)
		{
			return a.W == b.W;
		}
		return false;
	}

	public static bool operator !=(FUintVector4 a, FUintVector4 b)
	{
		if (a.X == b.X && a.Y == b.Y && a.Z == b.Z)
		{
			return a.W != b.W;
		}
		return true;
	}

	public readonly bool Equals(FUintVector4 other)
	{
		return this == other;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FUintVector4 fUintVector)
		{
			return this == fUintVector;
		}
		return false;
	}

	public override readonly int GetHashCode()
	{
		return HashCode.Combine(X, Y, Z, W);
	}
}
