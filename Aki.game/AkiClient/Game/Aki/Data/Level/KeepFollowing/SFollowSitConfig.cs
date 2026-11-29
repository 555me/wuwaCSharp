using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Level.KeepFollowing;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 12)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Level/KeepFollowing/SFollowSitConfig.SFollowSitConfig")]
public struct SFollowSitConfig(bool Enable, int FindChairRadius, int ExitSitDownDistance) : IEqualityOperators<SFollowSitConfig, SFollowSitConfig, bool>, IEquatable<SFollowSitConfig>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public bool Enable = Enable;

	[FieldOffset(4)]
	public int FindChairRadius = FindChairRadius;

	[FieldOffset(8)]
	public int ExitSitDownDistance = ExitSitDownDistance;

	public const string __ObjectPath = "/Game/Aki/Data/Level/KeepFollowing/SFollowSitConfig.SFollowSitConfig";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SFollowSitConfig left, SFollowSitConfig right)
	{
		if (left.Enable == right.Enable && left.FindChairRadius == right.FindChairRadius)
		{
			return left.ExitSitDownDistance == right.ExitSitDownDistance;
		}
		return false;
	}

	public static bool operator !=(SFollowSitConfig left, SFollowSitConfig right)
	{
		return !(left == right);
	}

	public bool Equals(SFollowSitConfig other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SFollowSitConfig other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Enable, FindChairRadius, ExitSitDownDistance);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Level/KeepFollowing/SFollowSitConfig.SFollowSitConfig", ref _ScriptStructPtr));
	}
}
