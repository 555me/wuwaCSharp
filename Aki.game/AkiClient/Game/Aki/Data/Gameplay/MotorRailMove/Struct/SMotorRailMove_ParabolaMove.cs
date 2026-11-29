using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Gameplay.MotorRailMove.Struct;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 16)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Gameplay/MotorRailMove/Struct/SMotorRailMove_ParabolaMove.SMotorRailMove_ParabolaMove")]
public struct SMotorRailMove_ParabolaMove(float GravityAccelerationAbs, float Duration, float MinSpeedAlongRail, float MaxSpeedAlongRail) : IEqualityOperators<SMotorRailMove_ParabolaMove, SMotorRailMove_ParabolaMove, bool>, IEquatable<SMotorRailMove_ParabolaMove>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public float GravityAccelerationAbs = GravityAccelerationAbs;

	[FieldOffset(4)]
	public float Duration = Duration;

	[FieldOffset(8)]
	public float MinSpeedAlongRail = MinSpeedAlongRail;

	[FieldOffset(12)]
	public float MaxSpeedAlongRail = MaxSpeedAlongRail;

	public const string __ObjectPath = "/Game/Aki/Data/Gameplay/MotorRailMove/Struct/SMotorRailMove_ParabolaMove.SMotorRailMove_ParabolaMove";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SMotorRailMove_ParabolaMove left, SMotorRailMove_ParabolaMove right)
	{
		if (left.GravityAccelerationAbs == right.GravityAccelerationAbs && left.Duration == right.Duration && left.MinSpeedAlongRail == right.MinSpeedAlongRail)
		{
			return left.MaxSpeedAlongRail == right.MaxSpeedAlongRail;
		}
		return false;
	}

	public static bool operator !=(SMotorRailMove_ParabolaMove left, SMotorRailMove_ParabolaMove right)
	{
		return !(left == right);
	}

	public bool Equals(SMotorRailMove_ParabolaMove other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SMotorRailMove_ParabolaMove other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(GravityAccelerationAbs, Duration, MinSpeedAlongRail, MaxSpeedAlongRail);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Gameplay/MotorRailMove/Struct/SMotorRailMove_ParabolaMove.SMotorRailMove_ParabolaMove", ref _ScriptStructPtr));
	}
}
