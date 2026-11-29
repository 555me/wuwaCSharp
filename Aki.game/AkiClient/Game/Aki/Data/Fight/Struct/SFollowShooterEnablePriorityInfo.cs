using System;
using System.Numerics;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Fight.Enum;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Fight.Struct;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 16)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Fight/Struct/SFollowShooterEnablePriorityInfo.SFollowShooterEnablePriorityInfo")]
public struct SFollowShooterEnablePriorityInfo(TEnumAsByte<BPEEnableFollowShooter> EnableType, int EnterSkillId, int ExitSkillId, bool EnterSkillReentrant) : IEqualityOperators<SFollowShooterEnablePriorityInfo, SFollowShooterEnablePriorityInfo, bool>, IEquatable<SFollowShooterEnablePriorityInfo>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public TEnumAsByte<BPEEnableFollowShooter> EnableType = EnableType;

	[FieldOffset(4)]
	public int EnterSkillId = EnterSkillId;

	[FieldOffset(8)]
	public int ExitSkillId = ExitSkillId;

	[FieldOffset(12)]
	public bool EnterSkillReentrant = EnterSkillReentrant;

	public const string __ObjectPath = "/Game/Aki/Data/Fight/Struct/SFollowShooterEnablePriorityInfo.SFollowShooterEnablePriorityInfo";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SFollowShooterEnablePriorityInfo left, SFollowShooterEnablePriorityInfo right)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (left.EnableType == right.EnableType && left.EnterSkillId == right.EnterSkillId && left.ExitSkillId == right.ExitSkillId)
		{
			return left.EnterSkillReentrant == right.EnterSkillReentrant;
		}
		return false;
	}

	public static bool operator !=(SFollowShooterEnablePriorityInfo left, SFollowShooterEnablePriorityInfo right)
	{
		return !(left == right);
	}

	public bool Equals(SFollowShooterEnablePriorityInfo other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SFollowShooterEnablePriorityInfo other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return HashCode.Combine<TEnumAsByte<BPEEnableFollowShooter>, int, int, bool>(EnableType, EnterSkillId, ExitSkillId, EnterSkillReentrant);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Fight/Struct/SFollowShooterEnablePriorityInfo.SFollowShooterEnablePriorityInfo", ref _ScriptStructPtr));
	}
}
