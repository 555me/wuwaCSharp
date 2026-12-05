using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Level.Vehicle;

[StructLayout(LayoutKind.Explicit, Pack = 8, Size = 16)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Level/Vehicle/SFloatThresholdAndBuff.SFloatThresholdAndBuff")]
public struct SFloatThresholdAndBuff(float Threshold, long BuffId) : IEqualityOperators<SFloatThresholdAndBuff, SFloatThresholdAndBuff, bool>, IEquatable<SFloatThresholdAndBuff>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public float Threshold = Threshold;

	[FieldOffset(8)]
	public long BuffId = BuffId;

	public const string __ObjectPath = "/Game/Aki/Data/Level/Vehicle/SFloatThresholdAndBuff.SFloatThresholdAndBuff";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SFloatThresholdAndBuff left, SFloatThresholdAndBuff right)
	{
		if (left.Threshold == right.Threshold)
		{
			return left.BuffId == right.BuffId;
		}
		return false;
	}

	public static bool operator !=(SFloatThresholdAndBuff left, SFloatThresholdAndBuff right)
	{
		return !(left == right);
	}

	public bool Equals(SFloatThresholdAndBuff other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SFloatThresholdAndBuff other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Threshold, BuffId);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Level/Vehicle/SFloatThresholdAndBuff.SFloatThresholdAndBuff", ref _ScriptStructPtr));
	}
}
