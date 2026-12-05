using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game;
using CSharpScript.Game.Utils;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskBigAnimalEscape.TsTaskBigAnimalEscape_C")]
public class TsTaskBigAnimalEscape : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const double FRONT_RANDOM_RAD = 0.26;

	private const int HALF_PI_DEG = 90;

	private const int DOUBLE_PI_DEG = 360;

	private const int INSPECTION_INTERVAL = 200;

	private const int DEBUG_SEGMENTS = 10;

	private const int DEBUG_RADIUS = 30;

	private const float DEBUG_TIME = 2.5f;

	private const int TURN_COMPLETE_DEG = 30;

	private const int NAVIGATION_COMPLETE_DISTANCE = 2500;

	private const bool DEBUG_MODE = true;

	private bool IsInitTsVariables;

	private string TsEnemyKey = "";

	private float TsTurnSpeed;

	private CharacterActorComponent? ActorComp;

	private CharacterActorComponent? TargetActorComp;

	private bool Initialized;

	private double AngleMin;

	private double AngleMax;

	private double InnerDiameter;

	private double OuterDiameter;

	private double EscapeEndTime;

	private bool FoundLocation;

	private Nullable EscapeLocation;

	private List<Vector>? OptimalDirections;

	protected bool FoundPath;

	private List<Vector>? MovePath;

	private int CurrentMoveIndex;

	private bool NeedTurn;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskBigAnimalEscape.TsTaskBigAnimalEscape_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_EnemyKey;

	private static int __PropertyOffset_TurnSpeed;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string EnemyKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnemyKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnemyKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float TurnSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TurnSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TurnSpeed) = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void InitTsVariables()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTaskBigAnimalEscape) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("InitTsVariables"), StaticClass(), ref num, ref num2))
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
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsEnemyKey = EnemyKey;
			TsTurnSpeed = TurnSpeed;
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
		if (((object)this).GetType() == typeof(TsTaskBigAnimalEscape) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		if (!(ownerController is TsAiController tsAiController))
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)30, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		AiController aiController = tsAiController.AiController;
		if (!InitConfig(aiController))
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		InitTsVariables();
		ActorComp = aiController.CharActorComp;
		if (TsEnemyKey != "")
		{
			int? entityIdByEntity = BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)((EntityComponent)ActorComp).Entity).Id, TsEnemyKey);
			if (entityIdByEntity.HasValue && entityIdByEntity.Value != 0)
			{
				Entity val2 = EntitySystem.Instance.Get(entityIdByEntity.Value);
				if (val2 != null)
				{
					TargetActorComp = val2.GetComponent<CharacterActorComponent>();
				}
			}
		}
		if (TargetActorComp == null)
		{
			TargetActorComp = Global.BaseCharacter.CharacterActorComponent;
		}
		InitData();
		Vector val3 = Vector.Create();
		ActorComp.ActorLocationProxy.Subtraction(TargetActorComp.ActorLocationProxy, val3);
		val3.Z = 0.0;
		val3.Normalize(9.99999993922529E-09);
		FindOptimalDirections(val3);
		if (OptimalDirections.Count == 0)
		{
			Log.Instance.Warn((ELogModule)27, (ELogAuthor)30, "无可行方向，请检查逻辑和配置", new ReadOnlySpan<(string, object)>(("EntityId: ", (object)((ObjectBase)((EntityComponent)ActorComp).Entity).Id)));
			Finish(bSuccess: true);
			return;
		}
		FindEscapeLocation();
		FindMovePath();
		double worldTime = Time.Instance.WorldTime;
		AiFlee value = aiController.AiFlee.Value;
		EscapeEndTime = worldTime + (double)value.TimeMilliseconds;
	}

	private bool InitConfig(AiController aiController)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (Initialized)
		{
			return true;
		}
		Nullable aiFlee = aiController.AiFlee;
		if (!aiFlee.HasValue)
		{
			Log instance = Log.Instance;
			AiBase value = aiController.AiBase.Value;
			(string, object) reference = ("AiBaseId", value.Id);
			instance.Error((ELogModule)27, (ELogAuthor)30, "没有配置逃跑", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		AiFlee value2 = aiFlee.Value;
		FloatRange value3 = value2.FleeAngle.Value;
		AngleMin = value3.Min;
		value2 = aiFlee.Value;
		value3 = value2.FleeAngle.Value;
		AngleMax = value3.Max;
		value2 = aiFlee.Value;
		value3 = value2.FleeDistance.Value;
		InnerDiameter = value3.Min;
		value2 = aiFlee.Value;
		value3 = value2.FleeDistance.Value;
		OuterDiameter = value3.Max;
		Initialized = true;
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void InitData()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTaskBigAnimalEscape) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("InitData"), StaticClass(), ref num, ref num2))
		{
			InitData_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void InitData_Implementation()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (OptimalDirections == null)
		{
			OptimalDirections = new List<Vector>();
		}
		if (!EscapeLocation.HasValue)
		{
			EscapeLocation = new FVectorDouble();
		}
		if (MovePath == null)
		{
			MovePath = new List<Vector>();
		}
		CurrentMoveIndex = 1;
	}

	private void FindOptimalDirections(Vector departure)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		Vector actorForwardProxy = ActorComp.ActorForwardProxy;
		double num = Math.Max(AngleMax - AngleMin, 90.0);
		Vector val = Vector.Create();
		departure.Multiply(-1.0, val);
		int num2 = 4;
		List<(Vector, double)> list = new List<(Vector, double)>();
		for (int i = 0; i < num2; i++)
		{
			int num3 = i * 90;
			Vector val2 = Vector.Create();
			actorForwardProxy.RotateAngleAxis((double)num3, ActorComp.ActorUpProxy, val2);
			double angleByVectorDot = MathUtils.Instance.GetAngleByVectorDot(Vector.op_Implicit(val), Vector.op_Implicit(val2));
			if (!(angleByVectorDot < 90.0))
			{
				angleByVectorDot = MathUtils.Instance.GetAngleByVectorDot(Vector.op_Implicit(departure), Vector.op_Implicit(val2));
				if (!(angleByVectorDot > num))
				{
					list.Add((val2, angleByVectorDot));
				}
			}
		}
		list.Sort(((Vector, double) a, (Vector, double) b) => a.Item2.CompareTo(b.Item2));
		foreach (var item in list)
		{
			OptimalDirections.Add(item.Item1);
		}
	}

	private void FindEscapeLocation()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		Vector val = Vector.Create();
		FVectorDouble value = default;
		foreach (Vector optimalDirection in OptimalDirections)
		{
			for (double num = OuterDiameter; num >= InnerDiameter; num -= 200.0)
			{
				optimalDirection.Multiply(num, val);
				val.AdditionEqual(ActorComp.ActorLocationProxy);
				double num2 = num * Math.Sin(0.26);
				UWorld? world = GlobalData.World;
				FVectorDouble val2 = val.ToUeVector(false);
				FoundLocation = UNavigationSystemV1.D_K2_GetRandomLocationInNavigableRadius((UObject)(object)world, ref val2, ref value, (float)num2, (ANavigationData)null, default(TSubclassOf<UNavigationQueryFilter>));
				if (FoundLocation)
				{
					break;
				}
			}
			if (FoundLocation)
			{
				EscapeLocation = value;
				break;
			}
		}
		if (FoundLocation)
		{
			return;
		}
		Vector val3 = OptimalDirections[0];
		for (double num3 = InnerDiameter; num3 > 0.0; num3 -= 200.0)
		{
			val3.Multiply(num3, val);
			val.AdditionEqual(ActorComp.ActorLocationProxy);
			UWorld? world2 = GlobalData.World;
			FVectorDouble val2 = val.ToUeVector(false);
			FoundLocation = UNavigationSystemV1.D_K2_ProjectPointToNavigation((UObject)(object)world2, ref val2, ref value, (ANavigationData)null, default(TSubclassOf<UNavigationQueryFilter>), default(FVectorDouble), -1.0);
			if (FoundLocation)
			{
				EscapeLocation = value;
				break;
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void FindMovePath()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTaskBigAnimalEscape) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("FindMovePath"), StaticClass(), ref num, ref num2))
		{
			FindMovePath_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void FindMovePath_Implementation()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (!FoundLocation)
		{
			GenerateFailurePath();
			return;
		}
		FoundPath = AiControllerLibrary.NavigationFindPath((UObject)(object)GlobalData.World, ActorComp.ActorLocation, EscapeLocation.Value, MovePath);
		if (GlobalData.IsPlayInEditor && FoundPath)
		{
			int i = 0;
			for (int count = MovePath.Count; i < count; i++)
			{
				UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)this, MovePath[i].ToUeVector(false), 30f, 10, (Nullable)ColorUtils.LinearGreen, 2.5f, 0f);
			}
		}
		if (!FoundPath)
		{
			GenerateFailurePath();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void GenerateFailurePath()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTaskBigAnimalEscape) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GenerateFailurePath"), StaticClass(), ref num, ref num2))
		{
			GenerateFailurePath_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void GenerateFailurePath_Implementation()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		Vector val = Vector.Create();
		OptimalDirections[0].Multiply(200.0, val);
		val.AdditionEqual(ActorComp.ActorLocationProxy);
		Vector item = Vector.Create((IVector)(object)ActorComp.ActorLocationProxy);
		MovePath.Clear();
		MovePath.Add(item);
		MovePath.Add(val);
		FoundPath = true;
		if (GlobalData.IsPlayInEditor)
		{
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)this, EscapeLocation.Value, 30f, 10, (Nullable)ColorUtils.LinearRed, 2.5f, 0f);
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
		if (((object)this).GetType() == typeof(TsTaskBigAnimalEscape) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		if ((ownerController as TsAiController)?.AiController == null)
		{
			Finish(bSuccess: false);
			return;
		}
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null || !((EntityComponent)actorComp).Valid)
		{
			Finish(bSuccess: false);
			return;
		}
		if (Time.Instance.WorldTime > EscapeEndTime)
		{
			Finish(bSuccess: true);
			return;
		}
		BaseUnifiedStateComponent component = ((EntityComponent)ActorComp).Entity.GetComponent<BaseUnifiedStateComponent>();
		Vector val = Vector.Create((IVector)(object)MovePath[CurrentMoveIndex]);
		val.SubtractionEqual(ActorComp.ActorLocationProxy);
		GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, val);
		double num = val.SizeSquared();
		val.Normalize(9.99999993922529E-09);
		double angleByVectorDot = MathUtils.Instance.GetAngleByVectorDot(Vector.op_Implicit(ActorComp.ActorForwardProxy), Vector.op_Implicit(val));
		NeedTurn = angleByVectorDot > 30.0;
		if (CurrentMoveIndex == 1 && NeedTurn)
		{
			if (component != null && ((EntityComponent)component).Valid)
			{
				component.SetMoveState(ECharMoveState.Stand);
			}
			ActorComp.ClearInput();
			AiControllerLibrary.TurnToDirect(ActorComp, val, TsTurnSpeed);
			return;
		}
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.SetMoveState(ECharMoveState.Run);
		}
		if (num < 2500.0)
		{
			CurrentMoveIndex++;
			if (CurrentMoveIndex == MovePath.Count)
			{
				Finish(bSuccess: true);
				return;
			}
		}
		ActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(val));
		AiControllerLibrary.TurnToDirect(ActorComp, val, TsTurnSpeed);
	}

	protected override void OnClear()
	{
		OptimalDirections.Clear();
		FoundLocation = false;
		FoundPath = false;
		MovePath.Clear();
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskBigAnimalEscape.TsTaskBigAnimalEscape_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskBigAnimalEscape()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskBigAnimalEscape(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskBigAnimalEscape(nint NativeObjectPtr)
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

	protected virtual void __CPPCALL_InitData_Implementation()
	{
		InitData_Implementation();
	}

	protected virtual void __CPPCALL_FindMovePath_Implementation()
	{
		FindMovePath_Implementation();
	}

	protected virtual void __CPPCALL_GenerateFailurePath_Implementation()
	{
		GenerateFailurePath_Implementation();
	}

	protected unsafe virtual void __CPPCALL_ReceiveTickAI_Implementation(__ReceiveTickAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveTickAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveTickAI_FunctionParams)__Params).ControlledPawn);
		ReceiveTickAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__ReceiveTickAI_FunctionParams)__Params).DeltaSeconds);
	}
}
