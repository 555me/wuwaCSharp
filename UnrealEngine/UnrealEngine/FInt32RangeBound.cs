using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 8)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(8, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 8)]
[UnrealObjectPath("/Script/CoreUObject.Int32RangeBound")]
public struct FInt32RangeBound(TEnumAsByte<ERangeBoundTypes> Type, int Value) : IEqualityOperators<FInt32RangeBound, FInt32RangeBound, bool>, IEquatable<FInt32RangeBound>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public TEnumAsByte<ERangeBoundTypes> Type = Type;

	[FieldOffset(4)]
	public int Value = Value;

	public const string __ObjectPath = "/Script/CoreUObject.Int32RangeBound";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FInt32RangeBound left, FInt32RangeBound right)
	{
		if (left.Type == right.Type)
		{
			return left.Value == right.Value;
		}
		return false;
	}

	public static bool operator !=(FInt32RangeBound left, FInt32RangeBound right)
	{
		return !(left == right);
	}

	public bool Equals(FInt32RangeBound other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FInt32RangeBound other)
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
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.Int32RangeBound", ref _ScriptStructPtr);
	}
}
