using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.AnimNotifyState;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 12)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/AnimNotifyState/SGameplayResultSkillInfo.SGameplayResultSkillInfo")]
public struct SGameplayResultSkillInfo(int SkillId, bool IsWinResult, bool IsCheckStartTimeStamp, float TimeStampDelta) : IEqualityOperators<SGameplayResultSkillInfo, SGameplayResultSkillInfo, bool>, IEquatable<SGameplayResultSkillInfo>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public int SkillId = SkillId;

	[FieldOffset(4)]
	public bool IsWinResult = IsWinResult;

	[FieldOffset(5)]
	public bool IsCheckStartTimeStamp = IsCheckStartTimeStamp;

	[FieldOffset(8)]
	public float TimeStampDelta = TimeStampDelta;

	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/AnimNotifyState/SGameplayResultSkillInfo.SGameplayResultSkillInfo";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SGameplayResultSkillInfo left, SGameplayResultSkillInfo right)
	{
		if (left.SkillId == right.SkillId && left.IsWinResult == right.IsWinResult && left.IsCheckStartTimeStamp == right.IsCheckStartTimeStamp)
		{
			return left.TimeStampDelta == right.TimeStampDelta;
		}
		return false;
	}

	public static bool operator !=(SGameplayResultSkillInfo left, SGameplayResultSkillInfo right)
	{
		return !(left == right);
	}

	public bool Equals(SGameplayResultSkillInfo other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SGameplayResultSkillInfo other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(SkillId, IsWinResult, IsCheckStartTimeStamp, TimeStampDelta);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/AnimNotifyState/SGameplayResultSkillInfo.SGameplayResultSkillInfo", ref _ScriptStructPtr));
	}
}
