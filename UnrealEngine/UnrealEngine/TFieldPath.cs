using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Sequential, Pack = 8)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.FieldPath)]
[UnrealStructLayout(32, 8, UnrealReflectionPropertyTypeCode.FieldPath, PropertiesSize = 32)]
public struct TFieldPath<T> : IEqualityOperators<TFieldPath<T>, TFieldPath<T>, bool>, IEquatable<TFieldPath<T>>
{
	private FFieldPath FieldPath;

	public static bool operator ==(TFieldPath<T> left, TFieldPath<T> right)
	{
		throw new NotImplementedException();
	}

	public static bool operator !=(TFieldPath<T> left, TFieldPath<T> right)
	{
		throw new NotImplementedException();
	}

	public bool Equals(TFieldPath<T> other)
	{
		throw new NotImplementedException();
	}

	public override bool Equals(object? obj)
	{
		if (obj is TFieldPath<T> other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		throw new NotImplementedException();
	}
}
