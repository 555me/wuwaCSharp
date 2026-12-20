using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Fight.Struct;

[StructLayout(LayoutKind.Explicit, Pack = 8, Size = 24)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Fight/Struct/STeamCoopBulletItem.STeamCoopBulletItem")]
public struct STeamCoopBulletItem(FName 子弹命名, long 子弹Id) : IEqualityOperators<STeamCoopBulletItem, STeamCoopBulletItem, bool>, IEquatable<STeamCoopBulletItem>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public FName 子弹命名 = 子弹命名;

	[FieldOffset(16)]
	public long 子弹Id = 子弹Id;

	public const string __ObjectPath = "/Game/Aki/Data/Fight/Struct/STeamCoopBulletItem.STeamCoopBulletItem";

	private static nint _ScriptStructPtr;

	public static bool operator ==(STeamCoopBulletItem left, STeamCoopBulletItem right)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (left.子弹命名 == right.子弹命名)
		{
			return left.子弹Id == right.子弹Id;
		}
		return false;
	}

	public static bool operator !=(STeamCoopBulletItem left, STeamCoopBulletItem right)
	{
		return !(left == right);
	}

	public bool Equals(STeamCoopBulletItem other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is STeamCoopBulletItem other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return HashCode.Combine<FName, long>(子弹命名, 子弹Id);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Fight/Struct/STeamCoopBulletItem.STeamCoopBulletItem", ref _ScriptStructPtr));
	}
}
