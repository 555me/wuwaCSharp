using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 12)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(12, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 12)]
[UnrealObjectPath("/Script/Engine.Vector_NetQuantizeNormal")]
public struct FVector_NetQuantizeNormal : IVector, IVector2D, IEqualityOperators<FVector_NetQuantizeNormal, FVector_NetQuantizeNormal, bool>, IEquatable<FVector_NetQuantizeNormal>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public float X;

	[FieldOffset(4)]
	public float Y;

	[FieldOffset(8)]
	public float Z;

	public const string __ObjectPath = "/Script/Engine.Vector_NetQuantizeNormal";

	private static nint _ScriptStructPtr;

	double IVector2D.X
	{
		get
		{
			return X;
		}
		set
		{
			X = (float)value;
		}
	}

	double IVector2D.Y
	{
		get
		{
			return Y;
		}
		set
		{
			Y = (float)value;
		}
	}

	double IVector.Z
	{
		get
		{
			return Z;
		}
		set
		{
			Z = (float)value;
		}
	}

	public static implicit operator FVector(in FVector_NetQuantizeNormal a)
	{
		return Unsafe.As<FVector_NetQuantizeNormal, FVector>(ref Unsafe.AsRef(in a));
	}

	public FVector_NetQuantizeNormal(float X, float Y, float Z)
	{
		this.X = X;
		this.Y = Y;
		this.Z = Z;
	}

	public static bool operator ==(FVector_NetQuantizeNormal left, FVector_NetQuantizeNormal right)
	{
		if (left.X == right.X && left.Y == right.Y)
		{
			return left.Z == right.Z;
		}
		return false;
	}

	public static bool operator !=(FVector_NetQuantizeNormal left, FVector_NetQuantizeNormal right)
	{
		return !(left == right);
	}

	public bool Equals(FVector_NetQuantizeNormal other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FVector_NetQuantizeNormal other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(X, Y, Z);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.Vector_NetQuantizeNormal", ref _ScriptStructPtr);
	}
}
