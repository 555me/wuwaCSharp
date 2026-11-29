using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 80)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(80, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 80)]
[UnrealObjectPath("/Script/CoreUObject.InterpCurvePointTwoVectors")]
public struct FInterpCurvePointTwoVectors(float InVal, FTwoVectors OutVal, FTwoVectors ArriveTangent, FTwoVectors LeaveTangent, TEnumAsByte<EInterpCurveMode> InterpMode) : IEqualityOperators<FInterpCurvePointTwoVectors, FInterpCurvePointTwoVectors, bool>, IEquatable<FInterpCurvePointTwoVectors>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public float InVal = InVal;

	[FieldOffset(4)]
	public FTwoVectors OutVal = OutVal;

	[FieldOffset(28)]
	public FTwoVectors ArriveTangent = ArriveTangent;

	[FieldOffset(52)]
	public FTwoVectors LeaveTangent = LeaveTangent;

	[FieldOffset(76)]
	public TEnumAsByte<EInterpCurveMode> InterpMode = InterpMode;

	public const string __ObjectPath = "/Script/CoreUObject.InterpCurvePointTwoVectors";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FInterpCurvePointTwoVectors left, FInterpCurvePointTwoVectors right)
	{
		if (left.InVal == right.InVal && left.OutVal == right.OutVal && left.ArriveTangent == right.ArriveTangent && left.LeaveTangent == right.LeaveTangent)
		{
			return left.InterpMode == right.InterpMode;
		}
		return false;
	}

	public static bool operator !=(FInterpCurvePointTwoVectors left, FInterpCurvePointTwoVectors right)
	{
		return !(left == right);
	}

	public bool Equals(FInterpCurvePointTwoVectors other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FInterpCurvePointTwoVectors other)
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
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.InterpCurvePointTwoVectors", ref _ScriptStructPtr);
	}
}
