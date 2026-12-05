using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 12)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Character/MaterialController/SMaterialControllerLoopTime.SMaterialControllerLoopTime")]
public struct SMaterialControllerLoopTime(float Start, float Loop, float End) : IEqualityOperators<SMaterialControllerLoopTime, SMaterialControllerLoopTime, bool>, IEquatable<SMaterialControllerLoopTime>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public float Start = Start;

	[FieldOffset(4)]
	public float Loop = Loop;

	[FieldOffset(8)]
	public float End = End;

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Character/MaterialController/SMaterialControllerLoopTime.SMaterialControllerLoopTime";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SMaterialControllerLoopTime left, SMaterialControllerLoopTime right)
	{
		if (left.Start == right.Start && left.Loop == right.Loop)
		{
			return left.End == right.End;
		}
		return false;
	}

	public static bool operator !=(SMaterialControllerLoopTime left, SMaterialControllerLoopTime right)
	{
		return !(left == right);
	}

	public bool Equals(SMaterialControllerLoopTime other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SMaterialControllerLoopTime other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Start, Loop, End);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Render/RuntimeBP/Character/MaterialController/SMaterialControllerLoopTime.SMaterialControllerLoopTime", ref _ScriptStructPtr));
	}
}
