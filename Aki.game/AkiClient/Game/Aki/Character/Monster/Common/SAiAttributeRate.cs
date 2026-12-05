using System;
using System.Numerics;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Protocol;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.Monster.Common;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 20)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/Monster/Common/SAiAttributeRate.SAiAttributeRate")]
public struct SAiAttributeRate(TEnumAsByte<EAttributeType> Numerator, TEnumAsByte<EAttributeType> Denominator, FFloatRange Range) : IEqualityOperators<SAiAttributeRate, SAiAttributeRate, bool>, IEquatable<SAiAttributeRate>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public TEnumAsByte<EAttributeType> Numerator = Numerator;

	[FieldOffset(1)]
	public TEnumAsByte<EAttributeType> Denominator = Denominator;

	[FieldOffset(4)]
	public FFloatRange Range = Range;

	public const string __ObjectPath = "/Game/Aki/Character/Monster/Common/SAiAttributeRate.SAiAttributeRate";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SAiAttributeRate left, SAiAttributeRate right)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (left.Numerator == right.Numerator && left.Denominator == right.Denominator)
		{
			return left.Range == right.Range;
		}
		return false;
	}

	public static bool operator !=(SAiAttributeRate left, SAiAttributeRate right)
	{
		return !(left == right);
	}

	public bool Equals(SAiAttributeRate other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SAiAttributeRate other)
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
		return HashCode.Combine<TEnumAsByte<EAttributeType>, TEnumAsByte<EAttributeType>, FFloatRange>(Numerator, Denominator, Range);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/Monster/Common/SAiAttributeRate.SAiAttributeRate", ref _ScriptStructPtr));
	}
}
