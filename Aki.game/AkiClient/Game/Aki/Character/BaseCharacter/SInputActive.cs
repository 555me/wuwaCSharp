using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SInputActive.SInputActive")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SInputActive : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SInputActive.SInputActive";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_InputActiveConditionGroup;

	private TArray<SInputActiveCondition>? _InputActiveConditionGroup;

	internal static int __PropertyOffset_InputActiveConditionFormula;

	public TArray<SInputActiveCondition> InputActiveConditionGroup
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _InputActiveConditionGroup ?? (_InputActiveConditionGroup = new TArray<SInputActiveCondition>(((UnrealObject)this).NativePtr + __PropertyOffset_InputActiveConditionGroup, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SInputActiveCondition>(InputActiveConditionGroup, value);
		}
	}

	public unsafe string InputActiveConditionFormula
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputActiveConditionFormula));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputActiveConditionFormula), value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SInputActive.SInputActive", ref _ScriptStructPtr));
	}

	public SInputActive()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SInputActive(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SInputActive(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SInputActive(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SInputActive(Pointer, MemoryOwner);
	}
}
