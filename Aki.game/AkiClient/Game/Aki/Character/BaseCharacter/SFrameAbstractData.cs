using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 8)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SFrameAbstractData.SFrameAbstractData")]
public struct SFrameAbstractData(bool EnableFrameAbstract, float EnableFrameAbstractDelta) : IEqualityOperators<SFrameAbstractData, SFrameAbstractData, bool>, IEquatable<SFrameAbstractData>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public bool EnableFrameAbstract = EnableFrameAbstract;

	[FieldOffset(4)]
	public float EnableFrameAbstractDelta = EnableFrameAbstractDelta;

	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SFrameAbstractData.SFrameAbstractData";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SFrameAbstractData left, SFrameAbstractData right)
	{
		if (left.EnableFrameAbstract == right.EnableFrameAbstract)
		{
			return left.EnableFrameAbstractDelta == right.EnableFrameAbstractDelta;
		}
		return false;
	}

	public static bool operator !=(SFrameAbstractData left, SFrameAbstractData right)
	{
		return !(left == right);
	}

	public bool Equals(SFrameAbstractData other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SFrameAbstractData other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(EnableFrameAbstract, EnableFrameAbstractDelta);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SFrameAbstractData.SFrameAbstractData", ref _ScriptStructPtr));
	}
}
