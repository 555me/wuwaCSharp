using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Condition.Enum;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorGeCheck.TsDecoratorGeCheck_C")]
public class TsDecoratorGeCheck : UBTDecorator_BlueprintBase, IUnrealUObject, IUnrealObject
{
	private bool IsInitTsVariables;

	private string TsBlackboardKeyTarget = "";

	private Dictionary<long, bool> TsChecks;

	private SConditionGroupType? TsLogic;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorGeCheck.TsDecoratorGeCheck_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_BlackboardKeyTarget;

	private static int __PropertyOffset_Checks;

	private TMap<long, bool>? _Checks;

	private static int __PropertyOffset_Logic;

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
	public TMap<long, bool> Checks
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Checks ?? (_Checks = new TMap<long, bool>(((UnrealObject)this).NativePtr + __PropertyOffset_Checks, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<long, bool>(Checks, value);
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

	private void InitTsVariables()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (IsInitTsVariables && !GlobalData.IsPlayInEditor)
		{
			return;
		}
		IsInitTsVariables = true;
		TsBlackboardKeyTarget = BlackboardKeyTarget;
		int num = Checks.Num();
		TsChecks = new Dictionary<long, bool>(num);
		if (num > 0)
		{
			Enumerator<long, bool> enumerator = Checks.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					var (key, value) = enumerator.Current;
					TsChecks.Add(key, value);
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		TsLogic = Logic;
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
		if (((object)this).GetType() == typeof(TsDecoratorGeCheck) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("PerformConditionCheckAI"), StaticClass(), ref num, ref num2))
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
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		AiController aiController = (ownerController as TsAiController).AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Warn((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		InitTsVariables();
		CharacterActorComponent characterActorComponent = aiController.CharActorComp;
		if (TsBlackboardKeyTarget != "")
		{
			int? entityIdByEntity = BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)((EntityComponent)aiController.CharAiDesignComp).Entity).Id, TsBlackboardKeyTarget);
			if (!entityIdByEntity.HasValue)
			{
				return false;
			}
			CharacterActorComponent characterActorComponentById = CharacterController.Instance.GetCharacterActorComponentById(entityIdByEntity.Value);
			if (characterActorComponentById == null)
			{
				return false;
			}
			characterActorComponent = characterActorComponentById;
		}
		CharacterBuffComponent characterBuffComponent = ((EntityComponent)characterActorComponent).Entity.CheckGetComponent<CharacterBuffComponent>();
		if (characterBuffComponent == null)
		{
			return false;
		}
		long key;
		switch (TsLogic)
		{
		case SConditionGroupType.OR:
			foreach (KeyValuePair<long, bool> tsCheck in TsChecks)
			{
				tsCheck.Deconstruct(out key, out var value2);
				long buffId2 = key;
				bool flag2 = value2;
				if (characterBuffComponent.GetBuffTotalStackById(buffId2) > 0 == flag2)
				{
					return true;
				}
			}
			return false;
		default:
		{
			Enumerator<long, bool> enumerator = Checks.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					enumerator.Current.Deconstruct(out key, out var value);
					long buffId = key;
					bool flag = value;
					if (characterBuffComponent.GetBuffTotalStackById(buffId) > 0 != flag)
					{
						return false;
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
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
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorGeCheck.TsDecoratorGeCheck_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsDecoratorGeCheck()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsDecoratorGeCheck(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsDecoratorGeCheck(nint NativeObjectPtr)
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
