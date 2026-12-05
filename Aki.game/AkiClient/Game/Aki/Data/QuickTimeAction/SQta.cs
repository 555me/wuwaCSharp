using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.QuickTimeAction;

[UnrealObjectPath("/Game/Aki/Data/QuickTimeAction/SQta.SQta")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SQta : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/QuickTimeAction/SQta.SQta";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Desc;

	internal static int __PropertyOffset_Priority;

	internal static int __PropertyOffset_AutonomousOnly;

	internal static int __PropertyOffset_ActiveCondition;

	private SQtaCondition? _ActiveCondition;

	internal static int __PropertyOffset_DeactiveCondition;

	private SQtaCondition? _DeactiveCondition;

	internal static int __PropertyOffset_BaseConfig;

	private SQtaBase? _BaseConfig;

	internal static int __PropertyOffset_Prompt;

	private TArray<SQtaPrompt>? _Prompt;

	internal static int __PropertyOffset_ResultAction;

	private TArray<SQtaResultAction>? _ResultAction;

	internal static int __PropertyOffset_EndActiveSkill;

	internal static int __PropertyOffset_EndSkillWhenDeactive;

	internal static int __PropertyOffset_HandleFailWhenInvalidStop;

	internal static int __PropertyOffset_StopWhenFightInputBlocked;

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

	public unsafe int Priority
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Priority);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Priority) = value;
		}
	}

	public unsafe bool AutonomousOnly
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutonomousOnly);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutonomousOnly) = value;
		}
	}

	public SQtaCondition ActiveCondition
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ActiveCondition ?? (_ActiveCondition = new SQtaCondition(((UnrealObject)this).NativePtr + __PropertyOffset_ActiveCondition, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SQtaCondition.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ActiveCondition, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SQtaCondition DeactiveCondition
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DeactiveCondition ?? (_DeactiveCondition = new SQtaCondition(((UnrealObject)this).NativePtr + __PropertyOffset_DeactiveCondition, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SQtaCondition.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_DeactiveCondition, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SQtaBase BaseConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BaseConfig ?? (_BaseConfig = new SQtaBase(((UnrealObject)this).NativePtr + __PropertyOffset_BaseConfig, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SQtaBase.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_BaseConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TArray<SQtaPrompt> Prompt
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Prompt ?? (_Prompt = new TArray<SQtaPrompt>(((UnrealObject)this).NativePtr + __PropertyOffset_Prompt, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SQtaPrompt>(Prompt, value);
		}
	}

	public TArray<SQtaResultAction> ResultAction
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultAction ?? (_ResultAction = new TArray<SQtaResultAction>(((UnrealObject)this).NativePtr + __PropertyOffset_ResultAction, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SQtaResultAction>(ResultAction, value);
		}
	}

	public unsafe bool EndActiveSkill
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndActiveSkill);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndActiveSkill) = value;
		}
	}

	public unsafe bool EndSkillWhenDeactive
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndSkillWhenDeactive);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndSkillWhenDeactive) = value;
		}
	}

	public unsafe bool HandleFailWhenInvalidStop
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HandleFailWhenInvalidStop);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HandleFailWhenInvalidStop) = value;
		}
	}

	public unsafe bool StopWhenFightInputBlocked
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_StopWhenFightInputBlocked);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_StopWhenFightInputBlocked) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/QuickTimeAction/SQta.SQta", ref _ScriptStructPtr));
	}

	public SQta()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SQta(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SQta(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SQta(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SQta(Pointer, MemoryOwner);
	}
}
