using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Effect.Data;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 28)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Effect/Data/SEffectColorParameter.SEffectColorParameter")]
public struct SEffectColorParameter(FName Name, FLinearColor Value) : IEqualityOperators<SEffectColorParameter, SEffectColorParameter, bool>, IEquatable<SEffectColorParameter>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public FName Name = Name;

	[FieldOffset(12)]
	public FLinearColor Value = Value;

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Effect/Data/SEffectColorParameter.SEffectColorParameter";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SEffectColorParameter left, SEffectColorParameter right)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (left.Name == right.Name)
		{
			return left.Value == right.Value;
		}
		return false;
	}

	public static bool operator !=(SEffectColorParameter left, SEffectColorParameter right)
	{
		return !(left == right);
	}

	public bool Equals(SEffectColorParameter other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SEffectColorParameter other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return HashCode.Combine<FName, FLinearColor>(Name, Value);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Render/RuntimeBP/Effect/Data/SEffectColorParameter.SEffectColorParameter", ref _ScriptStructPtr));
	}
}
