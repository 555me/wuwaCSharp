using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 4)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(4, 1, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 4)]
[UnrealObjectPath("/Script/CoreUObject.PackedNormal")]
public struct FPackedNormal(byte X, byte Y, byte Z, byte W) : IEqualityOperators<FPackedNormal, FPackedNormal, bool>, IEquatable<FPackedNormal>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public byte X = X;

	[FieldOffset(1)]
	public byte Y = Y;

	[FieldOffset(2)]
	public byte Z = Z;

	[FieldOffset(3)]
	public byte W = W;

	public const string __ObjectPath = "/Script/CoreUObject.PackedNormal";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FPackedNormal left, FPackedNormal right)
	{
		if (left.X == right.X && left.Y == right.Y && left.Z == right.Z)
		{
			return left.W == right.W;
		}
		return false;
	}

	public static bool operator !=(FPackedNormal left, FPackedNormal right)
	{
		return !(left == right);
	}

	public bool Equals(FPackedNormal other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FPackedNormal other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(X, Y, Z, W);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.PackedNormal", ref _ScriptStructPtr);
	}
}
