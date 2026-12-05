using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Flow;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/TsTaskNpcPlayFlow.TsTaskNpcPlayFlow_C")]
public class TsTaskNpcPlayFlow : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const float DEFAULT_WAIT_TIME = 3f;

	private const float STOP_MONTAGE_BLEND_OUT_TIME = 0.1f;

	private bool IsInitTsVariables;

	private string TsFlowListName = "";

	private string TsFlowSubTitle = "";

	private List<ITalkItem>? TempTalkItems;

	private int TempFlowIndex;

	private float TimeRemain;

	private bool FlowEnd = true;

	private PawnHeadInfoComponent? HeadInfoComp;

	private CharacterAnimationComponent? AnimComp;

	private BasePerformComponent? PerformComp;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/TsTaskNpcPlayFlow.TsTaskNpcPlayFlow_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_FlowListName;

	private static int __PropertyOffset_FlowSubTitle;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string FlowListName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlowListName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlowListName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string FlowSubTitle
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlowSubTitle));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlowSubTitle), value);
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsFlowListName = FlowListName;
			TsFlowSubTitle = FlowSubTitle;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveExecuteAI(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTaskNpcPlayFlow) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
		{
			ReceiveExecuteAI_Implementation(ownerController, controlledPawn);
			return;
		}
		__ReceiveExecuteAI_FunctionParams* ptr = (__ReceiveExecuteAI_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveExecuteAI_FunctionParams)ptr).OwnerController = ((ownerController != null) ? ((UnrealObject)ownerController).NativePtr : 0);
		((__ReceiveExecuteAI_FunctionParams)ptr).ControlledPawn = ((controlledPawn != null) ? ((UnrealObject)controlledPawn).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveExecuteAI_Implementation(AAIController? ownerController, APawn? controlledPawn)
	{
		InitTsVariables();
		if (!(ownerController is TsAiController))
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		if (string.IsNullOrEmpty(TsFlowListName) || string.IsNullOrEmpty(TsFlowSubTitle))
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		CharacterActorComponent charActorComp = ((TsAiController)(object)ownerController).AiController.CharActorComp;
		if (charActorComp == null)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		Reset();
		HeadInfoComp = ((EntityComponent)charActorComp).Entity.GetComponent<PawnHeadInfoComponent>();
		AnimComp = ((EntityComponent)charActorComp).Entity.GetComponent<CharacterAnimationComponent>();
		PerformComp = ((EntityComponent)charActorComp).Entity.GetComponent<BasePerformComponent>();
		if (!HandlePlayFlow())
		{
			Finish(bSuccess: false);
		}
		else
		{
			HandleFlowAction(0);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveTickAI(AAIController? ownerController, APawn? controlledPawn, float deltaSeconds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTaskNpcPlayFlow) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
		{
			ReceiveTickAI_Implementation(ownerController, controlledPawn, deltaSeconds);
			return;
		}
		__ReceiveTickAI_FunctionParams* ptr = (__ReceiveTickAI_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveTickAI_FunctionParams)ptr).OwnerController = ((ownerController != null) ? ((UnrealObject)ownerController).NativePtr : 0);
		((__ReceiveTickAI_FunctionParams)ptr).ControlledPawn = ((controlledPawn != null) ? ((UnrealObject)controlledPawn).NativePtr : 0);
		((__ReceiveTickAI_FunctionParams)ptr).DeltaSeconds = deltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveTickAI_Implementation(AAIController? ownerController, APawn? controlledPawn, float deltaSeconds)
	{
		if (FlowEnd)
		{
			Finish(bSuccess: true);
		}
		else if (TimeRemain > 0f)
		{
			TimeRemain -= deltaSeconds;
			if (TimeRemain < 0f)
			{
				HandleFlowAction(TempFlowIndex + 1);
			}
		}
	}

	private bool HandlePlayFlow()
	{
		if (!int.TryParse(TsFlowSubTitle, out var result))
		{
			result = 0;
		}
		ShowTalk randomFlow = FlowConfig.Instance.GetRandomFlow(TsFlowListName, result, null);
		if (randomFlow != null)
		{
			TempTalkItems = randomFlow.TalkItems;
			return true;
		}
		return false;
	}

	private void HandleFlowAction(int index)
	{
		TempFlowIndex = index;
		List<ITalkItem> tempTalkItems = TempTalkItems;
		if (tempTalkItems.Count > index)
		{
			ITalkItem val = tempTalkItems[index];
			if (ExecuteNpcFlow(val))
			{
				FlowEnd = false;
				TimeRemain = ((val.WaitTime.HasValue && val.WaitTime.Value > 0f) ? val.WaitTime.Value : 3f);
			}
			else
			{
				HandleFlowAction(index + 1);
			}
		}
		else
		{
			FlowEnd = true;
		}
	}

	private bool ExecuteNpcFlow(ITalkItem config)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		string flowText = GetFlowText(config.TidTalk);
		if (!string.IsNullOrEmpty(flowText))
		{
			result = true;
			if (HeadInfoComp != null)
			{
				HeadInfoComp.SetDialogueText(flowText);
			}
		}
		if (AnimComp != null)
		{
			if (config.Montage != null)
			{
				result = true;
				string path = config.Montage.ActionMontage.Path;
				ResourceSystem.Instance.LoadAsync<UAnimMontage>(path, (Action<UAnimMontage, string>)((UAnimMontage? montageObject, string _) =>
				{
					if (montageObject != null && ((UnrealObject)montageObject).IsValid() && PerformComp != null)
					{
						PerformComp.PlayPerformMontage(EPerformMode.Ecology, new IPlayMontageParam
						{
							MontageAsset = montageObject
						});
					}
				}), 100, "js_undefined");
			}
			else if (PerformComp != null)
			{
				PerformComp.StopPerformMontage(EPerformMode.Ecology, new IStopMontageParam
				{
					Method = EStopMethod.BlendOut,
					BlendOutTime = 0.1f
				});
			}
		}
		return result;
	}

	private string? GetFlowText(string? textId)
	{
		if (!string.IsNullOrEmpty(textId) && !StringUtils.IsEmpty(textId))
		{
			return ConfigMultiTextLang.GetLocalTextNew(textId, (string)null);
		}
		return null;
	}

	private void Reset()
	{
		TempTalkItems = null;
		TempFlowIndex = 0;
		TimeRemain = 0f;
		FlowEnd = true;
	}

	protected override void OnClear()
	{
		Reset();
		if (HeadInfoComp != null)
		{
			HeadInfoComp.HideDialogueText();
			HeadInfoComp = null;
		}
		if (PerformComp != null)
		{
			PerformComp.StopPerformMontage(EPerformMode.Ecology, new IStopMontageParam
			{
				Method = EStopMethod.BlendOut,
				BlendOutTime = 0.1f
			});
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/TsTaskNpcPlayFlow.TsTaskNpcPlayFlow_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskNpcPlayFlow()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskNpcPlayFlow(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskNpcPlayFlow(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_ReceiveExecuteAI_Implementation(__ReceiveExecuteAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveExecuteAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveExecuteAI_FunctionParams)__Params).ControlledPawn);
		ReceiveExecuteAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_ReceiveTickAI_Implementation(__ReceiveTickAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveTickAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveTickAI_FunctionParams)__Params).ControlledPawn);
		ReceiveTickAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__ReceiveTickAI_FunctionParams)__Params).DeltaSeconds);
	}
}
