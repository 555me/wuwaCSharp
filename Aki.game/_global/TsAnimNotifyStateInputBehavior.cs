using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateInputBehavior.TsAnimNotifyStateInputBehavior_C")]
public class TsAnimNotifyStateInputBehavior : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	private const float INTERRUPT_THRESHOLD = 0.05f;

	private readonly Dictionary<USkeletalMeshComponent, InputBehaviorAnsState> StateMap = new Dictionary<USkeletalMeshComponent, InputBehaviorAnsState>();

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateInputBehavior.TsAnimNotifyStateInputBehavior_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_输入行为;

	private TArray<SInputBehavior>? _输入行为;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<SInputBehavior> 输入行为
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _输入行为 ?? (_输入行为 = new TArray<SInputBehavior>(((UnrealObject)this).NativePtr + __PropertyOffset_输入行为, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SInputBehavior>(输入行为, value);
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateInputBehavior) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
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
		if (meshComp == null || animation == null)
		{
			return false;
		}
		CleanupState(meshComp);
		if (!(((UActorComponent)meshComp).GetOwner() is TsBaseCharacter { CharacterActorComponent: var characterActorComponent }))
		{
			return false;
		}
		Entity val = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		CharacterActorComponent characterActorComponent2 = ((val != null) ? val.GetComponent<CharacterActorComponent>() : null);
		CharacterInputComponent characterInputComponent = ((val != null) ? val.GetComponent<CharacterInputComponent>() : null);
		CharacterSkillComponent characterSkillComponent = ((val != null) ? val.GetComponent<CharacterSkillComponent>() : null);
		Skill skill = characterSkillComponent?.CurrentSkill;
		if (val == null || characterActorComponent2 == null || !characterActorComponent2.IsAutonomousProxy || characterInputComponent == null || characterSkillComponent == null || skill == null)
		{
			return false;
		}
		if (characterSkillComponent.IsSkillMontageInvalid(((UnrealUObject)animation).GetName()))
		{
			return false;
		}
		int num = 输入行为?.Num() ?? 0;
		if (num == 0)
		{
			Log.Instance.Error((ELogModule)285, (ELogAuthor)18, "输入行为ANS配置为空", new ReadOnlySpan<(string, object)>(("技能Id", (object)skill.SkillId)));
			return false;
		}
		for (int i = 0; i < num; i++)
		{
			if (输入行为.Get(i).BehaviorConditionArray.Num() == 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("技能Id", skill.SkillId);
				buffer[1] = ("行为索引", i);
				instance.Error((ELogModule)285, (ELogAuthor)18, "输入行为ANS存在空条件组，终止当前ANS", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
		}
		IInputBehaviorParam param = new IInputBehaviorParam
		{
			Entity = val,
			SkillComponent = characterSkillComponent,
			Skill = skill
		};
		double worldTimeSeconds = Time.Instance.WorldTimeSeconds;
		InputBehaviorInputHandler inputBehaviorInputHandler = new InputBehaviorInputHandler(输入行为, worldTimeSeconds, characterInputComponent);
		List<InputBehaviorRuntimeState> list = new List<InputBehaviorRuntimeState>();
		for (int j = 0; j < num; j++)
		{
			SInputBehavior sInputBehavior = 输入行为.Get(j);
			InputBehaviorConditionContext inputBehaviorConditionContext = InputBehaviorCondition.CreateContext(sInputBehavior, param);
			if (inputBehaviorConditionContext == null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("技能Id", skill.SkillId);
				buffer2[1] = ("行为索引", j);
				instance2.Error((ELogModule)285, (ELogAuthor)18, "输入行为ANS条件初始化失败，终止当前ANS", (ReadOnlySpan<(string, object)>)buffer2);
				return false;
			}
			list.Add(new InputBehaviorRuntimeState(sInputBehavior, inputBehaviorConditionContext));
		}
		InputBehaviorAnsState inputBehaviorAnsState = new InputBehaviorAnsState(param, inputBehaviorInputHandler, list, totalDuration);
		StateMap[meshComp] = inputBehaviorAnsState;
		inputBehaviorInputHandler.Start();
		ProcessConditions(meshComp, inputBehaviorAnsState, inputBehaviorInputHandler.ConsumeInputFrame());
		return true;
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateInputBehavior) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyTick"), StaticClass(), ref num, ref num2))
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
		if (meshComp == null || animation == null || !StateMap.TryGetValue(meshComp, out InputBehaviorAnsState value))
		{
			return false;
		}
		if (!IsStateValid(value, animation))
		{
			CleanupState(meshComp, value);
			return false;
		}
		ProcessConditions(meshComp, value, value.InputHandler.ConsumeInputFrame());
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateInputBehavior) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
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
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (meshComp == null || animation == null || !StateMap.TryGetValue(meshComp, out InputBehaviorAnsState value))
		{
			return false;
		}
		if (value.Executing || value.Executed || !IsStateValid(value, animation) || !IsNaturallyCompleted(value))
		{
			CleanupState(meshComp, value);
			return true;
		}
		ProcessConditions(meshComp, value, value.InputHandler.ConsumeInputFrame());
		if (!StateMap.TryGetValue(meshComp, out InputBehaviorAnsState value2) || value2 != value)
		{
			return true;
		}
		foreach (InputBehaviorRuntimeState behavior in value.Behaviors)
		{
			if (behavior.ConditionSatisfied && !behavior.DispatchAttempted && TEnumAsByte<EInputBehaviorActionTiming>.op_Implicit(behavior.Config.BehaviorActionTiming) == EInputBehaviorActionTiming.等待ANS完成时执行)
			{
				DispatchBehavior(meshComp, value, behavior);
				break;
			}
		}
		CleanupState(meshComp, value);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override string GetNotifyName()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateInputBehavior) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotifyState)this).GetNotifyName_Implementation();
		}
		__GetNotifyName_FunctionParams* ptr = (__GetNotifyName_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		string result = FString.ToString((void*)(&((__GetNotifyName_FunctionParams)ptr).__Result));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return result;
	}

	protected override string GetNotifyName_Implementation()
	{
		return "输入行为";
	}

	private bool IsStateValid(InputBehaviorAnsState state, UAnimSequenceBase animation)
	{
		if (state.Param.SkillComponent.CurrentSkill == state.Param.Skill)
		{
			return !state.Param.SkillComponent.IsSkillMontageInvalid(((UnrealUObject)animation).GetName());
		}
		return false;
	}

	private bool IsNaturallyCompleted(InputBehaviorAnsState state)
	{
		float num = MathF.Min(0.05f, state.TotalDuration * 0.5f);
		float currentTimeLength = ((UAnimNotifyState)this).GetCurrentTimeLength();
		if (currentTimeLength > 0f)
		{
			return currentTimeLength >= state.TotalDuration - num;
		}
		return false;
	}

	private bool ProcessConditions(USkeletalMeshComponent meshComp, InputBehaviorAnsState state, IInputBehaviorInputFrame? inputFrame = null)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (state.Executing || state.Executed)
		{
			return state.Executed;
		}
		foreach (InputBehaviorRuntimeState behavior in state.Behaviors)
		{
			if (!behavior.ConditionSatisfied && !behavior.DispatchAttempted && InputBehaviorCondition.SatisfyGroup(behavior.ConditionContext, state.Param, inputFrame))
			{
				behavior.ConditionSatisfied = true;
				if (TEnumAsByte<EInputBehaviorActionTiming>.op_Implicit(behavior.Config.BehaviorActionTiming) == EInputBehaviorActionTiming.立即执行)
				{
					DispatchBehavior(meshComp, state, behavior);
					return true;
				}
			}
		}
		return false;
	}

	private void DispatchBehavior(USkeletalMeshComponent meshComp, InputBehaviorAnsState state, InputBehaviorRuntimeState behavior)
	{
		behavior.DispatchAttempted = true;
		state.Executing = true;
		InputBehaviorAction.ExecuteGroup(behavior.Config.BehaviorActionArray, state.Param);
		state.Executing = false;
		state.Executed = true;
		CleanupState(meshComp, state);
	}

	private void CleanupState(USkeletalMeshComponent meshComp, InputBehaviorAnsState? expectedState = null)
	{
		if (StateMap.TryGetValue(meshComp, out InputBehaviorAnsState value) && (expectedState == null || value == expectedState))
		{
			value.InputHandler.Clear();
			StateMap.Remove(meshComp);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateInputBehavior.TsAnimNotifyStateInputBehavior_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateInputBehavior()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateInputBehavior(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateInputBehavior(nint NativeObjectPtr)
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

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName_Implementation());
	}
}
