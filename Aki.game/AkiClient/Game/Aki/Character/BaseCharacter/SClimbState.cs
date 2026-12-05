using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 3)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SClimbState.SClimbState")]
public struct SClimbState(TEnumAsByte<EClimbState> 攀爬状态, TEnumAsByte<EEnterClimb> 进入攀爬类型, TEnumAsByte<EExitClimb> 退出攀爬类型) : IEqualityOperators<SClimbState, SClimbState, bool>, IEquatable<SClimbState>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public TEnumAsByte<EClimbState> 攀爬状态 = 攀爬状态;

	[FieldOffset(1)]
	public TEnumAsByte<EEnterClimb> 进入攀爬类型 = 进入攀爬类型;

	[FieldOffset(2)]
	public TEnumAsByte<EExitClimb> 退出攀爬类型 = 退出攀爬类型;

	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SClimbState.SClimbState";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SClimbState left, SClimbState right)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (left.攀爬状态 == right.攀爬状态 && left.进入攀爬类型 == right.进入攀爬类型)
		{
			return left.退出攀爬类型 == right.退出攀爬类型;
		}
		return false;
	}

	public static bool operator !=(SClimbState left, SClimbState right)
	{
		return !(left == right);
	}

	public bool Equals(SClimbState other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SClimbState other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		return HashCode.Combine<TEnumAsByte<EClimbState>, TEnumAsByte<EEnterClimb>, TEnumAsByte<EExitClimb>>(攀爬状态, 进入攀爬类型, 退出攀爬类型);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SClimbState.SClimbState", ref _ScriptStructPtr));
	}
}
