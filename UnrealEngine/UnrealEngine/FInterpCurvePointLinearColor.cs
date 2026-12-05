using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 56)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(56, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 56)]
[UnrealObjectPath("/Script/CoreUObject.InterpCurvePointLinearColor")]
public struct FInterpCurvePointLinearColor(float InVal, FLinearColor OutVal, FLinearColor ArriveTangent, FLinearColor LeaveTangent, TEnumAsByte<EInterpCurveMode> InterpMode) : IEqualityOperators<FInterpCurvePointLinearColor, FInterpCurvePointLinearColor, bool>, IEquatable<FInterpCurvePointLinearColor>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public float InVal = InVal;

	[FieldOffset(4)]
	public FLinearColor OutVal = OutVal;

	[FieldOffset(20)]
	public FLinearColor ArriveTangent = ArriveTangent;

	[FieldOffset(36)]
	public FLinearColor LeaveTangent = LeaveTangent;

	[FieldOffset(52)]
	public TEnumAsByte<EInterpCurveMode> InterpMode = InterpMode;

	public const string __ObjectPath = "/Script/CoreUObject.InterpCurvePointLinearColor";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FInterpCurvePointLinearColor left, FInterpCurvePointLinearColor right)
	{
		if (left.InVal == right.InVal && left.OutVal == right.OutVal && left.ArriveTangent == right.ArriveTangent && left.LeaveTangent == right.LeaveTangent)
		{
			return left.InterpMode == right.InterpMode;
		}
		return false;
	}

	public static bool operator !=(FInterpCurvePointLinearColor left, FInterpCurvePointLinearColor right)
	{
		return !(left == right);
	}

	public bool Equals(FInterpCurvePointLinearColor other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FInterpCurvePointLinearColor other)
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
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.InterpCurvePointLinearColor", ref _ScriptStructPtr);
	}
}
