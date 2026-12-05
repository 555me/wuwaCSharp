using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Entity.Struct;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 8)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Entity/Struct/SEntityTimeDilation.SEntityTimeDilation")]
public struct SEntityTimeDilation(int SourceType, float TimeDilation) : IEqualityOperators<SEntityTimeDilation, SEntityTimeDilation, bool>, IEquatable<SEntityTimeDilation>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public int SourceType = SourceType;

	[FieldOffset(4)]
	public float TimeDilation = TimeDilation;

	public const string __ObjectPath = "/Game/Aki/Data/Entity/Struct/SEntityTimeDilation.SEntityTimeDilation";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SEntityTimeDilation left, SEntityTimeDilation right)
	{
		if (left.SourceType == right.SourceType)
		{
			return left.TimeDilation == right.TimeDilation;
		}
		return false;
	}

	public static bool operator !=(SEntityTimeDilation left, SEntityTimeDilation right)
	{
		return !(left == right);
	}

	public bool Equals(SEntityTimeDilation other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SEntityTimeDilation other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(SourceType, TimeDilation);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Entity/Struct/SEntityTimeDilation.SEntityTimeDilation", ref _ScriptStructPtr));
	}
}
