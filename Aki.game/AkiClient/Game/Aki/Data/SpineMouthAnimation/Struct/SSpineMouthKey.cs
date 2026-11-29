using System;
using System.Numerics;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.SpineMouthAnimation.Enum;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.SpineMouthAnimation.Struct;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 8)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/SpineMouthAnimation/Struct/SSpineMouthKey.SSpineMouthKey")]
public struct SSpineMouthKey(int TimeMs, TEnumAsByte<ESpineMouthShape> Shape) : IEqualityOperators<SSpineMouthKey, SSpineMouthKey, bool>, IEquatable<SSpineMouthKey>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public int TimeMs = TimeMs;

	[FieldOffset(4)]
	public TEnumAsByte<ESpineMouthShape> Shape = Shape;

	public const string __ObjectPath = "/Game/Aki/Data/SpineMouthAnimation/Struct/SSpineMouthKey.SSpineMouthKey";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SSpineMouthKey left, SSpineMouthKey right)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (left.TimeMs == right.TimeMs)
		{
			return left.Shape == right.Shape;
		}
		return false;
	}

	public static bool operator !=(SSpineMouthKey left, SSpineMouthKey right)
	{
		return !(left == right);
	}

	public bool Equals(SSpineMouthKey other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SSpineMouthKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return HashCode.Combine<int, TEnumAsByte<ESpineMouthShape>>(TimeMs, Shape);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/SpineMouthAnimation/Struct/SSpineMouthKey.SSpineMouthKey", ref _ScriptStructPtr));
	}
}
