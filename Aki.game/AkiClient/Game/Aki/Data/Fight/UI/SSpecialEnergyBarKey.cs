using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Fight.UI;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 8)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Fight/UI/SSpecialEnergyBarKey.SSpecialEnergyBarKey")]
public struct SSpecialEnergyBarKey(int Action, int ActionType) : IEqualityOperators<SSpecialEnergyBarKey, SSpecialEnergyBarKey, bool>, IEquatable<SSpecialEnergyBarKey>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public int Action = Action;

	[FieldOffset(4)]
	public int ActionType = ActionType;

	public const string __ObjectPath = "/Game/Aki/Data/Fight/UI/SSpecialEnergyBarKey.SSpecialEnergyBarKey";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SSpecialEnergyBarKey left, SSpecialEnergyBarKey right)
	{
		if (left.Action == right.Action)
		{
			return left.ActionType == right.ActionType;
		}
		return false;
	}

	public static bool operator !=(SSpecialEnergyBarKey left, SSpecialEnergyBarKey right)
	{
		return !(left == right);
	}

	public bool Equals(SSpecialEnergyBarKey other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SSpecialEnergyBarKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Action, ActionType);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Fight/UI/SSpecialEnergyBarKey.SSpecialEnergyBarKey", ref _ScriptStructPtr));
	}
}
