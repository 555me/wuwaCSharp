using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.EnumAsByte)]
[UnrealStructLayout(1, 1, UnrealReflectionPropertyTypeCode.EnumAsByte, PropertiesSize = 1)]
public struct TEnumAsByte<T> : IEqualityOperators<TEnumAsByte<T>, TEnumAsByte<T>, bool>, IEquatable<TEnumAsByte<T>> where T : Enum
{
	private byte _value;

	static TEnumAsByte()
	{
		if (!BitConverter.IsLittleEndian)
		{
			throw new NotSupportedException("TEnumAsByte<T> only supports little endian system");
		}
	}

	public unsafe TEnumAsByte(T value)
	{
		_value = *(byte*)(&value);
	}

	public TEnumAsByte(byte value)
	{
		_value = value;
	}

	public static implicit operator TEnumAsByte<T>(T value)
	{
		return new TEnumAsByte<T>(value);
	}

	public unsafe static implicit operator T(TEnumAsByte<T> value)
	{
		long num = (byte)value;
		return Unsafe.Read<T>(&num);
	}

	public static implicit operator byte(TEnumAsByte<T> value)
	{
		return value._value;
	}

	public bool Equals(TEnumAsByte<T> other)
	{
		return _value == other._value;
	}

	public override bool Equals(object? obj)
	{
		if (obj is TEnumAsByte<T> other)
		{
			return Equals(other);
		}
		return false;
	}

	public override readonly int GetHashCode()
	{
		return _value.GetHashCode();
	}

	public static bool operator ==(TEnumAsByte<T> left, TEnumAsByte<T> right)
	{
		return left._value == right._value;
	}

	public static bool operator !=(TEnumAsByte<T> left, TEnumAsByte<T> right)
	{
		return left._value != right._value;
	}

	public override readonly string ToString()
	{
		return _value.ToString();
	}
}
