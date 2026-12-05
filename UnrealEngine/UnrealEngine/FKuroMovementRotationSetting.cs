using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 24)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(24, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 24)]
[UnrealObjectPath("/Script/Engine.KuroMovementRotationSetting")]
public struct FKuroMovementRotationSetting(float MaxRotationSpeed, float MaxAngleOffset, float MinRotationSpeed, float MinAngleOffset, int CurveType, float CurveN) : IEqualityOperators<FKuroMovementRotationSetting, FKuroMovementRotationSetting, bool>, IEquatable<FKuroMovementRotationSetting>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public readonly float MaxRotationSpeed = MaxRotationSpeed;

	[FieldOffset(4)]
	public readonly float MaxAngleOffset = MaxAngleOffset;

	[FieldOffset(8)]
	public readonly float MinRotationSpeed = MinRotationSpeed;

	[FieldOffset(12)]
	public readonly float MinAngleOffset = MinAngleOffset;

	[FieldOffset(16)]
	public readonly int CurveType = CurveType;

	[FieldOffset(20)]
	public readonly float CurveN = CurveN;

	public const string __ObjectPath = "/Script/Engine.KuroMovementRotationSetting";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FKuroMovementRotationSetting left, FKuroMovementRotationSetting right)
	{
		if (left.MaxRotationSpeed == right.MaxRotationSpeed && left.MaxAngleOffset == right.MaxAngleOffset && left.MinRotationSpeed == right.MinRotationSpeed && left.MinAngleOffset == right.MinAngleOffset && left.CurveType == right.CurveType)
		{
			return left.CurveN == right.CurveN;
		}
		return false;
	}

	public static bool operator !=(FKuroMovementRotationSetting left, FKuroMovementRotationSetting right)
	{
		return !(left == right);
	}

	public bool Equals(FKuroMovementRotationSetting other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FKuroMovementRotationSetting other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(MaxRotationSpeed, MaxAngleOffset, MinRotationSpeed, MinAngleOffset, CurveType, CurveN);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.KuroMovementRotationSetting", ref _ScriptStructPtr);
	}
}
