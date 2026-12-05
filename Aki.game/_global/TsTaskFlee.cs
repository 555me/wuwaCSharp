using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskFlee.TsTaskFlee_C")]
public class TsTaskFlee : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const float NEAR_ZERO = 1E-06f;

	private const float NAVIGATION_COMPLETE_DISTANCE = 50f;

	private const double EDGE_Z = 100.0;

	private bool IsInitTsVariables;

	private string TsTargetKey = "";

	private bool TsOverrideTurnSpeed;

	private float TsTurnSpeed;

	private bool TsForceNavigation;

	private bool TsLeapMode;

	private float TsLeapDistance;

	private bool FoundPath;

	private List<Vector>? NavigationPath;

	private int CurrentNavigationIndex;

	private double NavigationEndTime;

	private bool IsFlying;

	private CharacterMoveComponent? MoveComp;

	private float CompleteDistance;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskFlee.TsTaskFlee_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_TargetKey;

	private static int __PropertyOffset_OverrideTurnSpeed;

	private static int __PropertyOffset_TurnSpeed;

	private static int __PropertyOffset_ForceNavigation;

	private static int __PropertyOffset_LeapMode;

	private static int __PropertyOffset_LeapDistance;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string TargetKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool OverrideTurnSpeed
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideTurnSpeed);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideTurnSpeed) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int TurnSpeed
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TurnSpeed);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TurnSpeed) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool ForceNavigation
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForceNavigation);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForceNavigation) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool LeapMode
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeapMode);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeapMode) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float LeapDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeapDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeapDistance) = value;
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsTargetKey = TargetKey;
			TsOverrideTurnSpeed = OverrideTurnSpeed;
			TsTurnSpeed = TurnSpeed;
			TsForceNavigation = ForceNavigation;
			TsLeapMode = LeapMode;
			TsLeapDistance = LeapDistance;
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
		if (((object)this).GetType() == typeof(TsTaskFlee) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController)?.AiController;
		UClassStackOnlyPtr val;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		if (!aiController.AiFlee.HasValue)
		{
			Log instance2 = Log.Instance;
			AiBase value = aiController.AiBase.Value;
			(string, object) reference2 = ("AiBaseId", value.Id);
			instance2.Error((ELogModule)27, (ELogAuthor)6, "没有配置逃跑", new ReadOnlySpan<(string, object)>(in reference2));
			return;
		}
		CharacterActorComponent characterActorComponent = null;
		if (!string.IsNullOrEmpty(TsTargetKey))
		{
			int? entityIdByEntity = BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)((EntityComponent)aiController.CharActorComp).Entity).Id, TsTargetKey);
			if (entityIdByEntity.HasValue)
			{
				Entity val2 = EntitySystem.Instance.Get(entityIdByEntity.Value);
				if (val2 != null)
				{
					characterActorComponent = val2.GetComponent<CharacterActorComponent>();
				}
			}
		}
		else
		{
			EntityHandle? entityHandle = aiController.AiHateList?.GetCurrentTarget();
			object obj;
			if (entityHandle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityHandle.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
			}
			characterActorComponent = (CharacterActorComponent)obj;
		}
		if (characterActorComponent == null)
		{
			FoundPath = false;
			Finish(bSuccess: true);
			return;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		if (charActorComp == null)
		{
			Log instance3 = Log.Instance;
			val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference3 = ("Type", val.GetName());
			instance3.Error((ELogModule)27, (ELogAuthor)30, "CharacterActorComponent Invalid", new ReadOnlySpan<(string, object)>(in reference3));
			return;
		}
		Entity entity2 = ((EntityComponent)charActorComp).Entity;
		if (entity2 == null)
		{
			Log instance4 = Log.Instance;
			val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference4 = ("Type", val.GetName());
			instance4.Error((ELogModule)27, (ELogAuthor)30, "Entity Invalid", new ReadOnlySpan<(string, object)>(in reference4));
			return;
		}
		MoveComp = entity2.GetComponent<CharacterMoveComponent>();
		if (MoveComp == null)
		{
			Log instance5 = Log.Instance;
			val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference5 = ("Type", val.GetName());
			instance5.Error((ELogModule)27, (ELogAuthor)30, "CharacterMoveComponent Invalid", new ReadOnlySpan<(string, object)>(in reference5));
			return;
		}
		if (MoveComp.CharacterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)5))
		{
			IsFlying = true;
		}
		Vector actorLocationProxy = charActorComp.ActorLocationProxy;
		Vector val3 = Vector.Create();
		actorLocationProxy.Subtraction(characterActorComponent.ActorLocationProxy, val3);
		val3.Z = 0.0;
		val3.Normalize(9.999999974752427E-07);
		Vector val4 = Vector.Create(0.0 - val3.Y, val3.X, 0.0);
		AiFlee value2 = aiController.AiFlee.Value;
		MathUtils instance6 = MathUtils.Instance;
		FloatRange value3 = value2.FleeAngle.Value;
		double num = value3.Min;
		value3 = value2.FleeAngle.Value;
		double num2 = instance6.GetRandomRange(num, (double)value3.Max) * 0.01745329238474369;
		double num3 = Math.Cos(num2);
		double num4 = Math.Sin(num2);
		MathUtils instance7 = MathUtils.Instance;
		value3 = value2.FleeDistance.Value;
		double num5 = value3.Min;
		value3 = value2.FleeDistance.Value;
		double randomRange = instance7.GetRandomRange(num5, (double)value3.Max);
		double num6 = 0.0;
		if (IsFlying)
		{
			num6 = value2.FleeHeight;
		}
		FVectorDouble val5 = new FVectorDouble(actorLocationProxy.X + (val3.X * num3 + val4.X * num4) * randomRange, actorLocationProxy.Y + (val3.Y * num3 + val4.Y * num4) * randomRange, actorLocationProxy.Z + num6);
		if (NavigationPath == null)
		{
			NavigationPath = new List<Vector>();
		}
		if (!IsFlying)
		{
			FoundPath = AiControllerLibrary.NavigationFindPath((UObject)(object)ownerController, actorLocationProxy.ToUeVector(false), val5, NavigationPath);
		}
		else
		{
			Vector item = Vector.Create((IVector)(object)actorLocationProxy);
			FoundPath = true;
			NavigationPath.Clear();
			NavigationPath.Add(item);
			NavigationPath.Add(Vector.Create((IVector)(object)val5));
		}
		if (!TsForceNavigation && !FoundPath)
		{
			Vector item2 = Vector.Create((IVector)(object)actorLocationProxy);
			FoundPath = true;
			NavigationPath.Clear();
			NavigationPath.Add(item2);
			NavigationPath.Add(Vector.Create((IVector)(object)val5));
		}
		if (!FoundPath)
		{
			FVectorDouble to = default;
			if (UNavigationSystemV1.D_K2_ProjectPointToNavigation((UObject)(object)GlobalData.World, ref val5, ref to, (ANavigationData)null, default(TSubclassOf<UNavigationQueryFilter>), new FVectorDouble(randomRange, randomRange, 100.0), -1.0))
			{
				FoundPath = AiControllerLibrary.NavigationFindPath((UObject)(object)ownerController, actorLocationProxy.ToUeVector(false), to, NavigationPath);
			}
		}
		if (!FoundPath)
		{
			Finish(bSuccess: true);
			return;
		}
		CurrentNavigationIndex = 1;
		NavigationEndTime = Time.Instance.WorldTime + (double)value2.TimeMilliseconds;
		BaseUnifiedStateComponent component = ((EntityComponent)aiController.CharAiDesignComp).Entity.GetComponent<BaseUnifiedStateComponent>();
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.SetMoveState(ECharMoveState.Run);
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
		if (((object)this).GetType() == typeof(TsTaskFlee) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		if (Time.Instance.WorldTime > NavigationEndTime)
		{
			Finish(bSuccess: true);
			return;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		if (MoveComp.CharacterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)5))
		{
			IsFlying = true;
		}
		else
		{
			IsFlying = false;
		}
		Vector val = Vector.Create((IVector)(object)NavigationPath[CurrentNavigationIndex]);
		val.Subtraction(charActorComp.ActorLocationProxy, val);
		if (!IsFlying)
		{
			GravityUtils.Instance.ConvertToPlanarVectorForActor(charActorComp, val);
		}
		double num = val.Size();
		CompleteDistance = (TsLeapMode ? TsLeapDistance : 50f);
		if (num < (double)CompleteDistance)
		{
			CurrentNavigationIndex++;
			if (CurrentNavigationIndex == NavigationPath.Count)
			{
				Finish(bSuccess: true);
				return;
			}
		}
		val.Z /= num;
		val.X /= num;
		val.Y /= num;
		charActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(val));
		if (TsOverrideTurnSpeed)
		{
			AiControllerLibrary.TurnToDirect(charActorComp, val, TsTurnSpeed);
			return;
		}
		AiWanderInfos? aiWanderInfos = aiController.AiWanderInfos;
		float turnSpeed;
		if (aiWanderInfos == null || !aiWanderInfos.AiWander.HasValue)
		{
			turnSpeed = 360f;
		}
		else
		{
			AiWander value = aiController.AiWanderInfos.AiWander.Value;
			turnSpeed = value.TurnSpeed;
		}
		AiControllerLibrary.TurnToDirect(charActorComp, val, turnSpeed);
	}

	protected override void OnClear()
	{
		if (((UBTTask_BlueprintBase)this).AIOwner is TsAiController tsAiController)
		{
			AiControllerLibrary.ClearInput(tsAiController);
		}
		MoveComp = null;
		NavigationPath = null;
		FoundPath = false;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskFlee.TsTaskFlee_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskFlee()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskFlee(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskFlee(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_ReceiveExecuteAI_Implementation(__ReceiveExecuteAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveExecuteAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveExecuteAI_FunctionParams)__Params).ControlledPawn);
		ReceiveExecuteAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_ReceiveTickAI_Implementation(__ReceiveTickAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveTickAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveTickAI_FunctionParams)__Params).ControlledPawn);
		ReceiveTickAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__ReceiveTickAI_FunctionParams)__Params).DeltaSeconds);
	}
}
