using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskPlayBubble.TsTaskPlayBubble_C")]
public class TsTaskPlayBubble : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private bool IsInitTsVariables;

	private string TsFlowListName = "";

	private int TsFlowId;

	private int TsStateId;

	private bool TsIsRangeFollowEntity;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskPlayBubble.TsTaskPlayBubble_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_FlowListName;

	private static int __PropertyOffset_FlowId;

	private static int __PropertyOffset_StateId;

	private static int __PropertyOffset_IsRangeFollowEntity;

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
	public unsafe int FlowId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlowId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlowId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int StateId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_StateId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_StateId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsRangeFollowEntity
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsRangeFollowEntity);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsRangeFollowEntity) = value;
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsFlowListName = FlowListName;
			TsFlowId = FlowId;
			TsStateId = StateId;
			TsIsRangeFollowEntity = IsRangeFollowEntity;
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
		if (((object)this).GetType() == typeof(TsTaskPlayBubble) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected Obj, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		UClassStackOnlyPtr val;
		if (!(ownerController is TsAiController))
		{
			Log instance = Log.Instance;
			val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(true);
			return;
		}
		if (TsFlowListName == "")
		{
			Log instance2 = Log.Instance;
			val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference2 = ("Type", val.GetName());
			instance2.Error((ELogModule)27, (ELogAuthor)51, "[TsTaskPlayBubble]无效的FlowListName", new ReadOnlySpan<(string, object)>(in reference2));
			((UBTTask_BlueprintBase)this).FinishExecute(true);
			return;
		}
		CharacterActorComponent charActorComp = ((TsAiController)(object)ownerController).AiController.CharActorComp;
		if (charActorComp == null)
		{
			Log instance3 = Log.Instance;
			val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference3 = ("Type", val.GetName());
			instance3.Error((ELogModule)27, (ELogAuthor)51, "[TsTaskPlayBubble]无效的ActorComp", new ReadOnlySpan<(string, object)>(in reference3));
			((UBTTask_BlueprintBase)this).FinishExecute(true);
			return;
		}
		IBubbleIndex flowIndex = new IBubbleIndex
		{
			FlowListName = TsFlowListName,
			FlowId = TsFlowId,
			StateId = TsStateId
		};
		CharacterAiComponent aiComp = ((TsAiController)(object)ownerController).GetAiComp();
		if (aiComp == null)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(true);
			return;
		}
		long creatureDataId = charActorComp.CreatureData.GetCreatureDataId();
		CharacterDynamicFlowData flowData = CreateCharacterFlowData(creatureDataId, (IFlowIndex)(object)flowIndex);
		flowData.Callback = () =>
		{
			aiComp.RemoveBehaviorTreeBubble(flowData);
		};
		aiComp.AddBehaviorTreeBubble(flowData);
		((UBTTask_BlueprintBase)this).FinishExecute(true);
	}

	private CharacterDynamicFlowData CreateCharacterFlowData(long creatureId, IFlowIndex flowIndex)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		CharacterDynamicFlowData characterDynamicFlowData = new CharacterDynamicFlowData();
		AddPlayBubble bubbleData = new AddPlayBubble
		{
			EntityIds = new List<int>(),
			Flow = (IBubbleIndex)flowIndex,
			WaitTime = 0,
			IsRangeFollowEntity = TsIsRangeFollowEntity,
			RedDot = false
		};
		characterDynamicFlowData.MasterInfo = new DynamicFlowActorInfo
		{
			CreatureId = creatureId
		};
		characterDynamicFlowData.BubbleData = bubbleData;
		return characterDynamicFlowData;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskPlayBubble.TsTaskPlayBubble_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskPlayBubble()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskPlayBubble(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskPlayBubble(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_ReceiveExecuteAI_Implementation(__ReceiveExecuteAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveExecuteAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveExecuteAI_FunctionParams)__Params).ControlledPawn);
		ReceiveExecuteAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
