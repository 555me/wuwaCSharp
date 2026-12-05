using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.Input.Structures;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 8)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/Input/Structures/SInputHoldConfig.SInputHoldConfig")]
public struct SInputHoldConfig(float 触发时间, bool 连续触发) : IEqualityOperators<SInputHoldConfig, SInputHoldConfig, bool>, IEquatable<SInputHoldConfig>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public float 触发时间 = 触发时间;

	[FieldOffset(4)]
	public bool 连续触发 = 连续触发;

	public const string __ObjectPath = "/Game/Aki/Character/Input/Structures/SInputHoldConfig.SInputHoldConfig";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SInputHoldConfig left, SInputHoldConfig right)
	{
		if (left.触发时间 == right.触发时间)
		{
			return left.连续触发 == right.连续触发;
		}
		return false;
	}

	public static bool operator !=(SInputHoldConfig left, SInputHoldConfig right)
	{
		return !(left == right);
	}

	public bool Equals(SInputHoldConfig other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SInputHoldConfig other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(触发时间, 连续触发);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/Input/Structures/SInputHoldConfig.SInputHoldConfig", ref _ScriptStructPtr));
	}
}
