using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.AIGearStrategy.AIRaceStrategy;

[UnrealObjectPath("/Game/Aki/Data/AIGearStrategy/AIRaceStrategy/SAiRaceStrategyCorrectionBySpeed.SAiRaceStrategyCorrectionBySpeed")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SAiRaceStrategyCorrectionBySpeed : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/AIGearStrategy/AIRaceStrategy/SAiRaceStrategyCorrectionBySpeed.SAiRaceStrategyCorrectionBySpeed";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Enable;

	internal static int __PropertyOffset_CalcTargetSpeedByDeltaAbsSpeedConfig;

	private TArray<SAiRaceStrategyOneParamFunction>? _CalcTargetSpeedByDeltaAbsSpeedConfig;

	internal static int __PropertyOffset_CalcTargetSpeedByRivalAbsSpeedConfig;

	private TArray<SAiRaceStrategyOneParamFunction>? _CalcTargetSpeedByRivalAbsSpeedConfig;

	public unsafe bool Enable
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Enable);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Enable) = value;
		}
	}

	public TArray<SAiRaceStrategyOneParamFunction> CalcTargetSpeedByDeltaAbsSpeedConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CalcTargetSpeedByDeltaAbsSpeedConfig ?? (_CalcTargetSpeedByDeltaAbsSpeedConfig = new TArray<SAiRaceStrategyOneParamFunction>(((UnrealObject)this).NativePtr + __PropertyOffset_CalcTargetSpeedByDeltaAbsSpeedConfig, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SAiRaceStrategyOneParamFunction>(CalcTargetSpeedByDeltaAbsSpeedConfig, value);
		}
	}

	public TArray<SAiRaceStrategyOneParamFunction> CalcTargetSpeedByRivalAbsSpeedConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CalcTargetSpeedByRivalAbsSpeedConfig ?? (_CalcTargetSpeedByRivalAbsSpeedConfig = new TArray<SAiRaceStrategyOneParamFunction>(((UnrealObject)this).NativePtr + __PropertyOffset_CalcTargetSpeedByRivalAbsSpeedConfig, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SAiRaceStrategyOneParamFunction>(CalcTargetSpeedByRivalAbsSpeedConfig, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/AIGearStrategy/AIRaceStrategy/SAiRaceStrategyCorrectionBySpeed.SAiRaceStrategyCorrectionBySpeed", ref _ScriptStructPtr));
	}

	public SAiRaceStrategyCorrectionBySpeed()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SAiRaceStrategyCorrectionBySpeed(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SAiRaceStrategyCorrectionBySpeed(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SAiRaceStrategyCorrectionBySpeed(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SAiRaceStrategyCorrectionBySpeed(Pointer, MemoryOwner);
	}
}
