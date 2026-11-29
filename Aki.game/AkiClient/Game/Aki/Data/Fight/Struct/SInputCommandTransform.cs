using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Input.Structures;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Fight.Struct;

[UnrealObjectPath("/Game/Aki/Data/Fight/Struct/SInputCommandTransform.SInputCommandTransform")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SInputCommandTransform : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Fight/Struct/SInputCommandTransform.SInputCommandTransform";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Desc;

	internal static int __PropertyOffset_Action;

	internal static int __PropertyOffset_State;

	internal static int __PropertyOffset_Tag;

	internal static int __PropertyOffset_BehaviorConditionGroup;

	private TArray<SSkillBehaviorCondition>? _BehaviorConditionGroup;

	internal static int __PropertyOffset_BehaviorConditionFormula;

	internal static int __PropertyOffset_Command;

	private SInputCommand? _Command;

	internal static int __PropertyOffset_PriorityBelowExploreDerive;

	public unsafe string Desc
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Desc));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Desc), value);
		}
	}

	public unsafe TEnumAsByte<EInputAction> Action
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EInputAction>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Action));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Action), value);
		}
	}

	public unsafe TEnumAsByte<EInputState> State
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EInputState>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_State));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_State), value);
		}
	}

	public unsafe FGameplayTag Tag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tag), value);
		}
	}

	public TArray<SSkillBehaviorCondition> BehaviorConditionGroup
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BehaviorConditionGroup ?? (_BehaviorConditionGroup = new TArray<SSkillBehaviorCondition>(((UnrealObject)this).NativePtr + __PropertyOffset_BehaviorConditionGroup, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SSkillBehaviorCondition>(BehaviorConditionGroup, value);
		}
	}

	public unsafe string BehaviorConditionFormula
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BehaviorConditionFormula));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BehaviorConditionFormula), value);
		}
	}

	public SInputCommand Command
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Command ?? (_Command = new SInputCommand(((UnrealObject)this).NativePtr + __PropertyOffset_Command, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SInputCommand.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Command, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool PriorityBelowExploreDerive
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PriorityBelowExploreDerive);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PriorityBelowExploreDerive) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Fight/Struct/SInputCommandTransform.SInputCommandTransform", ref _ScriptStructPtr));
	}

	public SInputCommandTransform()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SInputCommandTransform(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SInputCommandTransform(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SInputCommandTransform(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SInputCommandTransform(Pointer, MemoryOwner);
	}
}
