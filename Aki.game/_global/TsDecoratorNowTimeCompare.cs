using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorNowTimeCompare.TsDecoratorNowTimeCompare_C")]
public class TsDecoratorNowTimeCompare : UBTDecorator_BlueprintBase, IUnrealUObject, IUnrealObject
{
	private bool IsInitTsVariables;

	private string TsBlackboardKey = "";

	private bool TsIsGreaterThan;

	private int TsCompareValue;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorNowTimeCompare.TsDecoratorNowTimeCompare_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_BlackboardKey;

	private static int __PropertyOffset_IsGreaterThan;

	private static int __PropertyOffset_CompareValue;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string BlackboardKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlackboardKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlackboardKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsGreaterThan
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsGreaterThan);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsGreaterThan) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int CompareValue
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CompareValue);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CompareValue) = value;
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsBlackboardKey = BlackboardKey;
			TsIsGreaterThan = IsGreaterThan;
			TsCompareValue = CompareValue;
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
		if (((object)this).GetType() == typeof(TsDecoratorNowTimeCompare) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("PerformConditionCheckAI"), StaticClass(), ref num, ref num2))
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
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		if (TsBlackboardKey == "")
		{
			return false;
		}
		AiController aiController = (ownerController as TsAiController).AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Warn((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		int id = ((ObjectBase)((EntityComponent)aiController.CharActorComp).Entity).Id;
		double worldTime = Time.Instance.WorldTime;
		int? intValueByEntity = BlackboardController.Instance.GetIntValueByEntity(id, TsBlackboardKey);
		if (!intValueByEntity.HasValue)
		{
			return true;
		}
		double? num = worldTime - (double?)intValueByEntity;
		if (!TsIsGreaterThan)
		{
			return (double)TsCompareValue > num;
		}
		return num > (double)TsCompareValue;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorNowTimeCompare.TsDecoratorNowTimeCompare_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsDecoratorNowTimeCompare()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsDecoratorNowTimeCompare(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsDecoratorNowTimeCompare(nint NativeObjectPtr)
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
