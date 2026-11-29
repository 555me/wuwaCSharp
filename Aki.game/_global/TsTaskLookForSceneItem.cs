using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskLookForSceneItem.TsTaskLookForSceneItem_C")]
public class TsTaskLookForSceneItem : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private bool IsInitTsVariables;

	private string TsOutBlackboardKey = "";

	private float TsDetectDistance;

	private bool TsNavigationOn;

	private bool TsBotanyItem;

	private bool TsMineralItem;

	private bool TsDropItem;

	private List<EntityHandle> TmpHandles = new List<EntityHandle>();

	private string TsState = "";

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskLookForSceneItem.TsTaskLookForSceneItem_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_OutBlackboardKey;

	private static int __PropertyOffset_DetectDistance;

	private static int __PropertyOffset_NavigationOn;

	private static int __PropertyOffset_BotanyItem;

	private static int __PropertyOffset_MineralItem;

	private static int __PropertyOffset_DropItem;

	private static int __PropertyOffset_RecognizableMeteorite;

	private static int __PropertyOffset_State;

	[UProperty(/*Could not decode attribute arguments.*/)]
	protected unsafe string OutBlackboardKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OutBlackboardKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OutBlackboardKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	protected unsafe float DetectDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DetectDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DetectDistance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	protected unsafe bool NavigationOn
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NavigationOn);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NavigationOn) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	protected unsafe bool BotanyItem
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BotanyItem);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BotanyItem) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	protected unsafe bool MineralItem
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MineralItem);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MineralItem) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	protected unsafe bool DropItem
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DropItem);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DropItem) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	protected unsafe bool RecognizableMeteorite
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RecognizableMeteorite);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RecognizableMeteorite) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	protected unsafe string State
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_State));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_State), value);
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsOutBlackboardKey = OutBlackboardKey;
			TsDetectDistance = DetectDistance;
			TsNavigationOn = NavigationOn;
			TsBotanyItem = BotanyItem;
			TsMineralItem = MineralItem;
			TsDropItem = DropItem;
			TsState = State;
			TmpHandles = new List<EntityHandle>();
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
		if (((object)this).GetType() == typeof(TsTaskLookForSceneItem) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Invalid comparison between Unknown and I4
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Invalid comparison between Unknown and I4
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Invalid comparison between Unknown and I4
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		if (string.IsNullOrEmpty(TsOutBlackboardKey))
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		Vector actorLocationProxy = aiController.CharActorComp.ActorLocationProxy;
		CreatureModel.Instance.GetEntitiesInRangeWithLocation(actorLocationProxy, TsDetectDistance, (EEntityTypeQuery)15, TmpHandles);
		double num = MathUtils.Instance.Square((double)DetectDistance);
		EntityHandle entityHandle = null;
		foreach (EntityHandle tmpHandle in TmpHandles)
		{
			WorldEntity? entity = tmpHandle.Entity;
			if (entity == null || !((Entity)entity).Active)
			{
				continue;
			}
			Vector actorLocationProxy2 = ((Entity)tmpHandle.Entity).GetComponent<BaseActorComponent>().ActorLocationProxy;
			double num2 = Vector.DistSquared(actorLocationProxy, actorLocationProxy2);
			if (num2 > num)
			{
				continue;
			}
			CreatureDataComponent component = ((Entity)tmpHandle.Entity).GetComponent<CreatureDataComponent>();
			BaseInfoComponent? baseInfo = component.GetBaseInfo();
			Nullable val2;
			if (baseInfo == null)
			{
				val2 = null;
			}
			else
			{
				IEntityCategory category = baseInfo.Category;
				val2 = ((category != null) ? category.CollectType : ((Nullable)null));
			}
			Nullable val3 = val2;
			BaseInfoComponent? baseInfo2 = component.GetBaseInfo();
			Nullable val4;
			if (baseInfo2 == null)
			{
				val4 = null;
			}
			else
			{
				IEntityCategory category2 = baseInfo2.Category;
				val4 = ((category2 != null) ? category2.MainType : ((Nullable)null));
			}
			Nullable val5 = val4;
			bool flag = false;
			if (TsBotanyItem && val3 == (Nullable)0)
			{
				PawnInteractNewComponent component2 = ((Entity)tmpHandle.Entity).GetComponent<PawnInteractNewComponent>();
				if (component2 != null && component2.IsOnlyCollectOption())
				{
					flag = true;
				}
			}
			if (!flag && TsMineralItem && (int)val3.GetValueOrDefault() == 1)
			{
				flag = true;
			}
			if (!flag && TsDropItem && (int)val5.GetValueOrDefault() == 12)
			{
				flag = true;
			}
			if (!flag && RecognizableMeteorite)
			{
				BaseInfoComponent? baseInfo3 = component.GetBaseInfo();
				Nullable val6;
				if (baseInfo3 == null)
				{
					val6 = null;
				}
				else
				{
					IEntityCategory category3 = baseInfo3.Category;
					val6 = ((category3 != null) ? category3.MechanismType : ((Nullable)null));
				}
				Nullable val7 = val6;
				if ((int)val7.GetValueOrDefault() == 10)
				{
					flag = true;
				}
			}
			if (!flag || (TsNavigationOn && !AiControllerLibrary.NavigationFindPath((UObject)(object)ownerController, actorLocationProxy.ToUeVector(false), actorLocationProxy2.ToUeVector(false))))
			{
				continue;
			}
			if (TsState != "")
			{
				LevelTagComponent component3 = ((Entity)tmpHandle.Entity).GetComponent<LevelTagComponent>();
				if (component3 == null || !component3.ContainsTagByName(TsState))
				{
					continue;
				}
			}
			num = num2;
			entityHandle = tmpHandle;
		}
		int id = ((ObjectBase)((EntityComponent)aiController.CharActorComp).Entity).Id;
		if (entityHandle != null)
		{
			BlackboardController.Instance.SetEntityIdByEntity(id, TsOutBlackboardKey, entityHandle.Id);
			((UBTTask_BlueprintBase)this).FinishExecute(true);
		}
		else
		{
			BlackboardController.Instance.RemoveValueByEntity(id, TsOutBlackboardKey);
			((UBTTask_BlueprintBase)this).FinishExecute(false);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskLookForSceneItem.TsTaskLookForSceneItem_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskLookForSceneItem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskLookForSceneItem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskLookForSceneItem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_ReceiveTickAI_Implementation(__ReceiveTickAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveTickAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveTickAI_FunctionParams)__Params).ControlledPawn);
		ReceiveTickAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__ReceiveTickAI_FunctionParams)__Params).DeltaSeconds);
	}
}
