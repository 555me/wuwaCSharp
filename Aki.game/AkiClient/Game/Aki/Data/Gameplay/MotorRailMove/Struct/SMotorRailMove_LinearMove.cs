using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Gameplay.MotorRailMove.Struct;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 8)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Gameplay/MotorRailMove/Struct/SMotorRailMove_LinearMove.SMotorRailMove_LinearMove")]
public struct SMotorRailMove_LinearMove(float MinSpeed, float MaxSpeed) : IEqualityOperators<SMotorRailMove_LinearMove, SMotorRailMove_LinearMove, bool>, IEquatable<SMotorRailMove_LinearMove>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public float MinSpeed = MinSpeed;

	[FieldOffset(4)]
	public float MaxSpeed = MaxSpeed;

	public const string __ObjectPath = "/Game/Aki/Data/Gameplay/MotorRailMove/Struct/SMotorRailMove_LinearMove.SMotorRailMove_LinearMove";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SMotorRailMove_LinearMove left, SMotorRailMove_LinearMove right)
	{
		if (left.MinSpeed == right.MinSpeed)
		{
			return left.MaxSpeed == right.MaxSpeed;
		}
		return false;
	}

	public static bool operator !=(SMotorRailMove_LinearMove left, SMotorRailMove_LinearMove right)
	{
		return !(left == right);
	}

	public bool Equals(SMotorRailMove_LinearMove other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SMotorRailMove_LinearMove other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(MinSpeed, MaxSpeed);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Gameplay/MotorRailMove/Struct/SMotorRailMove_LinearMove.SMotorRailMove_LinearMove", ref _ScriptStructPtr));
	}
}
