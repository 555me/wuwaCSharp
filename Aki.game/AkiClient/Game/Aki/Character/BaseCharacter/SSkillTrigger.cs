using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SSkillTrigger.SSkillTrigger")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SSkillTrigger : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SSkillTrigger.SSkillTrigger";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_TriggerType;

	internal static int __PropertyOffset_TriggerPreset;

	private TArray<string>? _TriggerPreset;

	internal static int __PropertyOffset_TriggerParams;

	internal static int __PropertyOffset_TriggerFormula;

	internal static int __PropertyOffset_TriggerTarget;

	internal static int __PropertyOffset_TriggerTargetSocket;

	public unsafe string TriggerType
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerType));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerType), value);
		}
	}

	public TArray<string> TriggerPreset
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TriggerPreset ?? (_TriggerPreset = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerPreset, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(TriggerPreset, value);
		}
	}

	public unsafe string TriggerParams
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerParams));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerParams), value);
		}
	}

	public unsafe string TriggerFormula
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerFormula));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerFormula), value);
		}
	}

	public unsafe string TriggerTarget
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerTarget));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerTarget), value);
		}
	}

	public unsafe string TriggerTargetSocket
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerTargetSocket));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerTargetSocket), value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SSkillTrigger.SSkillTrigger", ref _ScriptStructPtr));
	}

	public SSkillTrigger()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SSkillTrigger(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SSkillTrigger(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SSkillTrigger(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SSkillTrigger(Pointer, MemoryOwner);
	}
}
