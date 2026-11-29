using System;
using System.Collections.Generic;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskNpcEnableEntityLookAt.TsTaskNpcEnableEntityLookAt_C")]
public class TsTaskNpcEnableEntityLookAt : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskNpcEnableEntityLookAt.TsTaskNpcEnableEntityLookAt_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_Key;

	private static int __PropertyOffset_SourcePbDataId;

	private TArray<int>? _SourcePbDataId;

	private static int __PropertyOffset_TargetPbDataId;

	private TArray<int>? _TargetPbDataId;

	private static int __PropertyOffset_TargetPosition;

	private TArray<FVector>? _TargetPosition;

	private static int __PropertyOffset_MaxDistance;

	private TArray<float>? _MaxDistance;

	private static int __PropertyOffset_MaxAngle;

	private TArray<float>? _MaxAngle;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string Key
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Key));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Key), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<int> SourcePbDataId
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SourcePbDataId ?? (_SourcePbDataId = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_SourcePbDataId, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(SourcePbDataId, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<int> TargetPbDataId
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TargetPbDataId ?? (_TargetPbDataId = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_TargetPbDataId, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(TargetPbDataId, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<FVector> TargetPosition
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TargetPosition ?? (_TargetPosition = new TArray<FVector>(((UnrealObject)this).NativePtr + __PropertyOffset_TargetPosition, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVector>(TargetPosition, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<float> MaxDistance
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MaxDistance ?? (_MaxDistance = new TArray<float>(((UnrealObject)this).NativePtr + __PropertyOffset_MaxDistance, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<float>(MaxDistance, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<float> MaxAngle
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MaxAngle ?? (_MaxAngle = new TArray<float>(((UnrealObject)this).NativePtr + __PropertyOffset_MaxAngle, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<float>(MaxAngle, value);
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
		if (((object)this).GetType() == typeof(TsTaskNpcEnableEntityLookAt) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (Key == "")
		{
			((UBTTask_BlueprintBase)this).FinishExecute(true);
			return;
		}
		if (NpcPerformController.Instance.EntityLookAtCacheForKey.ContainsKey(Key))
		{
			((UBTTask_BlueprintBase)this).FinishExecute(true);
			return;
		}
		int num = TargetPbDataId.Num();
		int num2 = SourcePbDataId.Num();
		if (num == 0 || num2 == 0)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(true);
			return;
		}
		List<INpcInterestLookAtParam> list = new List<INpcInterestLookAtParam>();
		for (int i = 0; i < num; i++)
		{
			NpcInterestLookAtParamImpl npcInterestLookAtParamImpl = new NpcInterestLookAtParamImpl
			{
				TargetPbDataId = 0,
				TargetPosition = Vector.Create(),
				MaxAngle = 180f,
				MaxDistance = 0f
			};
			int num3 = TargetPbDataId.Get(i);
			if (num3 == 0)
			{
				FVector val = TargetPosition.Get(i);
				npcInterestLookAtParamImpl.TargetPosition.FromUeVector(ref val);
			}
			else
			{
				npcInterestLookAtParamImpl.TargetPbDataId = num3;
			}
			npcInterestLookAtParamImpl.MaxAngle = MaxAngle.Get(i);
			npcInterestLookAtParamImpl.MaxDistance = MaxDistance.Get(i);
			list.Add(npcInterestLookAtParamImpl);
		}
		List<int> list2 = new List<int>();
		for (int j = 0; j < num2; j++)
		{
			list2.Add(SourcePbDataId.Get(j));
		}
		NpcPerformController.Instance.AddNpcLookAtParams(new NpcInterestLookAtParamGroupImpl
		{
			Key = Key,
			PbDataIds = list2,
			Params = list
		});
		((UBTTask_BlueprintBase)this).FinishExecute(true);
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskNpcEnableEntityLookAt.TsTaskNpcEnableEntityLookAt_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskNpcEnableEntityLookAt()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskNpcEnableEntityLookAt(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskNpcEnableEntityLookAt(nint NativeObjectPtr)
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
