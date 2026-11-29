using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Core.Fight;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 16)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Core/Fight/SReBulletDataObstacles.SReBulletDataObstacles")]
public struct SReBulletDataObstacles(FVector 检测位置, float 检测距离) : IEqualityOperators<SReBulletDataObstacles, SReBulletDataObstacles, bool>, IEquatable<SReBulletDataObstacles>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public FVector 检测位置 = 检测位置;

	[FieldOffset(12)]
	public float 检测距离 = 检测距离;

	public const string __ObjectPath = "/Game/Aki/Core/Fight/SReBulletDataObstacles.SReBulletDataObstacles";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SReBulletDataObstacles left, SReBulletDataObstacles right)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (left.检测位置 == right.检测位置)
		{
			return left.检测距离 == right.检测距离;
		}
		return false;
	}

	public static bool operator !=(SReBulletDataObstacles left, SReBulletDataObstacles right)
	{
		return !(left == right);
	}

	public bool Equals(SReBulletDataObstacles other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SReBulletDataObstacles other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return HashCode.Combine<FVector, float>(检测位置, 检测距离);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Core/Fight/SReBulletDataObstacles.SReBulletDataObstacles", ref _ScriptStructPtr));
	}
}
