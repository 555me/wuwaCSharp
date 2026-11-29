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
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SSkillBehaviorCue.SSkillBehaviorCue")]
public struct SSkillBehaviorCue(long CueId, bool Stop) : IEqualityOperators<SSkillBehaviorCue, SSkillBehaviorCue, bool>, IEquatable<SSkillBehaviorCue>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public long CueId = CueId;

	[FieldOffset(8)]
	public bool Stop = Stop;

	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SSkillBehaviorCue.SSkillBehaviorCue";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SSkillBehaviorCue left, SSkillBehaviorCue right)
	{
		if (left.CueId == right.CueId)
		{
			return left.Stop == right.Stop;
		}
		return false;
	}

	public static bool operator !=(SSkillBehaviorCue left, SSkillBehaviorCue right)
	{
		return !(left == right);
	}

	public bool Equals(SSkillBehaviorCue other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SSkillBehaviorCue other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(CueId, Stop);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SSkillBehaviorCue.SSkillBehaviorCue", ref _ScriptStructPtr));
	}
}
