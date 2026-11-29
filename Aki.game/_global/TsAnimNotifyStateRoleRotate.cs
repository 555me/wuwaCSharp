using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateRoleRotate.TsAnimNotifyStateRoleRotate_C")]
public class TsAnimNotifyStateRoleRotate : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	private Rotator? TmpRotator;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateRoleRotate.TsAnimNotifyStateRoleRotate_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_旋转速度;

	private static int __PropertyOffset_是否自动朝向目标;

	private static int __PropertyOffset_TagContainer;

	private FGameplayTagContainer? _TagContainer;

	private static int __PropertyOffset_在横板模式中禁用;

	private static int __PropertyOffset_只在横板模式中生效;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 旋转速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转速度) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 是否自动朝向目标
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否自动朝向目标);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否自动朝向目标) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	private FGameplayTagContainer TagContainer
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _TagContainer;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_TagContainer, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_TagContainer = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_TagContainer, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 在横板模式中禁用
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_在横板模式中禁用);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_在横板模式中禁用) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 只在横板模式中生效
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_只在横板模式中生效);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_只在横板模式中生效) = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyBegin(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateRoleRotate) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyBegin_Implementation(meshComp, animation, totalDuration);
		}
		__K2_NotifyBegin_FunctionParams* ptr = (__K2_NotifyBegin_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyBegin_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).TotalDuration = totalDuration;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyBegin_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyBegin_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		Init();
		if (((UActorComponent)meshComp).GetOwner() is TsBaseCharacter tsBaseCharacter)
		{
			Entity entityNoBlueprint = tsBaseCharacter.GetEntityNoBlueprint();
			if (entityNoBlueprint == null || !((ObjectBase)entityNoBlueprint).Valid)
			{
				return false;
			}
			if (在横板模式中禁用)
			{
				CharacterSplineMoveComponent component = entityNoBlueprint.GetComponent<CharacterSplineMoveComponent>();
				if (component != null && ((EntityComponent)component).Active)
				{
					return false;
				}
			}
			else if (只在横板模式中生效)
			{
				CharacterSplineMoveComponent component2 = entityNoBlueprint.GetComponent<CharacterSplineMoveComponent>();
				if (component2 == null || !((EntityComponent)component2).Active)
				{
					return false;
				}
			}
			CharacterSkillComponent component3 = entityNoBlueprint.GetComponent<CharacterSkillComponent>();
			if (component3 != null && ((EntityComponent)component3).Valid)
			{
				component3.SetSkillRotateToTarget(是否自动朝向目标, useRotateOffset: false, 0f);
				return true;
			}
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyTick(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float frameDeltaTime)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateRoleRotate) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyTick"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyTick_Implementation(meshComp, animation, frameDeltaTime);
		}
		__K2_NotifyTick_FunctionParams* ptr = (__K2_NotifyTick_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyTick_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyTick_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyTick_FunctionParams)ptr).FrameDeltaTime = frameDeltaTime;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyTick_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyTick_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float frameDeltaTime)
	{
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		if (((UActorComponent)meshComp).GetOwner() is TsBaseCharacter tsBaseCharacter)
		{
			UBaseAbilitySystemComponent abilitySystemComponent = ((ABaseCharacter)tsBaseCharacter).AbilitySystemComponent;
			if (abilitySystemComponent != null)
			{
				FGameplayTagContainer tagContainer = TagContainer;
				if (abilitySystemComponent.HasAnyGameplayTag(ref tagContainer))
				{
					goto IL_01bd;
				}
			}
			CharacterActorComponent? characterActorComponent = tsBaseCharacter.CharacterActorComponent;
			Entity val = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
			if (val == null || !((ObjectBase)val).Valid)
			{
				return false;
			}
			if (在横板模式中禁用)
			{
				CharacterSplineMoveComponent component = val.GetComponent<CharacterSplineMoveComponent>();
				if (component != null && ((EntityComponent)component).Active)
				{
					return false;
				}
			}
			else if (只在横板模式中生效)
			{
				CharacterSplineMoveComponent component2 = val.GetComponent<CharacterSplineMoveComponent>();
				if (component2 == null || !((EntityComponent)component2).Active)
				{
					return false;
				}
			}
			CharacterSkillComponent component3 = val.GetComponent<CharacterSkillComponent>();
			if (component3 == null || !((EntityComponent)component3).Valid)
			{
				return false;
			}
			CharacterUnifiedStateComponent component4 = val.GetComponent<CharacterUnifiedStateComponent>();
			if (component4 != null && component4.PositionState == ECharPositionState.Ride)
			{
				return false;
			}
			if (是否自动朝向目标)
			{
				component3.SetSkillRotateToTarget(component3.GetSkillTargetForAns()?.Valid ?? false, useRotateOffset: false, 0f);
				component3.SetSkillRotateSpeed(旋转速度);
			}
			else
			{
				CharacterActorComponent characterActorComponent2 = tsBaseCharacter.CharacterActorComponent;
				Vector inputDirectProxy = characterActorComponent2.InputDirectProxy;
				if (!inputDirectProxy.IsNearlyZero(9.999999747378752E-05))
				{
					Vector actorForwardProxy = characterActorComponent2.ActorForwardProxy;
					double d = MathUtils.Instance.Clamp(actorForwardProxy.DotProduct(inputDirectProxy), -1.0, 1.0);
					GravityUtils.Instance.RotatorInterpConstantToForActor(characterActorComponent2, characterActorComponent2.ActorRotationProxy, characterActorComponent2.InputRotatorProxy, frameDeltaTime, (float)Math.Acos(d) * 57.29578f / 180f * 旋转速度, TmpRotator);
					return characterActorComponent2.SetActorRotationWithPriority(TmpRotator.ToUeRotator(), "TsAnimNotifyStateRoleRotate", ESetRotationPriority.Movement, clearMeshRotationBuffer: true);
				}
			}
			return true;
		}
		goto IL_01bd;
		IL_01bd:
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyEnd(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateRoleRotate) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyEnd_Implementation(meshComp, animation);
		}
		__K2_NotifyEnd_FunctionParams* ptr = (__K2_NotifyEnd_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyEnd_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyEnd_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyEnd_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyEnd_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		if (((UActorComponent)meshComp).GetOwner() is TsBaseCharacter { CharacterActorComponent: var characterActorComponent })
		{
			object obj;
			if (characterActorComponent == null)
			{
				obj = null;
			}
			else
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				obj = ((entity != null) ? entity.GetComponent<CharacterSkillComponent>() : null);
			}
			CharacterSkillComponent characterSkillComponent = (CharacterSkillComponent)obj;
			if (characterSkillComponent != null && ((EntityComponent)characterSkillComponent).Valid)
			{
				characterSkillComponent.SetSkillCanRotate(isRotate: false);
				return true;
			}
		}
		return false;
	}

	private void Init()
	{
		TmpRotator = Rotator.Create();
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateRoleRotate.TsAnimNotifyStateRoleRotate_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateRoleRotate()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateRoleRotate(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateRoleRotate(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = K2_NotifyBegin_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyTick_Implementation(__K2_NotifyTick_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyTick_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyTick_FunctionParams)__Params).Animation);
		((__K2_NotifyTick_FunctionParams)__Params).__Result = K2_NotifyTick_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyTick_FunctionParams)__Params).FrameDeltaTime);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyEnd_Implementation(__K2_NotifyEnd_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEnd_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEnd_FunctionParams)__Params).Animation);
		((__K2_NotifyEnd_FunctionParams)__Params).__Result = K2_NotifyEnd_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
