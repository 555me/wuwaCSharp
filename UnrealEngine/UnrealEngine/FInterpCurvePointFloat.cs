using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 20)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(20, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 20)]
[UnrealObjectPath("/Script/CoreUObject.InterpCurvePointFloat")]
public struct FInterpCurvePointFloat(float InVal, float OutVal, float ArriveTangent, float LeaveTangent, TEnumAsByte<EInterpCurveMode> InterpMode) : IEqualityOperators<FInterpCurvePointFloat, FInterpCurvePointFloat, bool>, IEquatable<FInterpCurvePointFloat>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public float InVal = InVal;

	[FieldOffset(4)]
	public float OutVal = OutVal;

	[FieldOffset(8)]
	public float ArriveTangent = ArriveTangent;

	[FieldOffset(12)]
	public float LeaveTangent = LeaveTangent;

	[FieldOffset(16)]
	public TEnumAsByte<EInterpCurveMode> InterpMode = InterpMode;

	public const string __ObjectPath = "/Script/CoreUObject.InterpCurvePointFloat";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FInterpCurvePointFloat left, FInterpCurvePointFloat right)
	{
		if (left.InVal == right.InVal && left.OutVal == right.OutVal && left.ArriveTangent == right.ArriveTangent && left.LeaveTangent == right.LeaveTangent)
		{
			return left.InterpMode == right.InterpMode;
		}
		return false;
	}

	public static bool operator !=(FInterpCurvePointFloat left, FInterpCurvePointFloat right)
	{
		return !(left == right);
	}

	public bool Equals(FInterpCurvePointFloat other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FInterpCurvePointFloat other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(InVal, OutVal, ArriveTangent, LeaveTangent, InterpMode);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.InterpCurvePointFloat", ref _ScriptStructPtr);
	}
}
