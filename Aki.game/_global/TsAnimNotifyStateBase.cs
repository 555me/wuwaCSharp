using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateBase.TsAnimNotifyStateBase_C")]
public abstract class TsAnimNotifyStateBase : UKuroAnimNotifyState, IUnrealUObject, IUnrealObject
{
	private HashSet<USkeletalMeshComponent>? ConditionFail;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateBase.TsAnimNotifyStateBase_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_ANS执行的前提条件;

	private TArray<SSkillBehaviorCondition>? _ANS执行的前提条件;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<SSkillBehaviorCondition> ANS执行的前提条件
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ANS执行的前提条件 ?? (_ANS执行的前提条件 = new TArray<SSkillBehaviorCondition>(((UnrealObject)this).NativePtr + __PropertyOffset_ANS执行的前提条件, (UnrealObject)(object)this));
		}
	}

	protected bool SetConditionFail(USkeletalMeshComponent? meshComp)
	{
		if (ConditionFail == null)
		{
			ConditionFail = new HashSet<USkeletalMeshComponent>();
		}
		if (meshComp != null)
		{
			ConditionFail.Add(meshComp);
		}
		return false;
	}

	protected bool GetConditionResult(USkeletalMeshComponent? meshComp)
	{
		if (meshComp == null)
		{
			return false;
		}
		HashSet<USkeletalMeshComponent>? conditionFail = ConditionFail;
		if (conditionFail != null && conditionFail.Contains(meshComp))
		{
			return false;
		}
		return true;
	}

	protected void ClearConditionResult(USkeletalMeshComponent? meshComp)
	{
		if (meshComp != null)
		{
			ConditionFail?.Remove(meshComp);
		}
	}

	protected IBeginSkillBehaviorConditionParam? CreateBeginConditionParam(USkeletalMeshComponent? meshComp)
	{
		if (!(((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null) is TsBaseCharacter { CharacterActorComponent: var characterActorComponent }))
		{
			return null;
		}
		Entity val = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		if (val == null)
		{
			return null;
		}
		CharacterSkillComponent component = val.GetComponent<CharacterSkillComponent>();
		Skill skill = component?.CurrentSkill;
		return new BeginSkillBehaviorConditionParam
		{
			Entity = val,
			SkillComponent = component,
			Skill = skill
		};
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_NotifyBeginConditionCheck(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		if (ANS执行的前提条件 == null || ANS执行的前提条件.Num() == 0)
		{
			return true;
		}
		IBeginSkillBehaviorConditionParam beginSkillBehaviorConditionParam = CreateBeginConditionParam(meshComp);
		if (beginSkillBehaviorConditionParam == null)
		{
			return SetConditionFail(meshComp);
		}
		if (SkillBehaviorCondition.SatisfyGroup(ANS执行的前提条件, string.Empty, beginSkillBehaviorConditionParam))
		{
			return true;
		}
		return SetConditionFail(meshComp);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_NotifyTickConditionCheck(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float frameDeltaTime)
	{
		return GetConditionResult(meshComp);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_NotifyEndConditionCheck(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		bool conditionResult = GetConditionResult(meshComp);
		ClearConditionResult(meshComp);
		return conditionResult;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateBase.TsAnimNotifyStateBase_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateBase(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBeginConditionCheck_Implementation(__K2_NotifyBeginConditionCheck_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBeginConditionCheck_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBeginConditionCheck_FunctionParams)__Params).Animation);
		((__K2_NotifyBeginConditionCheck_FunctionParams)__Params).__Result = ((UKuroAnimNotifyState)this).K2_NotifyBeginConditionCheck(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBeginConditionCheck_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyTickConditionCheck_Implementation(__K2_NotifyTickConditionCheck_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyTickConditionCheck_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyTickConditionCheck_FunctionParams)__Params).Animation);
		((__K2_NotifyTickConditionCheck_FunctionParams)__Params).__Result = ((UKuroAnimNotifyState)this).K2_NotifyTickConditionCheck(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyTickConditionCheck_FunctionParams)__Params).FrameDeltaTime);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyEndConditionCheck_Implementation(__K2_NotifyEndConditionCheck_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEndConditionCheck_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEndConditionCheck_FunctionParams)__Params).Animation);
		((__K2_NotifyEndConditionCheck_FunctionParams)__Params).__Result = ((UKuroAnimNotifyState)this).K2_NotifyEndConditionCheck(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
