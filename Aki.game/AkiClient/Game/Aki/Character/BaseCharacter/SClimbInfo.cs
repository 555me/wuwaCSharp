using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 28)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SClimbInfo.SClimbInfo")]
public struct SClimbInfo(FVector 攀爬速度向量, bool 攀爬移动中, FVector2D 攀爬输入向量, bool 攀爬受阻) : IEqualityOperators<SClimbInfo, SClimbInfo, bool>, IEquatable<SClimbInfo>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public FVector 攀爬速度向量 = 攀爬速度向量;

	[FieldOffset(12)]
	public bool 攀爬移动中 = 攀爬移动中;

	[FieldOffset(16)]
	public FVector2D 攀爬输入向量 = 攀爬输入向量;

	[FieldOffset(24)]
	public bool 攀爬受阻 = 攀爬受阻;

	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SClimbInfo.SClimbInfo";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SClimbInfo left, SClimbInfo right)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (left.攀爬速度向量 == right.攀爬速度向量 && left.攀爬移动中 == right.攀爬移动中 && left.攀爬输入向量 == right.攀爬输入向量)
		{
			return left.攀爬受阻 == right.攀爬受阻;
		}
		return false;
	}

	public static bool operator !=(SClimbInfo left, SClimbInfo right)
	{
		return !(left == right);
	}

	public bool Equals(SClimbInfo other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SClimbInfo other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		return HashCode.Combine<FVector, bool, FVector2D, bool>(攀爬速度向量, 攀爬移动中, 攀爬输入向量, 攀爬受阻);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SClimbInfo.SClimbInfo", ref _ScriptStructPtr));
	}
}
