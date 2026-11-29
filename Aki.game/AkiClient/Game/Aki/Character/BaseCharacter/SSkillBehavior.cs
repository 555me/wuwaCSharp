using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SSkillBehavior.SSkillBehavior")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SSkillBehavior : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SSkillBehavior.SSkillBehavior";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_SkillBehaviorConditionGroup;

	private TArray<SSkillBehaviorCondition>? _SkillBehaviorConditionGroup;

	internal static int __PropertyOffset_SkillBehaviorConditionFormula;

	internal static int __PropertyOffset_SkillBehaviorActionGroup;

	private TArray<SSkillBehaviorAction>? _SkillBehaviorActionGroup;

	internal static int __PropertyOffset_SkillBehaviorContinue;

	public TArray<SSkillBehaviorCondition> SkillBehaviorConditionGroup
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkillBehaviorConditionGroup ?? (_SkillBehaviorConditionGroup = new TArray<SSkillBehaviorCondition>(((UnrealObject)this).NativePtr + __PropertyOffset_SkillBehaviorConditionGroup, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SSkillBehaviorCondition>(SkillBehaviorConditionGroup, value);
		}
	}

	public unsafe string SkillBehaviorConditionFormula
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillBehaviorConditionFormula));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillBehaviorConditionFormula), value);
		}
	}

	public TArray<SSkillBehaviorAction> SkillBehaviorActionGroup
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkillBehaviorActionGroup ?? (_SkillBehaviorActionGroup = new TArray<SSkillBehaviorAction>(((UnrealObject)this).NativePtr + __PropertyOffset_SkillBehaviorActionGroup, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SSkillBehaviorAction>(SkillBehaviorActionGroup, value);
		}
	}

	public unsafe bool SkillBehaviorContinue
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillBehaviorContinue);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillBehaviorContinue) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SSkillBehavior.SSkillBehavior", ref _ScriptStructPtr));
	}

	public SSkillBehavior()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SSkillBehavior(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SSkillBehavior(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SSkillBehavior(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SSkillBehavior(Pointer, MemoryOwner);
	}
}
