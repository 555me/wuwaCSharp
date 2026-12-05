using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 32)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(32, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 32)]
[UnrealObjectPath("/Script/CoreUObject.InterpCurvePointVector2D")]
public struct FInterpCurvePointVector2D(float InVal, FVector2D OutVal, FVector2D ArriveTangent, FVector2D LeaveTangent, TEnumAsByte<EInterpCurveMode> InterpMode) : IEqualityOperators<FInterpCurvePointVector2D, FInterpCurvePointVector2D, bool>, IEquatable<FInterpCurvePointVector2D>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public float InVal = InVal;

	[FieldOffset(4)]
	public FVector2D OutVal = OutVal;

	[FieldOffset(12)]
	public FVector2D ArriveTangent = ArriveTangent;

	[FieldOffset(20)]
	public FVector2D LeaveTangent = LeaveTangent;

	[FieldOffset(28)]
	public TEnumAsByte<EInterpCurveMode> InterpMode = InterpMode;

	public const string __ObjectPath = "/Script/CoreUObject.InterpCurvePointVector2D";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FInterpCurvePointVector2D left, FInterpCurvePointVector2D right)
	{
		if (left.InVal == right.InVal && left.OutVal == right.OutVal && left.ArriveTangent == right.ArriveTangent && left.LeaveTangent == right.LeaveTangent)
		{
			return left.InterpMode == right.InterpMode;
		}
		return false;
	}

	public static bool operator !=(FInterpCurvePointVector2D left, FInterpCurvePointVector2D right)
	{
		return !(left == right);
	}

	public bool Equals(FInterpCurvePointVector2D other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FInterpCurvePointVector2D other)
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
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.InterpCurvePointVector2D", ref _ScriptStructPtr);
	}
}
