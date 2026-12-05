using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 4)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(4, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 4)]
[UnrealObjectPath("/Script/CoreUObject.PackedRGB10A2N")]
public struct FPackedRGB10A2N(int Packed) : IEqualityOperators<FPackedRGB10A2N, FPackedRGB10A2N, bool>, IEquatable<FPackedRGB10A2N>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public int Packed = Packed;

	public const string __ObjectPath = "/Script/CoreUObject.PackedRGB10A2N";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FPackedRGB10A2N left, FPackedRGB10A2N right)
	{
		return left.Packed == right.Packed;
	}

	public static bool operator !=(FPackedRGB10A2N left, FPackedRGB10A2N right)
	{
		return !(left == right);
	}

	public bool Equals(FPackedRGB10A2N other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FPackedRGB10A2N other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Packed);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.PackedRGB10A2N", ref _ScriptStructPtr);
	}
}
