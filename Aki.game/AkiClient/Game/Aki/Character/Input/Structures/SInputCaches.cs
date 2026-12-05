using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.Input.Structures;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 12)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/Input/Structures/SInputCaches.SInputCaches")]
public struct SInputCaches(float 按下, float 抬起, float 长按) : IEqualityOperators<SInputCaches, SInputCaches, bool>, IEquatable<SInputCaches>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public float 按下 = 按下;

	[FieldOffset(4)]
	public float 抬起 = 抬起;

	[FieldOffset(8)]
	public float 长按 = 长按;

	public const string __ObjectPath = "/Game/Aki/Character/Input/Structures/SInputCaches.SInputCaches";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SInputCaches left, SInputCaches right)
	{
		if (left.按下 == right.按下 && left.抬起 == right.抬起)
		{
			return left.长按 == right.长按;
		}
		return false;
	}

	public static bool operator !=(SInputCaches left, SInputCaches right)
	{
		return !(left == right);
	}

	public bool Equals(SInputCaches other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SInputCaches other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(按下, 抬起, 长按);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/Input/Structures/SInputCaches.SInputCaches", ref _ScriptStructPtr));
	}
}
