using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 16)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(16, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 16)]
[UnrealObjectPath("/Script/CoreUObject.FloatRange")]
public struct FFloatRange(FFloatRangeBound LowerBound, FFloatRangeBound UpperBound) : IEqualityOperators<FFloatRange, FFloatRange, bool>, IEquatable<FFloatRange>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public FFloatRangeBound LowerBound = LowerBound;

	[FieldOffset(8)]
	public FFloatRangeBound UpperBound = UpperBound;

	public const string __ObjectPath = "/Script/CoreUObject.FloatRange";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FFloatRange left, FFloatRange right)
	{
		if (left.LowerBound == right.LowerBound)
		{
			return left.UpperBound == right.UpperBound;
		}
		return false;
	}

	public static bool operator !=(FFloatRange left, FFloatRange right)
	{
		return !(left == right);
	}

	public bool Equals(FFloatRange other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FFloatRange other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(LowerBound, UpperBound);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.FloatRange", ref _ScriptStructPtr);
	}
}
