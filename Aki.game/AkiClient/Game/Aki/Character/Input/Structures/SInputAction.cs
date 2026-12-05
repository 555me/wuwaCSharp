using System;
using System.Numerics;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.Input.Enum;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.Input.Structures;

[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 2)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/Input/Structures/SInputAction.SInputAction")]
public struct SInputAction(TEnumAsByte<EInputAction> Action, TEnumAsByte<EInputState> State) : IEqualityOperators<SInputAction, SInputAction, bool>, IEquatable<SInputAction>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public TEnumAsByte<EInputAction> Action = Action;

	[FieldOffset(1)]
	public TEnumAsByte<EInputState> State = State;

	public const string __ObjectPath = "/Game/Aki/Character/Input/Structures/SInputAction.SInputAction";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SInputAction left, SInputAction right)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (left.Action == right.Action)
		{
			return left.State == right.State;
		}
		return false;
	}

	public static bool operator !=(SInputAction left, SInputAction right)
	{
		return !(left == right);
	}

	public bool Equals(SInputAction other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SInputAction other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return HashCode.Combine<TEnumAsByte<EInputAction>, TEnumAsByte<EInputState>>(Action, State);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/Input/Structures/SInputAction.SInputAction", ref _ScriptStructPtr));
	}
}
