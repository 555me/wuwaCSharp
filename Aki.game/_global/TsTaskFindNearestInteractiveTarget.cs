using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.NewWorld.Common.Component;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/TsTaskFindNearestInteractiveTarget.TsTaskFindNearestInteractiveTarget_C")]
public class TsTaskFindNearestInteractiveTarget : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private Vector? NowLocation;

	private List<EntityHandle>? TmpHandles;

	private bool IsInitTsVariables;

	private float TsSearchRange;

	private string TsSaveTargetBlackboardKey = "";

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/TsTaskFindNearestInteractiveTarget.TsTaskFindNearestInteractiveTarget_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_SearchRange;

	private static int __PropertyOffset_SaveTargetBlackboardKey;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float SearchRange
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SearchRange);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SearchRange) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string SaveTargetBlackboardKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SaveTargetBlackboardKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SaveTargetBlackboardKey), value);
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsSearchRange = SearchRange;
			TsSaveTargetBlackboardKey = SaveTargetBlackboardKey;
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
		if (((object)this).GetType() == typeof(TsTaskFindNearestInteractiveTarget) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		if (TmpHandles == null)
		{
			TmpHandles = new List<EntityHandle>();
		}
		CharacterActorComponent charActorComp = ((TsAiController)(object)ownerController).AiController.CharActorComp;
		NowLocation = charActorComp.ActorLocationProxy;
		int id = ((ObjectBase)((EntityComponent)charActorComp).Entity).Id;
		long? nearestInteractiveEntity = GetNearestInteractiveEntity(charActorComp, TsSearchRange);
		if (nearestInteractiveEntity.HasValue)
		{
			BlackboardController.Instance.SetEntityIdByEntity(id, TsSaveTargetBlackboardKey, (int)nearestInteractiveEntity.Value);
			((UBTTask_BlueprintBase)this).FinishExecute(true);
		}
		else
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
		}
	}

	private long? GetNearestInteractiveEntity(CharacterActorComponent self, float searchRange)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Invalid comparison between Unknown and I4
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Invalid comparison between Unknown and I4
		CreatureModel.Instance.GetEntitiesInRangeWithLocation(NowLocation, TsSearchRange, (EEntityTypeQuery)511, TmpHandles);
		double num = double.MaxValue;
		long? result = null;
		foreach (EntityHandle tmpHandle in TmpHandles)
		{
			WorldEntity? entity = tmpHandle.Entity;
			if (entity == null || !((Entity)entity).Active || (object)tmpHandle.Entity == ((EntityComponent)self).Entity)
			{
				continue;
			}
			BaseActorComponent component = ((Entity)tmpHandle.Entity).GetComponent<BaseActorComponent>();
			bool flag = false;
			EEntityType entityType = component.CreatureData.GetEntityType();
			if (((int)entityType != 1 && (int)entityType != 5) || 1 == 0)
			{
				continue;
			}
			InteractItemComponent component2 = ((EntityComponent)component).Entity.GetComponent<InteractItemComponent>();
			if (component2 != null && component2.IsInit)
			{
				double num2 = Vector.Dist(self.ActorLocationProxy, component.ActorLocationProxy);
				if (num2 < num)
				{
					num = num2;
					result = tmpHandle.Id;
				}
			}
		}
		return result;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/TsTaskFindNearestInteractiveTarget.TsTaskFindNearestInteractiveTarget_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskFindNearestInteractiveTarget()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskFindNearestInteractiveTarget(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskFindNearestInteractiveTarget(nint NativeObjectPtr)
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
