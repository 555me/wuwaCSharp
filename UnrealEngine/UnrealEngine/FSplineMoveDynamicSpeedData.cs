using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 16)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(16, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 16)]
[UnrealObjectPath("/Script/KuroComponent.SplineMoveDynamicSpeedData")]
public struct FSplineMoveDynamicSpeedData(float TargetSpeed, float Acceleration, float CurrentSpeed, float EndDis) : IEqualityOperators<FSplineMoveDynamicSpeedData, FSplineMoveDynamicSpeedData, bool>, IEquatable<FSplineMoveDynamicSpeedData>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public float TargetSpeed = TargetSpeed;

	[FieldOffset(4)]
	public float Acceleration = Acceleration;

	[FieldOffset(8)]
	public float CurrentSpeed = CurrentSpeed;

	[FieldOffset(12)]
	public float EndDis = EndDis;

	public const string __ObjectPath = "/Script/KuroComponent.SplineMoveDynamicSpeedData";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FSplineMoveDynamicSpeedData left, FSplineMoveDynamicSpeedData right)
	{
		if (left.TargetSpeed == right.TargetSpeed && left.Acceleration == right.Acceleration && left.CurrentSpeed == right.CurrentSpeed)
		{
			return left.EndDis == right.EndDis;
		}
		return false;
	}

	public static bool operator !=(FSplineMoveDynamicSpeedData left, FSplineMoveDynamicSpeedData right)
	{
		return !(left == right);
	}

	public bool Equals(FSplineMoveDynamicSpeedData other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FSplineMoveDynamicSpeedData other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(TargetSpeed, Acceleration, CurrentSpeed, EndDis);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroComponent.SplineMoveDynamicSpeedData", ref _ScriptStructPtr);
	}
}
