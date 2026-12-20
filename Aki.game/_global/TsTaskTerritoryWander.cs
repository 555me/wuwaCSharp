using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Utils;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskTerritoryWander.TsTaskTerritoryWander_C")]
public class TsTaskTerritoryWander : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const double PI = 3.14;

	private const int NAVIGATION_END_TIME = 5000;

	private const int NAVIGATION_COMPLETE_DISTANCE = 20;

	private Nullable RangeCenter;

	private FVectorDouble TargetLocation;

	private bool FoundPath;

	private readonly List<FVectorDouble> NavigationPath = new List<FVectorDouble>();

	private readonly List<Vector> NavigationResult = new List<Vector>();

	private int CurrentNavigationIndex;

	private CharacterActorComponent? ActorComp;

	private CharacterMoveComponent? MoveComp;

	private BaseUnifiedStateComponent? UnifiedStateComp;

	private FVectorDouble CacheVector;

	private double NavigationEndTime;

	private bool IsInitTsVariables;

	private float TsAngle;

	private float TsInnerDiameter;

	private float TsOuterDiameter;

	private bool TsForceNavigation;

	private float TsTurnSpeed;

	private bool TsDebugMode;

	private bool TsRun;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskTerritoryWander.TsTaskTerritoryWander_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_RangeCenterKey;

	private static int __PropertyOffset_RangeRadius;

	private static int __PropertyOffset_UseCurrentLocationAsCenter;

	private static int __PropertyOffset_Angle;

	private static int __PropertyOffset_InnerDiameter;

	private static int __PropertyOffset_OuterDiameter;

	private static int __PropertyOffset_ForceNavigation;

	private static int __PropertyOffset_Run;

	private static int __PropertyOffset_TurnSpeed;

	private static int __PropertyOffset_DebugMode;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string RangeCenterKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangeCenterKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangeCenterKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float RangeRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangeRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangeRadius) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool UseCurrentLocationAsCenter
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseCurrentLocationAsCenter);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseCurrentLocationAsCenter) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float Angle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Angle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Angle) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float InnerDiameter
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InnerDiameter);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InnerDiameter) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float OuterDiameter
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OuterDiameter);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OuterDiameter) = value;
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
	public unsafe bool Run
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Run);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Run) = value;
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

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsAngle = Angle;
			TsInnerDiameter = InnerDiameter;
			TsOuterDiameter = OuterDiameter;
			TsForceNavigation = ForceNavigation;
			TsTurnSpeed = TurnSpeed;
			TsDebugMode = DebugMode;
			TsRun = Run;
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
		if (((object)this).GetType() == typeof(TsTaskTerritoryWander) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		ActorComp = aiController.CharActorComp;
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null || !((EntityComponent)actorComp).Valid)
		{
			Finish(bSuccess: false);
			return;
		}
		Entity entity = ((EntityComponent)ActorComp).Entity;
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		MoveComp = entity.GetComponent<CharacterMoveComponent>();
		UnifiedStateComp = entity.GetComponent<BaseUnifiedStateComponent>();
		if (!RangeCenter.HasValue)
		{
			if (RangeCenterKey != "")
			{
				int id = ((ObjectBase)entity).Id;
				Vector vectorValueByEntity = BlackboardController.Instance.GetVectorValueByEntity(id, RangeCenterKey);
				if (vectorValueByEntity == null)
				{
					Log.Instance.Error((ELogModule)27, (ELogAuthor)30, "[TaskTerritoryWander] 不存在Blackboard Value", new ReadOnlySpan<(string, object)>(("Key", (object)RangeCenterKey)));
					Finish(bSuccess: false);
					return;
				}
				RangeCenter = new FVectorDouble((double)vectorValueByEntity.X, (double)vectorValueByEntity.Y, (double)vectorValueByEntity.Z);
			}
			else if (UseCurrentLocationAsCenter)
			{
				RangeCenter = ActorComp.ActorLocation;
			}
			else
			{
				Vector initLocation = component.GetInitLocation();
				RangeCenter = new FVectorDouble((double)initLocation.X, (double)initLocation.Y, (double)initLocation.Z);
			}
		}
		FindWanderLocation();
		FindWanderPath();
		NavigationEndTime = Time.Instance.WorldTime + 5000.0;
		CurrentNavigationIndex = 1;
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
		if (((object)this).GetType() == typeof(TsTaskTerritoryWander) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		if (!(ownerController is TsAiController))
		{
			Finish(bSuccess: false);
			return;
		}
		if (TsForceNavigation && !FoundPath)
		{
			Finish(bSuccess: false);
			return;
		}
		CharacterMoveComponent? moveComp = MoveComp;
		if (moveComp == null || !moveComp.CanMove())
		{
			Finish(bSuccess: false);
			return;
		}
		if (Time.Instance.WorldTime > NavigationEndTime)
		{
			Finish(bSuccess: true);
			return;
		}
		BaseUnifiedStateComponent? unifiedStateComp = UnifiedStateComp;
		if (unifiedStateComp != null && ((EntityComponent)unifiedStateComp).Valid)
		{
			if (TsRun)
			{
				UnifiedStateComp.SetMoveState(ECharMoveState.Run);
			}
			else
			{
				UnifiedStateComp.SetMoveState(ECharMoveState.Walk);
			}
		}
		FVectorDouble val = NavigationPath[CurrentNavigationIndex];
		FVectorDouble actorLocation = ActorComp.ActorLocation;
		CacheVector = (ref val) - (ref actorLocation);
		if (MoveComp == null || MoveComp.IsStandardGravity)
		{
			CacheVector.Z = 0.0;
		}
		else
		{
			Vector gravityDirect = MoveComp.GravityDirect;
			ref FVectorDouble cacheVector = ref CacheVector;
			actorLocation = new FVectorDouble(gravityDirect.X, gravityDirect.Y, gravityDirect.Z);
			CacheVector = FVectorDouble.VectorPlaneProject(ref cacheVector, ref actorLocation);
		}
		double num = CacheVector.Size();
		CacheVector.Normalize(9.99999993922529E-09);
		if (CurrentNavigationIndex == NavigationPath.Count - 1 && num < 20.0)
		{
			Finish(bSuccess: true);
			return;
		}
		if (num < 20.0)
		{
			CurrentNavigationIndex++;
		}
		ActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(CacheVector));
		ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit(FVectorDouble.op_Implicit(ref CacheVector)), clearGravityDirect: true);
		ActorComp.SetOverrideTurnSpeed(TsTurnSpeed);
	}

	private (double X, double Y) RandomPointInFanRing(double inner, double outer, double minAngle, double maxAngle)
	{
		if (minAngle > maxAngle || inner > outer || inner < 0.0)
		{
			return (X: 0.0, Y: 0.0);
		}
		double randomRange = MathUtils.Instance.GetRandomRange(inner * inner, outer * outer);
		double randomRange2 = MathUtils.Instance.GetRandomRange(minAngle, maxAngle);
		double num = Math.Sqrt(randomRange);
		return (X: num * Math.Cos(randomRange2), Y: num * Math.Sin(randomRange2));
	}

	protected override void OnClear()
	{
		if (((UBTTask_BlueprintBase)this).AIOwner is TsAiController tsAiController)
		{
			AiControllerLibrary.ClearInput(tsAiController);
		}
		UnifiedStateComp?.SetMoveState(ECharMoveState.Stand);
		ActorComp = null;
		MoveComp = null;
		UnifiedStateComp = null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void FindWanderLocation()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTaskTerritoryWander) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("FindWanderLocation"), StaticClass(), ref num, ref num2))
		{
			FindWanderLocation_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void FindWanderLocation_Implementation()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble actorLocation = ActorComp.ActorLocation;
		(double, double) tuple = RandomPointInFanRing(TsInnerDiameter, TsOuterDiameter, (double)((ActorComp.ActorRotation.Yaw - TsAngle / 2f) / 180f) * 3.14, (double)((ActorComp.ActorRotation.Yaw + TsAngle / 2f) / 180f) * 3.14);
		TargetLocation.X = actorLocation.X + tuple.Item1;
		TargetLocation.Y = actorLocation.Y + tuple.Item2;
		TargetLocation.Z = actorLocation.Z;
		FVectorDouble value = RangeCenter.Value;
		if (FVectorDouble.DistSquared2D(ref TargetLocation, ref value) >= (double)(RangeRadius * RangeRadius))
		{
			TargetLocation.X = actorLocation.X - tuple.Item1;
			TargetLocation.Y = actorLocation.Y - tuple.Item2;
			if (FVectorDouble.DistSquared2D(ref TargetLocation, ref value) >= (double)(RangeRadius * RangeRadius))
			{
				TargetLocation.X = value.X;
				TargetLocation.Y = value.Y;
			}
			TargetLocation.Z = actorLocation.Z;
		}
		DebugDraw();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void FindWanderPath()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTaskTerritoryWander) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("FindWanderPath"), StaticClass(), ref num, ref num2))
		{
			FindWanderPath_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void FindWanderPath_Implementation()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		NavigationResult.Clear();
		FoundPath = AiControllerLibrary.NavigationFindPath((UObject)(object)this, ActorComp.ActorLocation, TargetLocation, NavigationResult);
		NavigationPath.Clear();
		if (FoundPath)
		{
			foreach (Vector item in NavigationResult)
			{
				NavigationPath.Add(new FVectorDouble(item.X, item.Y, item.Z));
			}
			return;
		}
		NavigationPath.Add(ActorComp.ActorLocation);
		NavigationPath.Add(TargetLocation);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void DebugDraw()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTaskTerritoryWander) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("DebugDraw"), StaticClass(), ref num, ref num2))
		{
			DebugDraw_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void DebugDraw_Implementation()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		if (TsDebugMode && GlobalData.IsPlayInEditor)
		{
			UKismetSystemLibrary.D_DrawDebugCone((UObject)(object)this, ActorComp.ActorLocation, ActorComp.ActorForward, TsOuterDiameter, (float)((double)(TsAngle / 360f) * 3.14), 0f, 12, ColorUtils.LinearGreen, 3f, 0f);
			UKismetSystemLibrary.D_DrawDebugCone((UObject)(object)this, ActorComp.ActorLocation, ActorComp.ActorForward, TsInnerDiameter, (float)((double)(TsAngle / 360f) * 3.14), 0f, 12, ColorUtils.LinearRed, 3f, 0f);
			UKismetSystemLibrary.D_DrawDebugCircle((UObject)(object)this, RangeCenter.Value, RangeRadius, 24, (Nullable)ColorUtils.LinearYellow, 3f, 0f, (Nullable)FVectorDouble.ForwardVector, (Nullable)FVectorDouble.RightVector, true);
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)this, TargetLocation, 30f, 10, (Nullable)ColorUtils.LinearRed, 3f, 0f);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskTerritoryWander.TsTaskTerritoryWander_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskTerritoryWander()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskTerritoryWander(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskTerritoryWander(nint NativeObjectPtr)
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

	protected virtual void __CPPCALL_FindWanderLocation_Implementation()
	{
		FindWanderLocation_Implementation();
	}

	protected virtual void __CPPCALL_FindWanderPath_Implementation()
	{
		FindWanderPath_Implementation();
	}

	protected virtual void __CPPCALL_DebugDraw_Implementation()
	{
		DebugDraw_Implementation();
	}
}
