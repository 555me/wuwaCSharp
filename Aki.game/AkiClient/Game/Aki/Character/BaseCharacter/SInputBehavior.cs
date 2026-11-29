using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SInputBehavior.SInputBehavior")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SInputBehavior : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SInputBehavior.SInputBehavior";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_BehaviorConditionArray;

	private TArray<SInputBehaviorCondition>? _BehaviorConditionArray;

	internal static int __PropertyOffset_ConditionFormula;

	internal static int __PropertyOffset_BehaviorActionTiming;

	internal static int __PropertyOffset_BehaviorActionArray;

	private TArray<SInputBehaviorAction>? _BehaviorActionArray;

	public TArray<SInputBehaviorCondition> BehaviorConditionArray
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BehaviorConditionArray ?? (_BehaviorConditionArray = new TArray<SInputBehaviorCondition>(((UnrealObject)this).NativePtr + __PropertyOffset_BehaviorConditionArray, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SInputBehaviorCondition>(BehaviorConditionArray, value);
		}
	}

	public unsafe string ConditionFormula
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConditionFormula));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConditionFormula), value);
		}
	}

	public unsafe TEnumAsByte<EInputBehaviorActionTiming> BehaviorActionTiming
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EInputBehaviorActionTiming>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BehaviorActionTiming));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BehaviorActionTiming), value);
		}
	}

	public TArray<SInputBehaviorAction> BehaviorActionArray
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BehaviorActionArray ?? (_BehaviorActionArray = new TArray<SInputBehaviorAction>(((UnrealObject)this).NativePtr + __PropertyOffset_BehaviorActionArray, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SInputBehaviorAction>(BehaviorActionArray, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SInputBehavior.SInputBehavior", ref _ScriptStructPtr));
	}

	public SInputBehavior()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SInputBehavior(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SInputBehavior(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SInputBehavior(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SInputBehavior(Pointer, MemoryOwner);
	}
}
