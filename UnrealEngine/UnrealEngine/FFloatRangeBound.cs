using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 8)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(8, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 8)]
[UnrealObjectPath("/Script/CoreUObject.FloatRangeBound")]
public struct FFloatRangeBound(TEnumAsByte<ERangeBoundTypes> Type, float Value) : IEqualityOperators<FFloatRangeBound, FFloatRangeBound, bool>, IEquatable<FFloatRangeBound>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public TEnumAsByte<ERangeBoundTypes> Type = Type;

	[FieldOffset(4)]
	public float Value = Value;

	public const string __ObjectPath = "/Script/CoreUObject.FloatRangeBound";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FFloatRangeBound left, FFloatRangeBound right)
	{
		if (left.Type == right.Type)
		{
			return left.Value == right.Value;
		}
		return false;
	}

	public static bool operator !=(FFloatRangeBound left, FFloatRangeBound right)
	{
		return !(left == right);
	}

	public bool Equals(FFloatRangeBound other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FFloatRangeBound other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Type, Value);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.FloatRangeBound", ref _ScriptStructPtr);
	}
}
