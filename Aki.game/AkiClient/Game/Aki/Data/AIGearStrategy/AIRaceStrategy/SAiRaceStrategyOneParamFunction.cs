using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.AIGearStrategy.AIRaceStrategy;

[UnrealObjectPath("/Game/Aki/Data/AIGearStrategy/AIRaceStrategy/SAiRaceStrategyOneParamFunction.SAiRaceStrategyOneParamFunction")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SAiRaceStrategyOneParamFunction : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/AIGearStrategy/AIRaceStrategy/SAiRaceStrategyOneParamFunction.SAiRaceStrategyOneParamFunction";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ParamRange;

	internal static int __PropertyOffset_FunctionType;

	internal static int __PropertyOffset_CoefficientList;

	private TArray<float>? _CoefficientList;

	public unsafe FFloatRange ParamRange
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FFloatRange>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ParamRange));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ParamRange), value);
		}
	}

	public unsafe TEnumAsByte<EAiRaceStrategyOneParamFuncType> FunctionType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EAiRaceStrategyOneParamFuncType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FunctionType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FunctionType), value);
		}
	}

	public TArray<float> CoefficientList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CoefficientList ?? (_CoefficientList = new TArray<float>(((UnrealObject)this).NativePtr + __PropertyOffset_CoefficientList, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<float>(CoefficientList, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/AIGearStrategy/AIRaceStrategy/SAiRaceStrategyOneParamFunction.SAiRaceStrategyOneParamFunction", ref _ScriptStructPtr));
	}

	public SAiRaceStrategyOneParamFunction()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SAiRaceStrategyOneParamFunction(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SAiRaceStrategyOneParamFunction(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SAiRaceStrategyOneParamFunction(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SAiRaceStrategyOneParamFunction(Pointer, MemoryOwner);
	}
}
