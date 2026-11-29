using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.AIGearStrategy.AIRaceStrategy;

[UnrealObjectPath("/Game/Aki/Data/AIGearStrategy/AIRaceStrategy/SAiRaceStrategyCorrectionByDistance.SAiRaceStrategyCorrectionByDistance")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SAiRaceStrategyCorrectionByDistance : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/AIGearStrategy/AIRaceStrategy/SAiRaceStrategyCorrectionByDistance.SAiRaceStrategyCorrectionByDistance";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Enable;

	internal static int __PropertyOffset_CalcTargetSpeedByDistanceBetweenConfig;

	private TArray<SAiRaceStrategyOneParamFunction>? _CalcTargetSpeedByDistanceBetweenConfig;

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

	public TArray<SAiRaceStrategyOneParamFunction> CalcTargetSpeedByDistanceBetweenConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CalcTargetSpeedByDistanceBetweenConfig ?? (_CalcTargetSpeedByDistanceBetweenConfig = new TArray<SAiRaceStrategyOneParamFunction>(((UnrealObject)this).NativePtr + __PropertyOffset_CalcTargetSpeedByDistanceBetweenConfig, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SAiRaceStrategyOneParamFunction>(CalcTargetSpeedByDistanceBetweenConfig, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/AIGearStrategy/AIRaceStrategy/SAiRaceStrategyCorrectionByDistance.SAiRaceStrategyCorrectionByDistance", ref _ScriptStructPtr));
	}

	public SAiRaceStrategyCorrectionByDistance()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SAiRaceStrategyCorrectionByDistance(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SAiRaceStrategyCorrectionByDistance(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SAiRaceStrategyCorrectionByDistance(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SAiRaceStrategyCorrectionByDistance(Pointer, MemoryOwner);
	}
}
