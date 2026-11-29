using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskSetSightToTarget.TsTaskSetSightToTarget_C")]
public class TsTaskSetSightToTarget : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const float FORWARD_TARGET_DISTANCE = 10000f;

	private const float SIGHT_DEBUG_LENGTH = 500f;

	private const float SIGHT_DEBUG_ARROW_SIZE = 100f;

	private const float SIGHT_DEBUG_DURATION = 1f;

	private const float SIGHT_DEBUG_THICKNESS = 2f;

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor currentDirColor = new FLinearColor(1f, 0f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor targetDirColor = new FLinearColor(0f, 1f, 0f, 1f);

	private bool IsInitTsVariables;

	private string TsTargetBlackboardKey = "";

	private Nullable TsBoneName;

	private readonly Vector TmpBoneLocation = Vector.Create();

	private readonly Vector SightForwardPoint = Vector.Create();

	private readonly Vector TmpSightDir = Vector.Create();

	private readonly Vector TmpTargetDir = Vector.Create();

	private readonly Vector TmpArrowEnd = Vector.Create();

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskSetSightToTarget.TsTaskSetSightToTarget_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_TargetBlackboardKey;

	private static int __PropertyOffset_BoneName;

	private static int __PropertyOffset_EnableDebugDraw;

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
	public unsafe string BoneName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoneName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoneName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnableDebugDraw
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDebugDraw);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDebugDraw) = value;
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsTargetBlackboardKey = TargetBlackboardKey;
			TsBoneName = FNameUtil.GetDynamicFName(BoneName);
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
		if (((object)this).GetType() == typeof(TsTaskSetSightToTarget) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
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
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		if (charActorComp == null || !((EntityComponent)charActorComp).Valid)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		int id = ((ObjectBase)((EntityComponent)charActorComp).Entity).Id;
		if (string.IsNullOrEmpty(TsTargetBlackboardKey))
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "TsTaskSetSightToTarget 未配置目标黑板键", default(ReadOnlySpan<(string, object)>));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		CharacterAnimationComponent component = ((EntityComponent)charActorComp).Entity.GetComponent<CharacterAnimationComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "TsTaskSetSightToTarget 拿不到AnimationComponent", new ReadOnlySpan<(string, object)>(("EntityId", (object)id)));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		if (!component.EnableSightDirect)
		{
			Log.Instance.Warn((ELogModule)27, (ELogAuthor)104, "TsTaskSetSightToTarget 没有开启视线驱动", new ReadOnlySpan<(string, object)>(("EntityId", (object)id)));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		int? intValueByEntity = BlackboardController.Instance.GetIntValueByEntity(id, TsTargetBlackboardKey);
		BaseActorComponent baseActorComponent = ((intValueByEntity.HasValue && intValueByEntity >= 0) ? EntitySystem.Instance.GetComponent<BaseActorComponent>(intValueByEntity.Value) : null);
		if (baseActorComponent != null && ((EntityComponent)baseActorComponent).Valid)
		{
			component.SetSightTargetItem(baseActorComponent);
		}
		else
		{
			Vector val2 = (TsBoneName.HasValue ? component.GetBoneWorldLocation(TsBoneName.Value, TmpBoneLocation) : charActorComp.ActorLocationProxy);
			component.GetWorldDefaultSightDirect(SightForwardPoint);
			SightForwardPoint.MultiplyEqual(10000.0);
			SightForwardPoint.AdditionEqual(val2);
			component.SetSightTargetPoint(SightForwardPoint);
		}
		if (EnableDebugDraw)
		{
			Vector val3 = (TsBoneName.HasValue ? component.GetBoneWorldLocation(TsBoneName.Value, TmpBoneLocation) : charActorComp.ActorLocationProxy);
			Vector worldSightDirect = component.GetWorldSightDirect(TmpSightDir);
			TmpArrowEnd.DeepCopy(worldSightDirect);
			TmpArrowEnd.MultiplyEqual(500.0);
			TmpArrowEnd.AdditionEqual(val3);
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)this, val3.ToUeVector(false), TmpArrowEnd.ToUeVector(false), 100f, currentDirColor, 1f, 2f);
			if (baseActorComponent != null && ((EntityComponent)baseActorComponent).Valid)
			{
				TmpTargetDir.DeepCopy(baseActorComponent.ActorLocationProxy);
				TmpTargetDir.SubtractionEqual(val3);
				TmpTargetDir.Normalize(9.99999993922529E-09);
			}
			else
			{
				component.GetWorldDefaultSightDirect(TmpTargetDir);
			}
			TmpArrowEnd.DeepCopy(TmpTargetDir);
			TmpArrowEnd.MultiplyEqual(500.0);
			TmpArrowEnd.AdditionEqual(val3);
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)this, val3.ToUeVector(false), TmpArrowEnd.ToUeVector(false), 100f, targetDirColor, 1f, 2f);
		}
		((UBTTask_BlueprintBase)this).FinishExecute(true);
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskSetSightToTarget.TsTaskSetSightToTarget_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskSetSightToTarget()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskSetSightToTarget(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskSetSightToTarget(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_ReceiveExecuteAI_Implementation(__ReceiveExecuteAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveExecuteAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveExecuteAI_FunctionParams)__Params).ControlledPawn);
		ReceiveExecuteAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	static TsTaskSetSightToTarget()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
	}
}
