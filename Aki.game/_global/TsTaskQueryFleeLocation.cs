using System;
using System.Collections.Generic;
using CSharpScript.Game.Utils;
using CSharpScript.Game.World.Controller;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Animal/TsTaskQueryFleeLocation.TsTaskQueryFleeLocation_C")]
public class TsTaskQueryFleeLocation : TsTaskAbortImmediatelyBase, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	private const string BLACKBOARD_KEY_FLEE_LOCATION = "FleeLocation";

	private const int ANGLE_INTERVAL = 30;

	private const int RADIUS = 300;

	private const double TURN_COST_WEIGHT = 0.25;

	private const double TURN_COST_WEIGHT_2 = 0.75;

	private const double TURN_COST_WEIGHT_3 = 1.0;

	private const int TURN_COST_DIVIDING_LINE_2 = 0;

	private const double TURN_COST_DIVIDING_LINE_3 = 0.707;

	private const bool TEST_MODE = false;

	private const double QUERY_LOCATION_CD = 0.5;

	private static readonly FVectorDouble QueryExtent;

	private CharacterActorComponent? Character;

	private CharacterActorComponent? TargetCharacter;

	private bool IsInitTsVariables;

	private string TsTargetKey = "";

	private int TsRadius = 300;

	private Vector? VectorCache1;

	private Vector? VectorCache2;

	private Vector? VectorCache3;

	private List<QuatNode>? QuatNodeQueue;

	private List<Vector>? NavigationPath;

	private bool FoundPath;

	private double CdInternal;

	private static bool StaticVariablesInited;

	private static List<Quat>? QuaternionQueue;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Animal/TsTaskQueryFleeLocation.TsTaskQueryFleeLocation_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_TargetKey;

	private static int __PropertyOffset_DebugMode;

	private static int __PropertyOffset_Radius;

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
	public unsafe bool DebugMode
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugMode);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugMode) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int Radius
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Radius);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Radius) = value;
		}
	}

	static TsTaskQueryFleeLocation()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		QueryExtent = new FVectorDouble(100.0, 100.0, 1000.0);
		StaticVariablesInited = false;
		QuaternionQueue = null;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		QuaternionQueue = new List<Quat>();
		QuaternionQueue.Add(Quat.Create(0.0, 0.0, 0.0, 1.0));
		int num = 6;
		for (int i = 1; i < num; i++)
		{
			float num2 = (float)((double)(i * 30) * 0.5 * 0.01745329238474369);
			Quat item = Quat.Create(0.0, 0.0, Math.Sin(num2), Math.Cos(num2));
			QuaternionQueue.Add(item);
			Quat item2 = Quat.Create(0.0, 0.0, Math.Sin(0f - num2), Math.Cos(0f - num2));
			QuaternionQueue.Add(item2);
		}
		StaticVariablesInited = true;
	}

	public static void ResetStaticDefaultValue()
	{
		QuaternionQueue = null;
		StaticVariablesInited = false;
	}

	private static void InitStaticVariables()
	{
		QuaternionQueue = new List<Quat>();
		QuaternionQueue.Add(Quat.Create(0.0, 0.0, 0.0, 1.0));
		int num = 6;
		for (int i = 1; i < num; i++)
		{
			float num2 = (float)((double)(i * 30) * 0.5 * 0.01745329238474369);
			Quat item = Quat.Create(0.0, 0.0, Math.Sin(num2), Math.Cos(num2));
			QuaternionQueue.Add(item);
			Quat item2 = Quat.Create(0.0, 0.0, Math.Sin(0f - num2), Math.Cos(0f - num2));
			QuaternionQueue.Add(item2);
		}
	}

	private void InitTsVariables(AiController aiController)
	{
		if (IsInitTsVariables)
		{
			return;
		}
		TsTargetKey = TargetKey;
		TsRadius = Radius;
		VectorCache1 = Vector.Create();
		VectorCache2 = Vector.Create();
		VectorCache3 = Vector.Create();
		QuatNodeQueue = new List<QuatNode>();
		foreach (Quat item2 in QuaternionQueue)
		{
			QuatNode item = new QuatNode(item2, Math.Abs(item2.Z));
			QuatNodeQueue.Add(item);
		}
		NavigationPath = new List<Vector>();
		CdInternal = -1.0;
		IsInitTsVariables = true;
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
		if (((object)this).GetType() == typeof(TsTaskQueryFleeLocation) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (!StaticVariablesInited)
		{
			InitStaticVariables();
			StaticVariablesInited = true;
		}
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)30, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		InitTsVariables(aiController);
		bool animalDebug = ServerGmController.Instance.AnimalDebug;
		if (animalDebug)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Tree", ((UBTNode)this).TreeAsset);
			buffer[1] = ("WorldTimeSeconds", Time.Instance.WorldTimeSeconds);
			buffer[2] = ("CdInternal", CdInternal);
			instance2.Info((ELogModule)95, (ELogAuthor)6, "AnimalDebug SwitchAnimalState2", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (Time.Instance.WorldTimeSeconds < CdInternal)
		{
			Finish(bSuccess: false);
			return;
		}
		CdInternal = Time.Instance.WorldTimeSeconds + 0.5;
		Character = aiController.CharActorComp;
		if (!FindTarget())
		{
			if (ServerGmController.Instance.AnimalDebug)
			{
				Log.Instance.Info((ELogModule)95, (ELogAuthor)6, "AnimalDebug QueryFlee2 FindTarget Failed", default(ReadOnlySpan<(string, object)>));
			}
			Finish(bSuccess: false);
			return;
		}
		if (!QueryFleeLocation())
		{
			if (animalDebug)
			{
				Log.Instance.Info((ELogModule)95, (ELogAuthor)6, "AnimalDebug QueryFlee3 QueryFleeLocation Failed", default(ReadOnlySpan<(string, object)>));
			}
			Finish(bSuccess: false);
			return;
		}
		int count = NavigationPath.Count;
		Vector val2 = NavigationPath[count - 1];
		BlackboardController.Instance.SetVectorValueByEntity(((ObjectBase)((EntityComponent)Character).Entity).Id, "FleeLocation", (float)val2.X, (float)val2.Y, (float)val2.Z);
		if (animalDebug)
		{
			Log.Instance.Info((ELogModule)95, (ELogAuthor)6, "AnimalDebug QueryFlee4", new ReadOnlySpan<(string, object)>(("FleeLocation", (object)val2)));
		}
		Finish(bSuccess: true);
	}

	private bool FindTarget()
	{
		if (TsTargetKey != "")
		{
			int? entityIdByEntity = BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)((EntityComponent)Character).Entity).Id, TsTargetKey);
			if (entityIdByEntity.HasValue)
			{
				Entity val = EntitySystem.Instance.Get(entityIdByEntity.Value);
				if (val != null)
				{
					TargetCharacter = val.GetComponent<CharacterActorComponent>();
					return true;
				}
			}
		}
		return false;
	}

	private bool QueryFleeLocation()
	{
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		Vector actorLocationProxy = Character.ActorLocationProxy;
		actorLocationProxy.Subtraction(TargetCharacter.ActorLocationProxy, VectorCache1);
		VectorCache1.Z = 0.0;
		VectorCache1.Normalize(9.99999993922529E-09);
		VectorCache3.DeepCopy(VectorCache1);
		VectorCache1.MultiplyEqual((double)TsRadius);
		FoundPath = false;
		Vector actorForwardProxy = Character.ActorForwardProxy;
		foreach (QuatNode item in QuatNodeQueue)
		{
			item.Quaternion.RotateVector(VectorCache1, VectorCache2);
			item.VectorCache.DeepCopy(VectorCache2);
			VectorCache2.Z = 0.0;
			VectorCache2.Normalize(9.99999993922529E-09);
			item.Cost = 0.5 * (1.0 - actorForwardProxy.DotProduct(VectorCache2));
			item.VectorCache.AdditionEqual(actorLocationProxy);
		}
		double turnCostWeight = 0.25;
		double num = VectorCache3.DotProduct(actorForwardProxy);
		if (num > 0.707)
		{
			turnCostWeight = 1.0;
		}
		else if (num > 0.0)
		{
			turnCostWeight = 0.75;
		}
		QuatNodeQueue.Sort((QuatNode a, QuatNode b) => (turnCostWeight * (a.Cost - b.Cost) + (1.0 - turnCostWeight) * (a.CostBase - b.CostBase)).CompareTo(0.0));
		DebugDraw2();
		foreach (QuatNode item2 in QuatNodeQueue)
		{
			FVectorDouble val = default;
			UWorld? world = GlobalData.World;
			FVectorDouble val2 = item2.VectorCache.ToUeVector(false);
			if (UNavigationSystemV1.D_K2_ProjectPointToNavigation((UObject)(object)world, ref val2, ref val, (ANavigationData)null, default(TSubclassOf<UNavigationQueryFilter>), QueryExtent, -1.0))
			{
				Vector val3 = Vector.Create((IVector)(object)val);
				bool flag = AiControllerLibrary.NavigationFindPath((UObject)(object)GlobalData.World, actorLocationProxy.ToUeVector(false), val3.ToUeVector(false), NavigationPath);
				if (flag)
				{
					FoundPath = flag;
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					ref(string, object) reference = ref buffer[0];
					CharacterActorComponent? character = Character;
					reference = ("Actor", (character != null) ? ((UnrealUObject)character.Actor).GetName() : null);
					buffer[1] = ("target", val3);
					buffer[2] = ("self", actorLocationProxy);
					instance.Warn((ELogModule)84, (ELogAuthor)6, "FoundPath", (ReadOnlySpan<(string, object)>)buffer);
				}
				if (FoundPath)
				{
					if (GlobalData.IsPlayInEditor && DebugMode)
					{
						DebugDraw(val3.ToUeVector(false), ColorUtils.LinearGreen);
					}
					break;
				}
				if (GlobalData.IsPlayInEditor && DebugMode)
				{
					DebugDraw(item2.VectorCache.ToUeVector(false), ColorUtils.LinearRed);
				}
			}
			else if (GlobalData.IsPlayInEditor && DebugMode)
			{
				DebugDraw(item2.VectorCache.ToUeVector(false), ColorUtils.LinearRed);
			}
		}
		return FoundPath;
	}

	private void DebugDraw(FVectorDouble location, FLinearColor color)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)this, location, 20f, 10, (Nullable)color, 5f, 0f);
	}

	private void DebugDraw2()
	{
		_ = GlobalData.IsPlayInEditor;
	}

	protected override void OnClear()
	{
		Character = null;
		TargetCharacter = null;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Animal/TsTaskQueryFleeLocation.TsTaskQueryFleeLocation_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskQueryFleeLocation()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskQueryFleeLocation(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskQueryFleeLocation(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_ReceiveExecuteAI_Implementation(__ReceiveExecuteAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveExecuteAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveExecuteAI_FunctionParams)__Params).ControlledPawn);
		ReceiveExecuteAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
