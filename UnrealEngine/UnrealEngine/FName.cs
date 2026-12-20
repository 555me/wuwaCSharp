using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Sequential, Pack = 4, Size = 12)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.Name)]
[UnrealStructLayout(12, 4, UnrealReflectionPropertyTypeCode.Name, PropertiesSize = 12)]
public struct FName : IEqualityOperators<FName, FName, bool>, IEquatable<FName>
{
	public static readonly FName NAME_None;

	public readonly uint ComparisonIndex;

	public readonly uint DisplayIndex;

	public readonly uint Number;

	private const int StringBufferSize = 1035;

	public FName()
	{
		ComparisonIndex = 0u;
		DisplayIndex = 0u;
		Number = 0u;
	}

	public unsafe FName(string? name)
	{
		ComparisonIndex = 0u;
		DisplayIndex = 0u;
		Number = 0u;
		if (name == null || name.Length == 0)
		{
			return;
		}
		fixed (char* str = name)
		{
			fixed (FName* name2 = &this)
			{
				FromString(name2, str, name.Length);
			}
		}
	}

	public FName(uint ComparisonIndex, uint DisplayIndex, uint Number)
	{
		this.ComparisonIndex = ComparisonIndex;
		this.DisplayIndex = DisplayIndex;
		this.Number = Number;
	}

	public unsafe FName(ReadOnlySpan<char> name)
	{
		ComparisonIndex = 0u;
		DisplayIndex = 0u;
		Number = 0u;
		if (name.Length == 0)
		{
			return;
		}
		fixed (char* str = name)
		{
			fixed (FName* name2 = &this)
			{
				FromString(name2, str, name.Length);
			}
		}
	}

	public unsafe FName(ReadOnlySpan<byte> name)
	{
		ComparisonIndex = 0u;
		DisplayIndex = 0u;
		Number = 0u;
		if (name.Length == 0)
		{
			return;
		}
		fixed (byte* str = name)
		{
			fixed (FName* name2 = &this)
			{
				FromAnsiString(name2, str, name.Length);
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal unsafe static extern void FromString(FName* Name, char* Str, int Length);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal unsafe static extern void FromAnsiString(FName* Name, byte* Str, int Length);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal unsafe static extern void ToString(FName* Self, char* Buffer, int Size, out int OutSize);

	public unsafe override readonly string ToString()
	{
		if (IsNone())
		{
			return string.Empty;
		}
		char* ptr = stackalloc char[1035];
		fixed (FName* ptr2 = &this)
		{
			ToString(ptr2, ptr, 1035, out var OutSize);
			return new string(ptr, 0, OutSize);
		}
	}

	public unsafe readonly string ToCppFormatString()
	{
		if (IsNone())
		{
			return "None";
		}
		char* ptr = stackalloc char[1035];
		fixed (FName* ptr2 = &this)
		{
			ToString(ptr2, ptr, 1035, out var OutSize);
			return new string(ptr, 0, OutSize);
		}
	}

	public readonly bool IsNone()
	{
		if (ComparisonIndex == 0)
		{
			return Number == 0;
		}
		return false;
	}

	public static bool operator ==(FName A, FName B)
	{
		if (A.ComparisonIndex == B.ComparisonIndex)
		{
			return A.Number == B.Number;
		}
		return false;
	}

	public static bool operator !=(FName A, FName B)
	{
		return !(A == B);
	}

	public readonly bool Equals(FName other)
	{
		if (ComparisonIndex == other.ComparisonIndex)
		{
			return Number == other.Number;
		}
		return false;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FName other)
		{
			return Equals(other);
		}
		return false;
	}

	public override readonly int GetHashCode()
	{
		return HashCode.Combine(ComparisonIndex, Number);
	}

	public static implicit operator FName(string? Str)
	{
		return new FName(Str);
	}
}
