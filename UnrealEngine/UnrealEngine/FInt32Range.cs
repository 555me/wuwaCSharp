using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 16)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(16, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 16)]
[UnrealObjectPath("/Script/CoreUObject.Int32Range")]
public struct FInt32Range(FInt32RangeBound LowerBound, FInt32RangeBound UpperBound) : IEqualityOperators<FInt32Range, FInt32Range, bool>, IEquatable<FInt32Range>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public FInt32RangeBound LowerBound = LowerBound;

	[FieldOffset(8)]
	public FInt32RangeBound UpperBound = UpperBound;

	public const string __ObjectPath = "/Script/CoreUObject.Int32Range";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FInt32Range left, FInt32Range right)
	{
		if (left.LowerBound == right.LowerBound)
		{
			return left.UpperBound == right.UpperBound;
		}
		return false;
	}

	public static bool operator !=(FInt32Range left, FInt32Range right)
	{
		return !(left == right);
	}

	public bool Equals(FInt32Range other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FInt32Range other)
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
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.Int32Range", ref _ScriptStructPtr);
	}
}
