using System;
using System.Collections.Generic;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskFindNearestWanderPoint.TsTaskFindNearestWanderPoint_C")]
public class TsTaskFindNearestWanderPoint : UBTTask_BlueprintBase, IUnrealUObject, IUnrealObject
{
	private bool IsInitTsVariables;

	private Dictionary<int, int> TsPbDataIds = new Dictionary<int, int>();

	private string TsResultBlackboardKey = "";

	private string TsResultIndexKey = "";

	private float TsCheckDistance;

	private bool TsIsResetSearchedWanderPointCount;

	private List<EntityHandle> EntityList = new List<EntityHandle>();

	private List<EntityHandle> TempEntityList = new List<EntityHandle>();

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskFindNearestWanderPoint.TsTaskFindNearestWanderPoint_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_PbDataIds;

	private TArray<int>? _PbDataIds;

	private static int __PropertyOffset_ResultBlackboardKey;

	private static int __PropertyOffset_ResultIndexKey;

	private static int __PropertyOffset_CheckDistance;

	private static int __PropertyOffset_IsResetSearchedWanderPointCount;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<int> PbDataIds
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _PbDataIds ?? (_PbDataIds = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_PbDataIds, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string ResultBlackboardKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResultBlackboardKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResultBlackboardKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string ResultIndexKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResultIndexKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResultIndexKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float CheckDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckDistance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsResetSearchedWanderPointCount
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsResetSearchedWanderPointCount);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsResetSearchedWanderPointCount) = value;
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsPbDataIds.Clear();
			for (int i = 0; i < PbDataIds.Num(); i++)
			{
				TsPbDataIds.Add(PbDataIds.Get(i), i);
			}
			TsResultBlackboardKey = ResultBlackboardKey;
			TsCheckDistance = CheckDistance;
			TsResultIndexKey = ResultIndexKey;
			TsIsResetSearchedWanderPointCount = IsResetSearchedWanderPointCount;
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
		if (((object)this).GetType() == typeof(TsTaskFindNearestWanderPoint) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)104, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		InitTsVariables();
		if (string.IsNullOrEmpty(TsResultBlackboardKey))
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		if (charActorComp == null || !((EntityComponent)charActorComp).Valid)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		int id = ((ObjectBase)((EntityComponent)charActorComp).Entity).Id;
		EntityList.Clear();
		int num = 0;
		foreach (int key in TsPbDataIds.Keys)
		{
			if (IdlePerformModel.Instance.HasAiSearchedWanderPointId(id, key))
			{
				num++;
				continue;
			}
			TempEntityList.Clear();
			CreatureModel.Instance.GetEntitiesWithPbDataId(key, ref TempEntityList);
			foreach (EntityHandle tempEntity in TempEntityList)
			{
				if (tempEntity.Valid)
				{
					EntityList.Add(tempEntity);
				}
			}
		}
		if (EntityList.Count == 0)
		{
			if (TsIsResetSearchedWanderPointCount && num >= TsPbDataIds.Count)
			{
				IdlePerformModel.Instance.ClearAiSearchedWanderPointIdSet(id);
			}
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		FVectorDouble actorLocation = charActorComp.ActorLocation;
		float num2 = TsCheckDistance * TsCheckDistance;
		int value = 0;
		int num3 = 0;
		double num4 = 3.402823466E+38;
		bool flag = false;
		foreach (EntityHandle entity in EntityList)
		{
			if (!entity.Valid || entity.Id == id)
			{
				continue;
			}
			BaseActorComponent component = ((Entity)entity.Entity).GetComponent<BaseActorComponent>();
			if (component == null || !((EntityComponent)component).Valid)
			{
				continue;
			}
			FVectorDouble actorLocation2 = component.ActorLocation;
			double num5 = FVectorDouble.DistSquared(ref actorLocation, ref actorLocation2);
			if (!(num5 > (double)num2) && !(num5 >= num4))
			{
				int num6 = ((Entity)entity.Entity).GetComponent<CreatureDataComponent>()?.GetPbDataId() ?? 0;
				if (AiControllerLibrary.NavigationFindPath((UObject)(object)ownerController, actorLocation, actorLocation2, null, true, true))
				{
					num4 = num5;
					value = entity.Id;
					num3 = num6;
					flag = true;
				}
			}
		}
		if (!flag)
		{
			BlackboardController.Instance.SetIntValueByEntity(id, TsResultIndexKey, -1);
			BlackboardController.Instance.SetEntityIdByEntity(id, TsResultBlackboardKey, 0);
			((UBTTask_BlueprintBase)this).FinishExecute(false);
		}
		else
		{
			BlackboardController.Instance.SetIntValueByEntity(id, TsResultIndexKey, TsPbDataIds[num3]);
			BlackboardController.Instance.SetEntityIdByEntity(id, TsResultBlackboardKey, value);
			IdlePerformModel.Instance.AddAiSearchedWanderPointId(id, num3);
			((UBTTask_BlueprintBase)this).FinishExecute(true);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskFindNearestWanderPoint.TsTaskFindNearestWanderPoint_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskFindNearestWanderPoint()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskFindNearestWanderPoint(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskFindNearestWanderPoint(nint NativeObjectPtr)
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
