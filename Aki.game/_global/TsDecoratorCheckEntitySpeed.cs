using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorCheckEntitySpeed.TsDecoratorCheckEntitySpeed_C")]
public class TsDecoratorCheckEntitySpeed : UBTDecorator_BlueprintBase, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorCheckEntitySpeed.TsDecoratorCheckEntitySpeed_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_TargetBlackboardKey;

	private static int __PropertyOffset_Operation;

	private static int __PropertyOffset_SpeedThreshold;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string TargetBlackboardKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetBlackboardKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetBlackboardKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe TEnumAsByte<EArithmeticKeyOperation> Operation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EArithmeticKeyOperation>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Operation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Operation), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float SpeedThreshold
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpeedThreshold);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpeedThreshold) = value;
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
		if (((object)this).GetType() == typeof(TsDecoratorCheckEntitySpeed) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("PerformConditionCheckAI"), StaticClass(), ref num, ref num2))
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
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Expected I4, but got Unknown
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		CharacterAiComponent characterAiComponent = ((ownerController as TsAiController)?.AiController)?.CharAiDesignComp;
		if (characterAiComponent == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("Controller", ((ownerController != null) ? ((UnrealUObject)ownerController).GetName() : null) ?? "Unknown");
			instance.Info((ELogModule)27, (ELogAuthor)116, "[CheckEntitySpeed] AI组件无效，返回False", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		if (string.IsNullOrEmpty(TargetBlackboardKey) || SpeedThreshold < 0f)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)characterAiComponent).Entity).Id);
			buffer[1] = ("TargetKey", TargetBlackboardKey);
			buffer[2] = ("Threshold", SpeedThreshold);
			instance2.Info((ELogModule)27, (ELogAuthor)116, "[CheckEntitySpeed] 配置无效，返回False", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		int? entityIdByEntity = BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)((EntityComponent)characterAiComponent).Entity).Id, TargetBlackboardKey);
		CharacterActorComponent characterActorComponent = (entityIdByEntity.HasValue ? EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityIdByEntity.Value) : null);
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", ((ObjectBase)((EntityComponent)characterAiComponent).Entity).Id);
			buffer2[1] = ("TargetKey", TargetBlackboardKey);
			buffer2[2] = ("TargetEntityId", entityIdByEntity);
			instance3.Info((ELogModule)27, (ELogAuthor)116, "[CheckEntitySpeed] 黑板目标无效，返回False", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		Vector safeActorVelocityProxy = characterActorComponent.SafeActorVelocityProxy;
		if (safeActorVelocityProxy == null)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("EntityId", ((ObjectBase)((EntityComponent)characterAiComponent).Entity).Id);
			buffer3[1] = ("TargetEntityId", entityIdByEntity);
			instance4.Info((ELogModule)27, (ELogAuthor)116, "[CheckEntitySpeed] 目标Actor速度无效，返回False", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		double planarSizeSquared2dForActor = GravityUtils.Instance.GetPlanarSizeSquared2dForActor(characterActorComponent, safeActorVelocityProxy);
		planarSizeSquared2dForActor = Math.Max(0.0, planarSizeSquared2dForActor);
		double num = (double)SpeedThreshold * (double)SpeedThreshold;
		EArithmeticKeyOperation val = TEnumAsByte<EArithmeticKeyOperation>.op_Implicit(Operation);
		bool flag = (int)val switch
		{
			0 => planarSizeSquared2dForActor == num, 
			1 => planarSizeSquared2dForActor != num, 
			2 => planarSizeSquared2dForActor < num, 
			3 => planarSizeSquared2dForActor <= num, 
			4 => planarSizeSquared2dForActor > num, 
			5 => planarSizeSquared2dForActor >= num, 
			_ => false, 
		};
		Log instance5 = Log.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer4 = default;
		buffer4[0] = ("EntityId", ((ObjectBase)((EntityComponent)characterAiComponent).Entity).Id);
		buffer4[1] = ("TargetKey", TargetBlackboardKey);
		buffer4[2] = ("TargetEntityId", entityIdByEntity);
		buffer4[3] = ("SpeedCmPerSecond", Math.Sqrt(planarSizeSquared2dForActor));
		buffer4[4] = ("Threshold", SpeedThreshold);
		buffer4[5] = ("Operation", val);
		buffer4[6] = ("Result", flag);
		instance5.Info((ELogModule)27, (ELogAuthor)116, "[CheckEntitySpeed] 速度条件检测", (ReadOnlySpan<(string, object)>)buffer4);
		return flag;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorCheckEntitySpeed.TsDecoratorCheckEntitySpeed_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsDecoratorCheckEntitySpeed()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsDecoratorCheckEntitySpeed(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsDecoratorCheckEntitySpeed(nint NativeObjectPtr)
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
