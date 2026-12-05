using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.AIGearStrategy.AIRaceStrategy;

[UnrealObjectPath("/Game/Aki/Data/AIGearStrategy/AIRaceStrategy/SAiRaceStrategyCorrectionByTime.SAiRaceStrategyCorrectionByTime")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SAiRaceStrategyCorrectionByTime : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/AIGearStrategy/AIRaceStrategy/SAiRaceStrategyCorrectionByTime.SAiRaceStrategyCorrectionByTime";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Enable;

	internal static int __PropertyOffset_CalcTargetSpeedByRunningTimeConfig;

	private TArray<SAiRaceStrategyOneParamFunction>? _CalcTargetSpeedByRunningTimeConfig;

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

	public TArray<SAiRaceStrategyOneParamFunction> CalcTargetSpeedByRunningTimeConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CalcTargetSpeedByRunningTimeConfig ?? (_CalcTargetSpeedByRunningTimeConfig = new TArray<SAiRaceStrategyOneParamFunction>(((UnrealObject)this).NativePtr + __PropertyOffset_CalcTargetSpeedByRunningTimeConfig, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SAiRaceStrategyOneParamFunction>(CalcTargetSpeedByRunningTimeConfig, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/AIGearStrategy/AIRaceStrategy/SAiRaceStrategyCorrectionByTime.SAiRaceStrategyCorrectionByTime", ref _ScriptStructPtr));
	}

	public SAiRaceStrategyCorrectionByTime()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SAiRaceStrategyCorrectionByTime(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SAiRaceStrategyCorrectionByTime(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SAiRaceStrategyCorrectionByTime(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SAiRaceStrategyCorrectionByTime(Pointer, MemoryOwner);
	}
}
