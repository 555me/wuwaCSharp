using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Level.RailSlide;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 20)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Level/RailSlide/SRailSlideControlConfig.SRailSlideControlConfig")]
public struct SRailSlideControlConfig(float 阻尼, float 最大角速度, float 最大线速度, float 回归强度, float 输入系数) : IEqualityOperators<SRailSlideControlConfig, SRailSlideControlConfig, bool>, IEquatable<SRailSlideControlConfig>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public float 阻尼 = 阻尼;

	[FieldOffset(4)]
	public float 最大角速度 = 最大角速度;

	[FieldOffset(8)]
	public float 最大线速度 = 最大线速度;

	[FieldOffset(12)]
	public float 回归强度 = 回归强度;

	[FieldOffset(16)]
	public float 输入系数 = 输入系数;

	public const string __ObjectPath = "/Game/Aki/Data/Level/RailSlide/SRailSlideControlConfig.SRailSlideControlConfig";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SRailSlideControlConfig left, SRailSlideControlConfig right)
	{
		if (left.阻尼 == right.阻尼 && left.最大角速度 == right.最大角速度 && left.最大线速度 == right.最大线速度 && left.回归强度 == right.回归强度)
		{
			return left.输入系数 == right.输入系数;
		}
		return false;
	}

	public static bool operator !=(SRailSlideControlConfig left, SRailSlideControlConfig right)
	{
		return !(left == right);
	}

	public bool Equals(SRailSlideControlConfig other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SRailSlideControlConfig other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(阻尼, 最大角速度, 最大线速度, 回归强度, 输入系数);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Level/RailSlide/SRailSlideControlConfig.SRailSlideControlConfig", ref _ScriptStructPtr));
	}
}
