using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Core.Fight;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 8)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Core/Fight/SReBulletDataEntity.SReBulletDataEntity")]
public struct SReBulletDataEntity(int 实体ID, bool 是否随子弹销毁而销毁) : IEqualityOperators<SReBulletDataEntity, SReBulletDataEntity, bool>, IEquatable<SReBulletDataEntity>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public int 实体ID = 实体ID;

	[FieldOffset(4)]
	public bool 是否随子弹销毁而销毁 = 是否随子弹销毁而销毁;

	public const string __ObjectPath = "/Game/Aki/Core/Fight/SReBulletDataEntity.SReBulletDataEntity";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SReBulletDataEntity left, SReBulletDataEntity right)
	{
		if (left.实体ID == right.实体ID)
		{
			return left.是否随子弹销毁而销毁 == right.是否随子弹销毁而销毁;
		}
		return false;
	}

	public static bool operator !=(SReBulletDataEntity left, SReBulletDataEntity right)
	{
		return !(left == right);
	}

	public bool Equals(SReBulletDataEntity other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SReBulletDataEntity other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(实体ID, 是否随子弹销毁而销毁);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Core/Fight/SReBulletDataEntity.SReBulletDataEntity", ref _ScriptStructPtr));
	}
}
