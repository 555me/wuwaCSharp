using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskAddPlayBubble.TsTaskAddPlayBubble_C")]
public class TsTaskAddPlayBubble : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private bool IsInitTsVariables;

	private string TsFlowListName = "";

	private int TsFlowId;

	private float TsStateId;

	private readonly List<int> TsPbDataIds = new List<int>();

	private bool TsIsRangeFollowEntity;

	private float TsEnterRadius;

	private float TsLeaveRadius;

	protected float TsEnterHeight;

	protected float TsLeaveHeight;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskAddPlayBubble.TsTaskAddPlayBubble_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_FlowListName;

	private static int __PropertyOffset_FlowId;

	private static int __PropertyOffset_StateId;

	private static int __PropertyOffset_WaitTime;

	private static int __PropertyOffset_PbDataIds;

	private TArray<int>? _PbDataIds;

	private static int __PropertyOffset_IsRangeFollowEntity;

	private static int __PropertyOffset_EnterRadius;

	private static int __PropertyOffset_LeaveRadius;

	private static int __PropertyOffset_EnterHeight;

	private static int __PropertyOffset_LeaveHeight;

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
	public unsafe float StateId
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StateId);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StateId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int WaitTime
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaitTime);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaitTime) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<int> PbDataIds
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _PbDataIds ?? (_PbDataIds = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_PbDataIds, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(PbDataIds, value);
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

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float EnterRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnterRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnterRadius) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float LeaveRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeaveRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeaveRadius) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float EnterHeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnterHeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnterHeight) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float LeaveHeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeaveHeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeaveHeight) = value;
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
			TsEnterRadius = EnterRadius;
			TsLeaveRadius = LeaveRadius;
			TsEnterHeight = EnterHeight;
			TsLeaveHeight = LeaveHeight;
			TsPbDataIds.Clear();
			int num = PbDataIds?.Num() ?? 0;
			for (int i = 0; i < num; i++)
			{
				int item = PbDataIds.Get(i);
				TsPbDataIds.Add(item);
			}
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
		if (((object)this).GetType() == typeof(TsTaskAddPlayBubble) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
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
		if (TsPbDataIds.Count == 0)
		{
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
		int pbDataId = charActorComp.CreatureData.GetPbDataId();
		List<int> list = new List<int> { pbDataId };
		bool flag = false;
		foreach (int tsPbDataId in TsPbDataIds)
		{
			if (tsPbDataId == pbDataId)
			{
				flag = true;
			}
			else
			{
				list.Add(tsPbDataId);
			}
		}
		if (!flag)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", pbDataId);
			buffer[1] = ("FlowName", TsFlowListName);
			buffer[2] = ("FlowId", TsFlowId);
			buffer[3] = ("StateId", TsStateId);
			instance4.Error((ELogModule)98, (ELogAuthor)51, "禁止添加非自身参与的多人冒泡", (ReadOnlySpan<(string, object)>)buffer);
			((UBTTask_BlueprintBase)this).FinishExecute(true);
		}
		else
		{
			CharacterDynamicFlowData data = CreateCharacterFlowData();
			DynamicFlowController.Instance.AddDynamicFlow(data);
			((UBTTask_BlueprintBase)this).FinishExecute(true);
		}
	}

	private CharacterDynamicFlowData CreateCharacterFlowData()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected Obj, but got Unknown
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected Obj, but got Unknown
		List<int> list = new List<int>(TsPbDataIds);
		CharacterDynamicFlowData characterDynamicFlowData = new CharacterDynamicFlowData();
		IFlowIndex val = (IFlowIndex)new IBubbleIndex
		{
			FlowListName = TsFlowListName,
			FlowId = TsFlowId,
			StateId = (int)TsStateId
		};
		IBubbleCylinderConfig innerConfig = new IBubbleCylinderConfig
		{
			Radius = TsEnterRadius,
			Height = TsEnterHeight
		};
		IBubbleCylinderConfig outerConfig = new IBubbleCylinderConfig
		{
			Radius = TsLeaveRadius,
			Height = TsLeaveHeight
		};
		IBubbleRangeCylinderConfig val2 = new IBubbleRangeCylinderConfig
		{
			InnerConfig = innerConfig,
			OuterConfig = outerConfig
		};
		AddPlayBubble bubbleData = new AddPlayBubble
		{
			EntityIds = list,
			EnterRadius = ((TsEnterRadius != 0f) ? new float?(TsEnterRadius) : ((float?)null)),
			LeaveRadius = ((TsLeaveRadius != 0f) ? new float?(TsLeaveRadius) : ((float?)null)),
			IsRangeFollowEntity = TsIsRangeFollowEntity,
			TriggerCylinderConfig = ((TsLeaveHeight != 0f) ? val2 : null),
			Flow = (IBubbleIndex)val,
			WaitTime = WaitTime,
			RedDot = false
		};
		characterDynamicFlowData.MasterInfo = new DynamicFlowActorInfo
		{
			PbDataId = list[0]
		};
		characterDynamicFlowData.BubbleData = bubbleData;
		characterDynamicFlowData.Type = EDynamicFlowType.LevelAi;
		return characterDynamicFlowData;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskAddPlayBubble.TsTaskAddPlayBubble_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskAddPlayBubble()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskAddPlayBubble(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskAddPlayBubble(nint NativeObjectPtr)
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
