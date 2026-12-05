using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 8)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(8, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 8)]
[UnrealObjectPath("/Script/CoreUObject.FrameRate")]
public struct FFrameRate(int Numerator, int Denominator) : IEqualityOperators<FFrameRate, FFrameRate, bool>, IEquatable<FFrameRate>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public int Numerator = Numerator;

	[FieldOffset(4)]
	public int Denominator = Denominator;

	public const string __ObjectPath = "/Script/CoreUObject.FrameRate";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FFrameRate left, FFrameRate right)
	{
		if (left.Numerator == right.Numerator)
		{
			return left.Denominator == right.Denominator;
		}
		return false;
	}

	public static bool operator !=(FFrameRate left, FFrameRate right)
	{
		return !(left == right);
	}

	public bool Equals(FFrameRate other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FFrameRate other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Numerator, Denominator);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.FrameRate", ref _ScriptStructPtr);
	}
}
