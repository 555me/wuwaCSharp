using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Fight.Struct;

[StructLayout(LayoutKind.Explicit, Pack = 8, Size = 32)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Fight/Struct/SGravityHookLockInfo.SGravityHookLockInfo")]
public struct SGravityHookLockInfo(bool IsValid, FVectorDouble Location) : IEqualityOperators<SGravityHookLockInfo, SGravityHookLockInfo, bool>, IEquatable<SGravityHookLockInfo>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public bool IsValid = IsValid;

	[FieldOffset(8)]
	public FVectorDouble Location = Location;

	public const string __ObjectPath = "/Game/Aki/Data/Fight/Struct/SGravityHookLockInfo.SGravityHookLockInfo";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SGravityHookLockInfo left, SGravityHookLockInfo right)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (left.IsValid == right.IsValid)
		{
			return left.Location == right.Location;
		}
		return false;
	}

	public static bool operator !=(SGravityHookLockInfo left, SGravityHookLockInfo right)
	{
		return !(left == right);
	}

	public bool Equals(SGravityHookLockInfo other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SGravityHookLockInfo other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return HashCode.Combine<bool, FVectorDouble>(IsValid, Location);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Fight/Struct/SGravityHookLockInfo.SGravityHookLockInfo", ref _ScriptStructPtr));
	}
}
