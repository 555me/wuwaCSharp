using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[StructLayout(LayoutKind.Explicit, Pack = 8, Size = 16)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SCounterAttackBuff.SCounterAttackBuff")]
public struct SCounterAttackBuff(long BuffID, int 层数) : IEqualityOperators<SCounterAttackBuff, SCounterAttackBuff, bool>, IEquatable<SCounterAttackBuff>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public long BuffID = BuffID;

	[FieldOffset(8)]
	public int 层数 = 层数;

	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SCounterAttackBuff.SCounterAttackBuff";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SCounterAttackBuff left, SCounterAttackBuff right)
	{
		if (left.BuffID == right.BuffID)
		{
			return left.层数 == right.层数;
		}
		return false;
	}

	public static bool operator !=(SCounterAttackBuff left, SCounterAttackBuff right)
	{
		return !(left == right);
	}

	public bool Equals(SCounterAttackBuff other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SCounterAttackBuff other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(BuffID, 层数);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SCounterAttackBuff.SCounterAttackBuff", ref _ScriptStructPtr));
	}
}
