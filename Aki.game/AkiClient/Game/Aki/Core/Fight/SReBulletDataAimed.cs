using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Core.Fight;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 12)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Core/Fight/SReBulletDataAimed.SReBulletDataAimed")]
public struct SReBulletDataAimed(bool 跟随骨骼发射, bool 初始旋转是否面向目标, bool 瞄准发射, float 瞄准子弹最大偏转角度, float 瞄准子弹最大射程) : IEqualityOperators<SReBulletDataAimed, SReBulletDataAimed, bool>, IEquatable<SReBulletDataAimed>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public bool 跟随骨骼发射 = 跟随骨骼发射;

	[FieldOffset(1)]
	public bool 初始旋转是否面向目标 = 初始旋转是否面向目标;

	[FieldOffset(2)]
	public bool 瞄准发射 = 瞄准发射;

	[FieldOffset(4)]
	public float 瞄准子弹最大偏转角度 = 瞄准子弹最大偏转角度;

	[FieldOffset(8)]
	public float 瞄准子弹最大射程 = 瞄准子弹最大射程;

	public const string __ObjectPath = "/Game/Aki/Core/Fight/SReBulletDataAimed.SReBulletDataAimed";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SReBulletDataAimed left, SReBulletDataAimed right)
	{
		if (left.跟随骨骼发射 == right.跟随骨骼发射 && left.初始旋转是否面向目标 == right.初始旋转是否面向目标 && left.瞄准发射 == right.瞄准发射 && left.瞄准子弹最大偏转角度 == right.瞄准子弹最大偏转角度)
		{
			return left.瞄准子弹最大射程 == right.瞄准子弹最大射程;
		}
		return false;
	}

	public static bool operator !=(SReBulletDataAimed left, SReBulletDataAimed right)
	{
		return !(left == right);
	}

	public bool Equals(SReBulletDataAimed other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SReBulletDataAimed other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(跟随骨骼发射, 初始旋转是否面向目标, 瞄准发射, 瞄准子弹最大偏转角度, 瞄准子弹最大射程);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Core/Fight/SReBulletDataAimed.SReBulletDataAimed", ref _ScriptStructPtr));
	}
}
