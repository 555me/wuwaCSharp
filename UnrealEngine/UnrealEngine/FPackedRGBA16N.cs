using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 8)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(8, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 8)]
[UnrealObjectPath("/Script/CoreUObject.PackedRGBA16N")]
public struct FPackedRGBA16N(int XY, int ZW) : IEqualityOperators<FPackedRGBA16N, FPackedRGBA16N, bool>, IEquatable<FPackedRGBA16N>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public int XY = XY;

	[FieldOffset(4)]
	public int ZW = ZW;

	public const string __ObjectPath = "/Script/CoreUObject.PackedRGBA16N";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FPackedRGBA16N left, FPackedRGBA16N right)
	{
		if (left.XY == right.XY)
		{
			return left.ZW == right.ZW;
		}
		return false;
	}

	public static bool operator !=(FPackedRGBA16N left, FPackedRGBA16N right)
	{
		return !(left == right);
	}

	public bool Equals(FPackedRGBA16N other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FPackedRGBA16N other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(XY, ZW);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.PackedRGBA16N", ref _ScriptStructPtr);
	}
}
