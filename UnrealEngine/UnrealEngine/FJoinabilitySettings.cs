using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 24)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(24, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 24)]
[UnrealObjectPath("/Script/CoreUObject.JoinabilitySettings")]
public struct FJoinabilitySettings(FName SessionName, bool bPublicSearchable, bool bAllowInvites, bool bJoinViaPresence, bool bJoinViaPresenceFriendsOnly, int MaxPlayers, int MaxPartySize) : IEqualityOperators<FJoinabilitySettings, FJoinabilitySettings, bool>, IEquatable<FJoinabilitySettings>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public FName SessionName = SessionName;

	[FieldOffset(12)]
	public bool bPublicSearchable = bPublicSearchable;

	[FieldOffset(13)]
	public bool bAllowInvites = bAllowInvites;

	[FieldOffset(14)]
	public bool bJoinViaPresence = bJoinViaPresence;

	[FieldOffset(15)]
	public bool bJoinViaPresenceFriendsOnly = bJoinViaPresenceFriendsOnly;

	[FieldOffset(16)]
	public int MaxPlayers = MaxPlayers;

	[FieldOffset(20)]
	public int MaxPartySize = MaxPartySize;

	public const string __ObjectPath = "/Script/CoreUObject.JoinabilitySettings";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FJoinabilitySettings left, FJoinabilitySettings right)
	{
		if (left.SessionName == right.SessionName && left.bPublicSearchable == right.bPublicSearchable && left.bAllowInvites == right.bAllowInvites && left.bJoinViaPresence == right.bJoinViaPresence && left.bJoinViaPresenceFriendsOnly == right.bJoinViaPresenceFriendsOnly && left.MaxPlayers == right.MaxPlayers)
		{
			return left.MaxPartySize == right.MaxPartySize;
		}
		return false;
	}

	public static bool operator !=(FJoinabilitySettings left, FJoinabilitySettings right)
	{
		return !(left == right);
	}

	public bool Equals(FJoinabilitySettings other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FJoinabilitySettings other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(SessionName, bPublicSearchable, bAllowInvites, bJoinViaPresence, bJoinViaPresenceFriendsOnly, MaxPlayers, MaxPartySize);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.JoinabilitySettings", ref _ScriptStructPtr);
	}
}
