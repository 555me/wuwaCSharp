using System;
using AkiClient.Game.Aki.GamePlay.ElementalCasket;
using CSharpScript.Game.LevelGamePlay.ElementalCasket;
using CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/Animal/TsDecoratorIsInCasketElementalField.TsDecoratorIsInCasketElementalField_C")]
public class TsDecoratorIsInCasketElementalField : UBTDecorator_BlueprintBase, IUnrealUObject, IUnrealObject
{
	private bool IsInitTsVariables;

	private bool TsInverse;

	private string TsInFieldKey = "";

	private float TsResetSeconds;

	private ECasketElementType TsCasketElementType;

	private TimerHandle? TimerHandle;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/Animal/TsDecoratorIsInCasketElementalField.TsDecoratorIsInCasketElementalField_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_InFieldKey;

	private static int __PropertyOffset_ResetSeconds;

	private static int __PropertyOffset_Inverse;

	private static int __PropertyOffset_CasketElementType;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string InFieldKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InFieldKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InFieldKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float ResetSeconds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResetSeconds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResetSeconds) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool Inverse
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Inverse);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Inverse) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe ECasketElementType CasketElementType
	{
		get
		{
			return *(ECasketElementType*)(((UnrealObject)this).NativePtr + __PropertyOffset_CasketElementType);
		}
		set
		{
			*(ECasketElementType*)(((UnrealObject)this).NativePtr + __PropertyOffset_CasketElementType) = value;
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsInverse = Inverse;
			TsInFieldKey = InFieldKey;
			TsResetSeconds = ResetSeconds;
			TsCasketElementType = CasketElementType;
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
		if (((object)this).GetType() == typeof(TsDecoratorIsInCasketElementalField) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("PerformConditionCheckAI"), StaticClass(), ref num, ref num2))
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
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Expected Obj, but got Unknown
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController).AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			object item;
			if (ownerController == null)
			{
				item = null;
			}
			else
			{
				UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
				item = val.GetName();
			}
			reference = ("Type", item);
			buffer[1] = ("NodeName", ((UBTNode)this).NodeName);
			buffer[2] = ("NodeId", ((UBTNode)this).NodeId);
			buffer[3] = ("CasketElementType", TsCasketElementType);
			instance.Error((ELogModule)27, (ELogAuthor)73, "错误的Controller类型", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (string.IsNullOrEmpty(TsInFieldKey))
		{
			Log.Instance.Warn((ELogModule)27, (ELogAuthor)73, "未配置InFieldKey", new ReadOnlySpan<(string, object)>(("NodeId", (object)((UBTNode)this).NodeId)));
			return false;
		}
		CharacterActorComponent character = aiController.CharActorComp;
		if (character == null)
		{
			return false;
		}
		bool? flag = BlackboardController.Instance.GetBooleanValueByEntity(((ObjectBase)((EntityComponent)character).Entity).Id, TsInFieldKey);
		Nullable casketElementType = ElementalCasketHelper.GetCasketElementType(TsCasketElementType);
		bool flag2 = ElementalFieldVolumeController.Instance.IsLocationInAnyField(character.ActorLocationProxy, casketElementType);
		if (flag2)
		{
			if (TimerHandle != null && TimerSystem.Instance.Has(TimerHandle))
			{
				TimerSystem.Instance.Remove(TimerHandle);
			}
			TimerHandle = null;
			BlackboardController.Instance.SetBooleanValueByEntity(((ObjectBase)((EntityComponent)character).Entity).Id, TsInFieldKey, flag2);
			flag = true;
		}
		else if (flag == true)
		{
			TimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float delta) =>
			{
				BlackboardController.Instance.SetBooleanValueByEntity(((ObjectBase)((EntityComponent)character).Entity).Id, TsInFieldKey, value: false);
			}), TsResetSeconds * 1000f, (Stat)null, $"TsDecoratorIsInCasketElementalField {((ObjectBase)((EntityComponent)character).Entity).Id}", false, 1f);
		}
		if (!flag.HasValue)
		{
			flag = flag2;
		}
		if (!TsInverse)
		{
			return flag.Value;
		}
		return !flag.Value;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/Animal/TsDecoratorIsInCasketElementalField.TsDecoratorIsInCasketElementalField_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsDecoratorIsInCasketElementalField()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsDecoratorIsInCasketElementalField(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsDecoratorIsInCasketElementalField(nint NativeObjectPtr)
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
