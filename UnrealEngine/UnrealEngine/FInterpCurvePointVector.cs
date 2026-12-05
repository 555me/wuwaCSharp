using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 44)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(44, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 44)]
[UnrealObjectPath("/Script/CoreUObject.InterpCurvePointVector")]
public struct FInterpCurvePointVector(float InVal, FVector OutVal, FVector ArriveTangent, FVector LeaveTangent, TEnumAsByte<EInterpCurveMode> InterpMode) : IEqualityOperators<FInterpCurvePointVector, FInterpCurvePointVector, bool>, IEquatable<FInterpCurvePointVector>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public float InVal = InVal;

	[FieldOffset(4)]
	public FVector OutVal = OutVal;

	[FieldOffset(16)]
	public FVector ArriveTangent = ArriveTangent;

	[FieldOffset(28)]
	public FVector LeaveTangent = LeaveTangent;

	[FieldOffset(40)]
	public TEnumAsByte<EInterpCurveMode> InterpMode = InterpMode;

	public const string __ObjectPath = "/Script/CoreUObject.InterpCurvePointVector";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FInterpCurvePointVector left, FInterpCurvePointVector right)
	{
		if (left.InVal == right.InVal && left.OutVal == right.OutVal && left.ArriveTangent == right.ArriveTangent && left.LeaveTangent == right.LeaveTangent)
		{
			return left.InterpMode == right.InterpMode;
		}
		return false;
	}

	public static bool operator !=(FInterpCurvePointVector left, FInterpCurvePointVector right)
	{
		return !(left == right);
	}

	public bool Equals(FInterpCurvePointVector other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FInterpCurvePointVector other)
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
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.InterpCurvePointVector", ref _ScriptStructPtr);
	}
}
