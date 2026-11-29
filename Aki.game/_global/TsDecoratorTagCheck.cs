using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Condition.Enum;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorTagCheck.TsDecoratorTagCheck_C")]
public class TsDecoratorTagCheck : UBTDecorator_BlueprintBase, IUnrealUObject, IUnrealObject
{
	private bool IsInitTsVariables;

	private List<int>? TsCheckTags;

	private List<bool>? TsCheckTagValues;

	private SConditionGroupType? TsLogic;

	private string TsBlackBoardKeyTarget = "";

	private bool TsDebugLog;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorTagCheck.TsDecoratorTagCheck_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_BlackboardKeyTarget;

	private static int __PropertyOffset_Checks;

	private TMap<FGameplayTag, bool>? _Checks;

	private static int __PropertyOffset_Logic;

	private static int __PropertyOffset_DebugLog;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string BlackboardKeyTarget
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlackboardKeyTarget));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlackboardKeyTarget), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<FGameplayTag, bool> Checks
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Checks ?? (_Checks = new TMap<FGameplayTag, bool>(((UnrealObject)this).NativePtr + __PropertyOffset_Checks, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, bool>(Checks, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe SConditionGroupType Logic
	{
		get
		{
			return *(SConditionGroupType*)(((UnrealObject)this).NativePtr + __PropertyOffset_Logic);
		}
		set
		{
			*(SConditionGroupType*)(((UnrealObject)this).NativePtr + __PropertyOffset_Logic) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DebugLog
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugLog);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugLog) = value;
		}
	}

	private void InitTsVariables()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		if (IsInitTsVariables && !GlobalData.IsPlayInEditor)
		{
			return;
		}
		IsInitTsVariables = true;
		TsLogic = Logic;
		TsBlackBoardKeyTarget = BlackboardKeyTarget;
		TsDebugLog = DebugLog;
		int capacity = Checks.Num();
		TsCheckTags = new List<int>(capacity);
		TsCheckTagValues = new List<bool>(capacity);
		Enumerator<FGameplayTag, bool> enumerator = Checks.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (val2, item) = enumerator.Current;
				TsCheckTags.Add(GameplayTagExtensions.TagId(val2));
				TsCheckTagValues.Add(item);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool PerformConditionCheckAI(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsDecoratorTagCheck) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("PerformConditionCheckAI"), StaticClass(), ref num, ref num2))
		{
			return PerformConditionCheckAI_Implementation(ownerController, controlledPawn);
		}
		__PerformConditionCheckAI_FunctionParams* ptr = (__PerformConditionCheckAI_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__PerformConditionCheckAI_FunctionParams)ptr).OwnerController = ((ownerController != null) ? ((UnrealObject)ownerController).NativePtr : 0);
		((__PerformConditionCheckAI_FunctionParams)ptr).ControlledPawn = ((controlledPawn != null) ? ((UnrealObject)controlledPawn).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__PerformConditionCheckAI_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool PerformConditionCheckAI_Implementation(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		AiController aiController = (ownerController as TsAiController).AiController;
		UClassStackOnlyPtr val;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Warn((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		if (!(EntityComponent)(object)aiController.CharActorComp)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			ref(string, object) reference2 = ref buffer[0];
			val = ((UnrealUObject)ownerController).GetClass();
			reference2 = ("Type", val.GetName());
			buffer[1] = ("Id", ((ObjectBase)(ownerController as TsAiController).GetEntity()).Id);
			instance2.Warn((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		InitTsVariables();
		if (TsDebugLog)
		{
			Log instance3 = Log.Instance;
			(string, object) reference3 = ("controller", (ownerController != null) ? ((UnrealUObject)ownerController).GetName() : null);
			instance3.Info((ELogModule)27, (ELogAuthor)6, "TagCheck", new ReadOnlySpan<(string, object)>(in reference3));
		}
		Entity val2 = ((EntityComponent)aiController.CharActorComp).Entity;
		if (TsBlackBoardKeyTarget != "")
		{
			int? entityIdByEntity = BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)val2).Id, TsBlackBoardKeyTarget);
			if (!entityIdByEntity.HasValue)
			{
				if (TsDebugLog)
				{
					Log.Instance.Info((ELogModule)27, (ELogAuthor)6, "TagCheck false. Blackboard1", default(ReadOnlySpan<(string, object)>));
				}
				return false;
			}
			val2 = EntitySystem.Instance.Get(entityIdByEntity.Value);
			if (val2 == null || !((ObjectBase)val2).Valid)
			{
				if (TsDebugLog)
				{
					Log.Instance.Info((ELogModule)27, (ELogAuthor)6, "TagCheck false. Blackboard2", default(ReadOnlySpan<(string, object)>));
				}
				return false;
			}
		}
		BaseTagComponent component = val2.GetComponent<BaseTagComponent>();
		switch (TsLogic)
		{
		case SConditionGroupType.OR:
		{
			for (int num3 = TsCheckTags.Count - 1; num3 >= 0; num3--)
			{
				int num4 = TsCheckTags[num3];
				bool flag2 = TsCheckTagValues[num3];
				if (component != null && component.HasTag(num4) == flag2)
				{
					if (TsDebugLog)
					{
						Log.Instance.Info((ELogModule)27, (ELogAuthor)6, "TagCheck true. Or", new ReadOnlySpan<(string, object)>(("tag", (object)num4)));
					}
					return true;
				}
			}
			if (TsDebugLog)
			{
				Log instance5 = Log.Instance;
				(string, object) reference5 = ("tagCount", TsCheckTags?.Count);
				instance5.Info((ELogModule)27, (ELogAuthor)6, "TagCheck false. Or", new ReadOnlySpan<(string, object)>(in reference5));
			}
			return false;
		}
		default:
		{
			for (int num = TsCheckTags.Count - 1; num >= 0; num--)
			{
				int num2 = TsCheckTags[num];
				bool flag = TsCheckTagValues[num];
				if (component == null || component.HasTag(num2) != flag)
				{
					if (TsDebugLog)
					{
						Log.Instance.Info((ELogModule)27, (ELogAuthor)6, "TagCheck false. And", new ReadOnlySpan<(string, object)>(("tag", (object)num2)));
					}
					return false;
				}
			}
			if (TsDebugLog)
			{
				Log instance4 = Log.Instance;
				(string, object) reference4 = ("tagCount", TsCheckTags?.Count);
				instance4.Info((ELogModule)27, (ELogAuthor)6, "TagCheck true. And", new ReadOnlySpan<(string, object)>(in reference4));
			}
			return true;
		}
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorTagCheck.TsDecoratorTagCheck_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsDecoratorTagCheck()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsDecoratorTagCheck(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsDecoratorTagCheck(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_PerformConditionCheckAI_Implementation(__PerformConditionCheckAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__PerformConditionCheckAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__PerformConditionCheckAI_FunctionParams)__Params).ControlledPawn);
		((__PerformConditionCheckAI_FunctionParams)__Params).__Result = PerformConditionCheckAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
