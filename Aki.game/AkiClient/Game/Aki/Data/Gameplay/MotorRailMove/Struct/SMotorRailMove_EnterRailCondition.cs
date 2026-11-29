using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Gameplay.MotorRailMove.Struct;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 20)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Gameplay/MotorRailMove/Struct/SMotorRailMove_EnterRailCondition.SMotorRailMove_EnterRailCondition")]
public struct SMotorRailMove_EnterRailCondition(float MaxAngleBetweenForwardAndRailTangent, float MaxAngleBetweenUpAndRailUp, float MaxAngleBetweenVelocityAndRailTangent, float MinRailLenLeftAfterEnterRail, float MaxAngleBetweenTargetUpAndDirPlaneProjectionOfTargetToCurrent) : IEqualityOperators<SMotorRailMove_EnterRailCondition, SMotorRailMove_EnterRailCondition, bool>, IEquatable<SMotorRailMove_EnterRailCondition>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public float MaxAngleBetweenForwardAndRailTangent = MaxAngleBetweenForwardAndRailTangent;

	[FieldOffset(4)]
	public float MaxAngleBetweenUpAndRailUp = MaxAngleBetweenUpAndRailUp;

	[FieldOffset(8)]
	public float MaxAngleBetweenVelocityAndRailTangent = MaxAngleBetweenVelocityAndRailTangent;

	[FieldOffset(12)]
	public float MinRailLenLeftAfterEnterRail = MinRailLenLeftAfterEnterRail;

	[FieldOffset(16)]
	public float MaxAngleBetweenTargetUpAndDirPlaneProjectionOfTargetToCurrent = MaxAngleBetweenTargetUpAndDirPlaneProjectionOfTargetToCurrent;

	public const string __ObjectPath = "/Game/Aki/Data/Gameplay/MotorRailMove/Struct/SMotorRailMove_EnterRailCondition.SMotorRailMove_EnterRailCondition";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SMotorRailMove_EnterRailCondition left, SMotorRailMove_EnterRailCondition right)
	{
		if (left.MaxAngleBetweenForwardAndRailTangent == right.MaxAngleBetweenForwardAndRailTangent && left.MaxAngleBetweenUpAndRailUp == right.MaxAngleBetweenUpAndRailUp && left.MaxAngleBetweenVelocityAndRailTangent == right.MaxAngleBetweenVelocityAndRailTangent && left.MinRailLenLeftAfterEnterRail == right.MinRailLenLeftAfterEnterRail)
		{
			return left.MaxAngleBetweenTargetUpAndDirPlaneProjectionOfTargetToCurrent == right.MaxAngleBetweenTargetUpAndDirPlaneProjectionOfTargetToCurrent;
		}
		return false;
	}

	public static bool operator !=(SMotorRailMove_EnterRailCondition left, SMotorRailMove_EnterRailCondition right)
	{
		return !(left == right);
	}

	public bool Equals(SMotorRailMove_EnterRailCondition other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SMotorRailMove_EnterRailCondition other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(MaxAngleBetweenForwardAndRailTangent, MaxAngleBetweenUpAndRailUp, MaxAngleBetweenVelocityAndRailTangent, MinRailLenLeftAfterEnterRail, MaxAngleBetweenTargetUpAndDirPlaneProjectionOfTargetToCurrent);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Gameplay/MotorRailMove/Struct/SMotorRailMove_EnterRailCondition.SMotorRailMove_EnterRailCondition", ref _ScriptStructPtr));
	}
}
