using System;
using System.Collections.Generic;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskAiFindClosetItem.TsTaskAiFindClosetItem_C")]
public class TsTaskAiFindClosetItem : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private bool IsInitTsVariables;

	private float TsRange;

	private string TsItemBlackboardKey = "";

	private string TsItemDistanceBlackboardKey = "";

	private string TsItemLocationBlackboardKey = "";

	private bool TsSearchFilterIsMarkByAi;

	private AiInteractionSearchFilter? TsFilter;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskAiFindClosetItem.TsTaskAiFindClosetItem_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_Range;

	private static int __PropertyOffset_ItemBlackboardKey;

	private static int __PropertyOffset_ItemDistanceBlackboardKey;

	private static int __PropertyOffset_ItemLocationBlackboardKey;

	private static int __PropertyOffset_SearchFilterIsMarkByAi;

	private static int __PropertyOffset_Tag;

	private TArray<string>? _Tag;

	private static int __PropertyOffset_UseNavigation;

	private static int __PropertyOffset_TsUseNavigation;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float Range
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Range);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Range) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string ItemBlackboardKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ItemBlackboardKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ItemBlackboardKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string ItemDistanceBlackboardKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ItemDistanceBlackboardKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ItemDistanceBlackboardKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string ItemLocationBlackboardKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ItemLocationBlackboardKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ItemLocationBlackboardKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool SearchFilterIsMarkByAi
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SearchFilterIsMarkByAi);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SearchFilterIsMarkByAi) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<string> Tag
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Tag ?? (_Tag = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_Tag, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool UseNavigation
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseNavigation);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseNavigation) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	private unsafe bool TsUseNavigation
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TsUseNavigation);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TsUseNavigation) = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void InitTsVariables()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTaskAiFindClosetItem) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("InitTsVariables"), StaticClass(), ref num, ref num2))
		{
			InitTsVariables_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void InitTsVariables_Implementation()
	{
		if (IsInitTsVariables && !GlobalData.IsPlayInEditor)
		{
			return;
		}
		IsInitTsVariables = true;
		TsRange = Range;
		TsItemBlackboardKey = ItemBlackboardKey;
		TsItemDistanceBlackboardKey = ItemDistanceBlackboardKey;
		TsItemLocationBlackboardKey = ItemLocationBlackboardKey;
		TsSearchFilterIsMarkByAi = SearchFilterIsMarkByAi;
		TsFilter = new AiInteractionSearchFilter();
		TArray<string> tag = Tag;
		if (tag != null && tag.Num() == 0)
		{
			TsFilter.Tag = null;
		}
		else
		{
			for (int i = 0; i < Tag.Num(); i++)
			{
				TsFilter.Tag = new List<string>();
				TsFilter.Tag.Add(Tag.Get(i));
			}
		}
		TsUseNavigation = UseNavigation;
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
		if (((object)this).GetType() == typeof(TsTaskAiFindClosetItem) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Invalid comparison between Unknown and I4
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		InitTsVariables();
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		FVectorDouble origin = ((AActor)controlledPawn).D_K2_GetActorLocation();
		TsFilter.IsSearchedMarkByAi = TsSearchFilterIsMarkByAi;
		TsFilter.Entity = ((EntityComponent)charActorComp).Entity;
		ItemQueryResult closeActor = AiInteractionItemQueryManager.Get().GetCloseActor(origin, TsUseNavigation ? EItemQuerySearchType.Path : EItemQuerySearchType.Line, TsFilter, ownerController);
		if (closeActor == null)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		if (closeActor.Length > (double)TsRange)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)((EntityComponent)charActorComp).Entity).Id, TsItemBlackboardKey, ((ObjectBase)closeActor.Entity).Id);
		BlackboardController.Instance.SetFloatValueByEntity(((ObjectBase)((EntityComponent)charActorComp).Entity).Id, TsItemDistanceBlackboardKey, (float)closeActor.Length);
		CreatureDataComponent component = closeActor.Entity.GetComponent<CreatureDataComponent>();
		if (component != null)
		{
			if ((int)component.GetEntityType() == 5)
			{
				FVectorDouble actorLocation = closeActor.Entity.GetComponent<SceneItemActorComponent>().ActorLocation;
				BlackboardController.Instance.SetVectorValueByEntity(((ObjectBase)((EntityComponent)charActorComp).Entity).Id, TsItemLocationBlackboardKey, (float)actorLocation.X, (float)actorLocation.Y, (float)actorLocation.Z);
			}
			((UBTTask_BlueprintBase)this).FinishExecute(true);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskAiFindClosetItem.TsTaskAiFindClosetItem_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskAiFindClosetItem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskAiFindClosetItem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskAiFindClosetItem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected virtual void __CPPCALL_InitTsVariables_Implementation()
	{
		InitTsVariables_Implementation();
	}

	protected unsafe virtual void __CPPCALL_ReceiveExecuteAI_Implementation(__ReceiveExecuteAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveExecuteAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveExecuteAI_FunctionParams)__Params).ControlledPawn);
		ReceiveExecuteAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
