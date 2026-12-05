using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 28)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(28, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 28)]
[UnrealObjectPath("/Script/Engine.RichCurveKey")]
public struct FRichCurveKey(TEnumAsByte<ERichCurveInterpMode> InterpMode, TEnumAsByte<ERichCurveTangentMode> TangentMode, TEnumAsByte<ERichCurveTangentWeightMode> TangentWeightMode, float Time, float Value, float ArriveTangent, float ArriveTangentWeight, float LeaveTangent, float LeaveTangentWeight) : IEqualityOperators<FRichCurveKey, FRichCurveKey, bool>, IEquatable<FRichCurveKey>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public TEnumAsByte<ERichCurveInterpMode> InterpMode = InterpMode;

	[FieldOffset(1)]
	public TEnumAsByte<ERichCurveTangentMode> TangentMode = TangentMode;

	[FieldOffset(2)]
	public TEnumAsByte<ERichCurveTangentWeightMode> TangentWeightMode = TangentWeightMode;

	[FieldOffset(4)]
	public float Time = Time;

	[FieldOffset(8)]
	public float Value = Value;

	[FieldOffset(12)]
	public float ArriveTangent = ArriveTangent;

	[FieldOffset(16)]
	public float ArriveTangentWeight = ArriveTangentWeight;

	[FieldOffset(20)]
	public float LeaveTangent = LeaveTangent;

	[FieldOffset(24)]
	public float LeaveTangentWeight = LeaveTangentWeight;

	public const string __ObjectPath = "/Script/Engine.RichCurveKey";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FRichCurveKey left, FRichCurveKey right)
	{
		if (left.InterpMode == right.InterpMode && left.TangentMode == right.TangentMode && left.TangentWeightMode == right.TangentWeightMode && left.Time == right.Time && left.Value == right.Value && left.ArriveTangent == right.ArriveTangent && left.ArriveTangentWeight == right.ArriveTangentWeight && left.LeaveTangent == right.LeaveTangent)
		{
			return left.LeaveTangentWeight == right.LeaveTangentWeight;
		}
		return false;
	}

	public static bool operator !=(FRichCurveKey left, FRichCurveKey right)
	{
		return !(left == right);
	}

	public bool Equals(FRichCurveKey other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FRichCurveKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		HashCode hashCode = default;
		hashCode.Add(InterpMode);
		hashCode.Add(TangentMode);
		hashCode.Add(TangentWeightMode);
		hashCode.Add(Time);
		hashCode.Add(Value);
		hashCode.Add(ArriveTangent);
		hashCode.Add(ArriveTangentWeight);
		hashCode.Add(LeaveTangent);
		hashCode.Add(LeaveTangentWeight);
		return hashCode.ToHashCode();
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.RichCurveKey", ref _ScriptStructPtr);
	}
}
