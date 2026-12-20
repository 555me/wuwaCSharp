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

	[StaticVariableRuleIgnore]
	private static readonly int[] FLY_PITCH_ANGLES;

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

	private Vector? PitchAxisCache;

	private Quat? PitchQuatCache;

	private List<QuatNode>? QuatNodeQueue;

	private List<QuatNode>? FlyNodeQueue;

	private List<Vector>? NavigationPath;

	private bool FoundPath;

	private FVectorDouble SelectedLocation;

	private double CdInternal;

	private static bool StaticVariablesInited;

	private static List<Quat>? QuaternionQueue;

	private static List<float>? PitchRadQueue;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Animal/TsTaskQueryFleeLocation.TsTaskQueryFleeLocation_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_TargetKey;

	private static int __PropertyOffset_DebugMode;

	private static int __PropertyOffset_Radius;

	private static int __PropertyOffset_IsFly;

	private static int __PropertyOffset_RestrictInWater;

	private static int __PropertyOffset_WaterSurfaceMargin;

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

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsFly
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFly);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFly) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool RestrictInWater
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RestrictInWater);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RestrictInWater) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float WaterSurfaceMargin
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterSurfaceMargin);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterSurfaceMargin) = value;
		}
	}

	static TsTaskQueryFleeLocation()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		FLY_PITCH_ANGLES = new int[7] { 0, 30, -30, 60, -60, 90, -90 };
		QueryExtent = new FVectorDouble(100.0, 100.0, 1000.0);
		StaticVariablesInited = false;
		QuaternionQueue = null;
		PitchRadQueue = null;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		InitStaticVariables();
		StaticVariablesInited = true;
	}

	public static void ResetStaticDefaultValue()
	{
		QuaternionQueue = null;
		PitchRadQueue = null;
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
		PitchRadQueue = new List<float>(FLY_PITCH_ANGLES.Length);
		int[] fLY_PITCH_ANGLES = FLY_PITCH_ANGLES;
		foreach (int num3 in fLY_PITCH_ANGLES)
		{
			PitchRadQueue.Add((float)num3 * ((float)Math.PI / 180f));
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
		PitchAxisCache = Vector.Create();
		PitchQuatCache = Quat.Create(0.0, 0.0, 0.0, 1.0);
		if (IsFly)
		{
			FlyNodeQueue = new List<QuatNode>(QuaternionQueue.Count * PitchRadQueue.Count);
			foreach (Quat item2 in QuaternionQueue)
			{
				_ = item2;
				foreach (float item3 in PitchRadQueue)
				{
					_ = item3;
					FlyNodeQueue.Add(new QuatNode(Quat.Create(0.0, 0.0, 0.0, 1.0), 0.0));
				}
			}
		}
		else
		{
			QuatNodeQueue = new List<QuatNode>(QuaternionQueue.Count);
			foreach (Quat item4 in QuaternionQueue)
			{
				QuatNode item = new QuatNode(item4, Math.Abs(item4.Z));
				QuatNodeQueue.Add(item);
			}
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
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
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
			instance2.Info((ELogModule)97, (ELogAuthor)6, "AnimalDebug SwitchAnimalState2", (ReadOnlySpan<(string, object)>)buffer);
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
				Log.Instance.Info((ELogModule)97, (ELogAuthor)6, "AnimalDebug QueryFlee2 FindTarget Failed", default(ReadOnlySpan<(string, object)>));
			}
			Finish(bSuccess: false);
			return;
		}
		if (!QueryFleeLocation())
		{
			if (animalDebug)
			{
				Log.Instance.Info((ELogModule)97, (ELogAuthor)6, "AnimalDebug QueryFlee3 QueryFleeLocation Failed", default(ReadOnlySpan<(string, object)>));
			}
			Finish(bSuccess: false);
			return;
		}
		FVectorDouble selectedLocation = SelectedLocation;
		BlackboardController.Instance.SetVectorValueByEntity(((ObjectBase)((EntityComponent)Character).Entity).Id, "FleeLocation", (float)selectedLocation.X, (float)selectedLocation.Y, (float)selectedLocation.Z);
		if (animalDebug)
		{
			Log.Instance.Info((ELogModule)97, (ELogAuthor)6, "AnimalDebug QueryFlee4", new ReadOnlySpan<(string, object)>(("FleeLocation", (object)selectedLocation)));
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
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		if (IsFly)
		{
			return QueryFlyFleeLocation();
		}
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
			FVectorDouble point = item2.VectorCache.ToUeVector(false);
			if (RestrictInWater && !AiWaterHelper.TryClampPoint(Character, ref point, WaterSurfaceMargin))
			{
				continue;
			}
			FVectorDouble val = default;
			if (UNavigationSystemV1.D_K2_ProjectPointToNavigation((UObject)(object)GlobalData.World, ref point, ref val, (ANavigationData)null, default(TSubclassOf<UNavigationQueryFilter>), QueryExtent, -1.0))
			{
				FVectorDouble val2 = val;
				NavigationPath.Clear();
				UWorld? world = GlobalData.World;
				FVectorDouble val3 = actorLocationProxy.ToUeVector(false);
				List<Vector>? navigationPath = NavigationPath;
				bool? strict = RestrictInWater;
				bool flag = AiControllerLibrary.NavigationFindPath((UObject)(object)world, val3, val2, navigationPath, null, strict);
				if (flag && RestrictInWater)
				{
					List<Vector>? navigationPath2 = NavigationPath;
					Vector val4 = navigationPath2[navigationPath2.Count - 1];
					FVectorDouble point2 = new FVectorDouble(val4.X, val4.Y, val4.Z + (double)Character.ScaledHalfHeight);
					if (!AiWaterHelper.TryClampPoint(Character, ref point2, WaterSurfaceMargin))
					{
						continue;
					}
					val4.Set(point2.X, point2.Y, point2.Z);
				}
				if (flag)
				{
					FoundPath = flag;
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					ref(string, object) reference = ref buffer[0];
					CharacterActorComponent? character = Character;
					reference = ("Actor", (character != null) ? ((UnrealUObject)character.Actor).GetName() : null);
					buffer[1] = ("target", val2);
					buffer[2] = ("self", actorLocationProxy);
					instance.Warn((ELogModule)86, (ELogAuthor)6, "FoundPath", (ReadOnlySpan<(string, object)>)buffer);
				}
				if (FoundPath)
				{
					List<Vector>? navigationPath3 = NavigationPath;
					Vector val5 = navigationPath3[navigationPath3.Count - 1];
					SelectedLocation = new FVectorDouble(val5.X, val5.Y, val5.Z);
					if (GlobalData.IsPlayInEditor && DebugMode)
					{
						DebugDraw(val2, ColorUtils.LinearGreen);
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

	private bool QueryFlyFleeLocation()
	{
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		Vector actorLocationProxy = Character.ActorLocationProxy;
		actorLocationProxy.Subtraction(TargetCharacter.ActorLocationProxy, VectorCache1);
		if (!VectorCache1.Normalize(9.99999993922529E-09))
		{
			VectorCache1.DeepCopy(Character.ActorForwardProxy);
			VectorCache1.Normalize(9.99999993922529E-09);
		}
		Vector vectorCache = VectorCache3;
		vectorCache.DeepCopy(VectorCache1);
		Vector.CrossProduct(Vector.UpVectorProxy, vectorCache, PitchAxisCache);
		if (!PitchAxisCache.Normalize(9.99999993922529E-09))
		{
			PitchAxisCache.DeepCopy(Character.ActorRightProxy);
			PitchAxisCache.Z = 0.0;
			if (!PitchAxisCache.Normalize(9.99999993922529E-09))
			{
				PitchAxisCache.DeepCopy(Vector.RightVectorProxy);
			}
		}
		Vector actorForwardProxy = Character.ActorForwardProxy;
		int num = 0;
		foreach (float item in PitchRadQueue)
		{
			Quat.ConstructorByAxisAngle(PitchAxisCache, item, PitchQuatCache);
			PitchQuatCache.RotateVector(vectorCache, VectorCache1);
			foreach (Quat item2 in QuaternionQueue)
			{
				item2.RotateVector(VectorCache1, VectorCache2);
				VectorCache2.Normalize(9.99999993922529E-09);
				QuatNode quatNode = FlyNodeQueue[num++];
				quatNode.CostBase = 0.5 * (1.0 - vectorCache.DotProduct(VectorCache2));
				quatNode.Cost = 0.5 * (1.0 - actorForwardProxy.DotProduct(VectorCache2));
				quatNode.VectorCache.DeepCopy(VectorCache2);
				quatNode.VectorCache.MultiplyEqual((double)TsRadius);
				quatNode.VectorCache.AdditionEqual(actorLocationProxy);
			}
		}
		double turnCostWeight = 0.25;
		double num2 = vectorCache.DotProduct(actorForwardProxy);
		if (num2 > 0.707)
		{
			turnCostWeight = 1.0;
		}
		else if (num2 > 0.0)
		{
			turnCostWeight = 0.75;
		}
		FlyNodeQueue.Sort((QuatNode a, QuatNode b) => (turnCostWeight * (a.Cost - b.Cost) + (1.0 - turnCostWeight) * (a.CostBase - b.CostBase)).CompareTo(0.0));
		DebugDrawFly();
		FoundPath = false;
		foreach (QuatNode item3 in FlyNodeQueue)
		{
			FVectorDouble point = item3.VectorCache.ToUeVector(false);
			if (RestrictInWater && !AiWaterHelper.TryClampPoint(Character, ref point, WaterSurfaceMargin))
			{
				continue;
			}
			if (!AiLibrary.IsFlightPathClear(Character, in point))
			{
				if (GlobalData.IsPlayInEditor && DebugMode)
				{
					DebugDraw(point, ColorUtils.LinearRed);
				}
				continue;
			}
			SelectedLocation = point;
			FoundPath = true;
			if (GlobalData.IsPlayInEditor && DebugMode)
			{
				DebugDraw(point, ColorUtils.LinearGreen);
			}
			return true;
		}
		return false;
	}

	private void DebugDrawFly()
	{
		_ = GlobalData.IsPlayInEditor;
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
