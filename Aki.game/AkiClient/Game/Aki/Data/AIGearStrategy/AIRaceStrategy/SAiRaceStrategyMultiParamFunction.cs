using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.AIGearStrategy.AIRaceStrategy;

[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 1)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/AIGearStrategy/AIRaceStrategy/SAiRaceStrategyMultiParamFunction.SAiRaceStrategyMultiParamFunction")]
public struct SAiRaceStrategyMultiParamFunction(TEnumAsByte<EAiRaceStrategyMultiParamFuncType> FunctionType) : IEqualityOperators<SAiRaceStrategyMultiParamFunction, SAiRaceStrategyMultiParamFunction, bool>, IEquatable<SAiRaceStrategyMultiParamFunction>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public TEnumAsByte<EAiRaceStrategyMultiParamFuncType> FunctionType = FunctionType;

	public const string __ObjectPath = "/Game/Aki/Data/AIGearStrategy/AIRaceStrategy/SAiRaceStrategyMultiParamFunction.SAiRaceStrategyMultiParamFunction";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SAiRaceStrategyMultiParamFunction left, SAiRaceStrategyMultiParamFunction right)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return left.FunctionType == right.FunctionType;
	}

	public static bool operator !=(SAiRaceStrategyMultiParamFunction left, SAiRaceStrategyMultiParamFunction right)
	{
		return !(left == right);
	}

	public bool Equals(SAiRaceStrategyMultiParamFunction other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SAiRaceStrategyMultiParamFunction other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return HashCode.Combine<TEnumAsByte<EAiRaceStrategyMultiParamFuncType>>(FunctionType);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/AIGearStrategy/AIRaceStrategy/SAiRaceStrategyMultiParamFunction.SAiRaceStrategyMultiParamFunction", ref _ScriptStructPtr));
	}
}
