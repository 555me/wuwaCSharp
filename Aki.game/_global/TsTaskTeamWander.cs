using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskTeamWander.TsTaskTeamWander_C")]
public class TsTaskTeamWander : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const int THREADHOLD_ABS = 500;

	private const double THREADHOLD_RATIO = 1.3;

	private const int THREADHOLD_ARRIVE = 10;

	private const int ALLY_DETECT_PERIOD = 1000;

	private const int TRIGGER_PERIOD = 500;

	private const int NAV_INTERVAL_TIME = 3;

	private bool IsInitTsVariables;

	private float TsAllyDetect;

	private float TsTurnSpeed;

	private bool TsWalkOff;

	private EMoveDirection CurrentMoveDirect = EMoveDirection.None;

	private double NextDetectAllyTime;

	private Vector Destination = Vector.Create();

	private Vector LastDestination = Vector.Create();

	private Vector TmpDestinationToTarget = Vector.Create();

	private Vector TmpSelfToTarget = Vector.Create();

	private Vector TmpDirection = Vector.Create();

	private Vector TmpVector = Vector.Create();

	private Vector TmpVector2 = Vector.Create();

	private Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private HashSet<EMoveDirection> BlockDirectionsCache = new HashSet<EMoveDirection>();

	private double NextTriggerTime;

	private bool FirstFrame;

	private float NavigationInterval;

	private AiRootMotionSuppressState RootMotionSuppressState;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskTeamWander.TsTaskTeamWander_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_AllyDetect;

	private static int __PropertyOffset_TurnSpeed;

	private static int __PropertyOffset_WalkOff;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float AllyDetect
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AllyDetect);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AllyDetect) = value;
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
	public unsafe bool WalkOff
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_WalkOff);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_WalkOff) = value;
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsAllyDetect = AllyDetect;
			TsTurnSpeed = TurnSpeed;
			TsWalkOff = WalkOff;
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
		if (((object)this).GetType() == typeof(TsTaskTeamWander) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		InitTsVariables();
		CurrentMoveDirect = EMoveDirection.None;
		if (!(ownerController is TsAiController tsAiController))
		{
			return;
		}
		AiController aiController = tsAiController.AiController;
		if (aiController.CharAiDesignComp != null)
		{
			if (!TsWalkOff)
			{
				((EntityComponent)aiController.CharActorComp).Entity.GetComponent<BaseMoveComponent>()?.SetWalkOffLedgeRecord(walkOff: false);
			}
			((EntityComponent)aiController.CharActorComp).Entity.GetComponent<CharacterUnifiedStateComponent>().SetMoveState(ECharMoveState.Walk);
			if (Destination == null)
			{
				Destination = Vector.Create();
				LastDestination = Vector.Create();
			}
			if (TmpDestinationToTarget == null)
			{
				TmpDestinationToTarget = Vector.Create();
				TmpSelfToTarget = Vector.Create();
				TmpVector = Vector.Create();
				TmpVector2 = Vector.Create();
				TmpDirection = Vector.Create();
				TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);
			}
			if (BlockDirectionsCache == null)
			{
				BlockDirectionsCache = new HashSet<EMoveDirection>();
			}
			NavigationInterval = 3f;
			NextDetectAllyTime = 0.0;
			NextTriggerTime = Time.Instance.Now;
			FirstFrame = true;
			AiControllerLibrary.SetRootMotionSuppressed(aiController.CharActorComp, aiController.CharAiDesignComp.Force3DMoveAndFacing, ref RootMotionSuppressState);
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
		if (((object)this).GetType() == typeof(TsTaskTeamWander) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		NavigationInterval += deltaSeconds;
		if (!(ownerController is TsAiController tsAiController))
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			Finish(bSuccess: false);
			return;
		}
		AiController aiController = tsAiController.AiController;
		EntityHandle currentTarget = aiController.AiHateList.GetCurrentTarget();
		if (currentTarget == null || !currentTarget.Valid)
		{
			Finish(bSuccess: true);
			return;
		}
		CharacterActorComponent component = ((Entity)currentTarget.Entity).GetComponent<CharacterActorComponent>();
		if (component == null)
		{
			Finish(bSuccess: true);
			return;
		}
		CharacterAiComponent charAiDesignComp = aiController.CharAiDesignComp;
		bool force3DMoveAndFacing = charAiDesignComp.Force3DMoveAndFacing;
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		AiControllerLibrary.SetRootMotionSuppressed(charActorComp, force3DMoveAndFacing, ref RootMotionSuppressState);
		if (force3DMoveAndFacing)
		{
			StopMoveToLocation(charActorComp);
		}
		if (Time.Instance.Now < NextTriggerTime)
		{
			component.ActorLocationProxy.Subtraction(charActorComp.ActorLocationProxy, TmpSelfToTarget);
			TmpDirection.DeepCopy(TmpSelfToTarget);
			if (!force3DMoveAndFacing)
			{
				GravityUtils.Instance.ConvertToPlanarVectorForActor(charActorComp, TmpSelfToTarget);
			}
			SetInputParams(charActorComp, TmpSelfToTarget, TmpDirection, force3DMoveAndFacing);
			return;
		}
		NextTriggerTime = Time.Instance.Now + 500.0;
		AiAreaMemberData aiTeamAreaMemberData = aiController.AiTeam.GetAiTeamAreaMemberData(aiController);
		if (aiTeamAreaMemberData == null || aiTeamAreaMemberData.AreaIndex < 0)
		{
			return;
		}
		if (FirstFrame)
		{
			FirstFrame = false;
			if (AiControllerLibrary.InTeamArea(aiController, aiTeamAreaMemberData))
			{
				Finish(bSuccess: true);
				return;
			}
		}
		else if (AiControllerLibrary.InTeamArea(aiController, aiTeamAreaMemberData, 0.5f))
		{
			Finish(bSuccess: true);
			return;
		}
		Vector actorLocationProxy = component.ActorLocationProxy;
		float num = (aiTeamAreaMemberData.CachedControllerYaw + aiTeamAreaMemberData.AngleCenter) * ((float)Math.PI / 180f);
		TmpVector.Set(Math.Cos(num) * (double)aiTeamAreaMemberData.DistanceCenter, Math.Sin(num) * (double)aiTeamAreaMemberData.DistanceCenter, 0.0);
		aiTeamAreaMemberData.Group.GravityQuat.RotateVector(TmpVector, Destination);
		Destination.AdditionEqual(aiTeamAreaMemberData.CachedTargetLocation);
		if (charAiDesignComp.InWater)
		{
			FVectorDouble point = Destination.ToUeVector(false);
			if (AiWaterHelper.TryClampPoint(charActorComp, ref point, 0f))
			{
				Destination.FromUeVector(ref point);
			}
		}
		if (!force3DMoveAndFacing)
		{
			GravityUtils.Instance.SetZnInGravityForActor(charActorComp, Destination, GravityUtils.Instance.GetZnInGravityForActor(charActorComp, charActorComp.ActorLocationProxy));
		}
		actorLocationProxy.Subtraction(aiController.CharActorComp.ActorLocationProxy, TmpSelfToTarget);
		TmpDirection.DeepCopy(TmpSelfToTarget);
		actorLocationProxy.Subtraction(Destination, TmpDestinationToTarget);
		GravityUtils.Instance.ConvertToPlanarVectorForActor(charActorComp, TmpSelfToTarget);
		GravityUtils.Instance.ConvertToPlanarVectorForActor(charActorComp, TmpDestinationToTarget);
		double num2 = TmpSelfToTarget.Size();
		double num3 = TmpDestinationToTarget.Size();
		if (num2 < 0.0001)
		{
			charActorComp.ActorForwardProxy.Multiply(-1.0, TmpSelfToTarget);
		}
		else
		{
			TmpSelfToTarget.DivisionEqual(num2);
		}
		if (num3 < 0.0001)
		{
			charActorComp.ActorForwardProxy.Multiply(-1.0, TmpDestinationToTarget);
		}
		else
		{
			TmpDestinationToTarget.DivisionEqual(num3);
		}
		float num4 = GravityUtils.Instance.GetAngleOffsetInGravityForActor(charActorComp, TmpDestinationToTarget, TmpSelfToTarget) * ((float)Math.PI / 180f);
		double forwardBackwardLength = num2 - num3;
		double rightLeftLength = num3 * (double)num4;
		if (Time.Instance.Now > NextDetectAllyTime)
		{
			NextDetectAllyTime = Time.Instance.Now + 1000.0;
			AiControllerLibrary.AllyBlockDirections(aiController, TmpSelfToTarget, TsAllyDetect, BlockDirectionsCache);
		}
		UpdateCurrentMoveDirection(forwardBackwardLength, rightLeftLength, aiTeamAreaMemberData, BlockDirectionsCache, charActorComp.ActorLocationProxy, TmpSelfToTarget, force3DMoveAndFacing);
		if (!force3DMoveAndFacing && NavigationInterval > 3f)
		{
			NavigationInterval = 0f;
			if (SetMoveToLocation(Destination, aiController.CharActorComp, component))
			{
				return;
			}
			StopMoveToLocation(aiController.CharActorComp);
		}
		SetInputParams(charActorComp, TmpSelfToTarget, TmpDirection, force3DMoveAndFacing);
	}

	private void UpdateCurrentMoveDirection(double forwardBackwardLength, double rightLeftLength, AiAreaMemberData areaMemberData, HashSet<EMoveDirection> blockDirections, Vector selfLocation, Vector forwardDirect, bool force3DMoveAndFacing)
	{
		if (forwardBackwardLength > (double)areaMemberData.MaxDistanceOffset)
		{
			CurrentMoveDirect = GetMoveDirectionForwardBackward(forwardBackwardLength);
			return;
		}
		if (rightLeftLength > (double)(areaMemberData.MaxAngleOffset * ((float)Math.PI / 180f) * areaMemberData.DistanceCenter))
		{
			CurrentMoveDirect = GetMoveDirectionRightLeft(rightLeftLength);
			return;
		}
		var (eMoveDirection, eMoveDirection2) = GetMoveDirection(forwardBackwardLength, rightLeftLength);
		if (blockDirections.Contains(eMoveDirection2) || (!force3DMoveAndFacing && AiControllerLibrary.NavigationBlockDirectionE(((UBTTask_BlueprintBase)this).AIOwner, selfLocation, forwardDirect, eMoveDirection2)))
		{
			eMoveDirection2 = EMoveDirection.None;
		}
		if (blockDirections.Contains(eMoveDirection) || (!force3DMoveAndFacing && AiControllerLibrary.NavigationBlockDirectionE(((UBTTask_BlueprintBase)this).AIOwner, selfLocation, forwardDirect, eMoveDirection)))
		{
			eMoveDirection = eMoveDirection2;
			eMoveDirection2 = EMoveDirection.None;
		}
		if (eMoveDirection2 == EMoveDirection.None)
		{
			CurrentMoveDirect = eMoveDirection;
		}
		else if (CurrentMoveDirect == eMoveDirection2)
		{
			if ((CurrentMoveDirect == EMoveDirection.Forward || CurrentMoveDirect == EMoveDirection.Backward) && NeedChangeDirect(forwardBackwardLength, rightLeftLength))
			{
				CurrentMoveDirect = eMoveDirection;
			}
		}
		else
		{
			CurrentMoveDirect = eMoveDirection;
		}
	}

	private void StopMoveToLocation(CharacterActorComponent character)
	{
		BaseMoveComponent component = ((EntityComponent)character).Entity.GetComponent<BaseMoveComponent>();
		if (component != null && component.MoveController.IsMovingToLocation())
		{
			component.MoveController.StopMoveToLocation("TsTaskTeamWander.StopMoveToLocation");
		}
		LastDestination.Reset();
	}

	private bool SetMoveToLocation(Vector target, CharacterActorComponent actorComp, CharacterActorComponent targetCharacter)
	{
		TmpVector2.DeepCopy(target);
		BaseMoveComponent component = ((EntityComponent)actorComp).Entity.GetComponent<BaseMoveComponent>();
		if (component == null)
		{
			return false;
		}
		if ((!LastDestination.IsNearlyZero(9.999999747378752E-05) || Vector.Dist(LastDestination, TmpVector2) < 100.0) && component.MoveController.IsMovingToLocation())
		{
			LastDestination.DeepCopy(TmpVector2);
			return true;
		}
		LastDestination.DeepCopy(TmpVector2);
		bool flag = (CurrentMoveDirect == EMoveDirection.Left || CurrentMoveDirect == EMoveDirection.Right) && actorComp.WanderDirectionType == EWanderDirectionType.FB;
		return component.MoveController.NavigateMoveToLocation(new MoveToPointConfigImpl
		{
			Position = TmpVector2,
			UseNearestDirection = !flag,
			FaceToPosition = (flag ? null : targetCharacter.ActorLocationProxy),
			ResetCondition = () => false
		}, true, clear: false, "TsTaskTeamWander.SetMoveToLocation");
	}

	private void SetInputParams(CharacterActorComponent actorComp, Vector faceToTargetActor, Vector forwardDirect, bool force3DMoveAndFacing)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		CharacterAiComponent charAiDesignComp = ((TsAiController)(object)((UBTTask_BlueprintBase)this).AIOwner).AiController.CharAiDesignComp;
		if (force3DMoveAndFacing)
		{
			FVectorDouble val = Destination.ToUeVector(false);
			FVectorDouble actorLocation = actorComp.ActorLocation;
			FVectorDouble moveDirect = (ref val) - (ref actorLocation);
			if (moveDirect.Size() < 10.0)
			{
				AiControllerLibrary.ClearInput((TsAiController)(object)((UBTTask_BlueprintBase)this).AIOwner);
				return;
			}
			if (moveDirect.SizeSquared() > 9.99999993922529E-09)
			{
				moveDirect.Normalize(9.99999993922529E-09);
			}
			AiControllerLibrary.Apply3DMoveInput(charAiDesignComp, actorComp, ECharMoveState.Walk, in moveDirect, forwardDirect.ToUeVector(false), TsTurnSpeed);
			return;
		}
		if (CurrentMoveDirect == EMoveDirection.None)
		{
			AiControllerLibrary.ClearInput((TsAiController)(object)((UBTTask_BlueprintBase)this).AIOwner);
			return;
		}
		TmpVector.DeepCopy(forwardDirect);
		GravityUtils.Instance.TurnVectorByDirectionInGravityForActor(actorComp, TmpVector, CurrentMoveDirect);
		BaseMoveComponent component = ((EntityComponent)actorComp).Entity.GetComponent<BaseMoveComponent>();
		if (component == null || !component.MoveController.IsMovingToLocation())
		{
			BaseUnifiedStateComponent component2 = ((EntityComponent)actorComp).Entity.GetComponent<BaseUnifiedStateComponent>();
			if (component2 == null || component2.MoveState != ECharMoveState.Walk)
			{
				AiControllerLibrary.TurnToDirect(actorComp, TmpVector, TsTurnSpeed);
				actorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(actorComp.ActorForwardProxy), clearGravityDirect: true);
			}
			else
			{
				GravityUtils.Instance.ConvertToPlanarVectorForActor(actorComp, TmpVector);
				AiControllerLibrary.InputNearestDirection(actorComp, TmpVector, TmpQuat, TmpVector2, TsTurnSpeed, useNearestDirection: true, faceToTargetActor);
			}
		}
	}

	private (EMoveDirection, EMoveDirection) GetMoveDirection(double forwardBackwardLength, double rightLeftLength)
	{
		if (Math.Abs(forwardBackwardLength) > Math.Abs(rightLeftLength))
		{
			return (GetMoveDirectionForwardBackward(forwardBackwardLength), GetMoveDirectionRightLeft(rightLeftLength));
		}
		return (GetMoveDirectionRightLeft(rightLeftLength), GetMoveDirectionForwardBackward(forwardBackwardLength));
	}

	private EMoveDirection GetMoveDirectionForwardBackward(double length)
	{
		if (!(Math.Abs(length) < 10.0))
		{
			if (!(length > 0.0))
			{
				return EMoveDirection.Backward;
			}
			return EMoveDirection.Forward;
		}
		return EMoveDirection.None;
	}

	private EMoveDirection GetMoveDirectionRightLeft(double length)
	{
		if (!(Math.Abs(length) < 10.0))
		{
			if (!(length > 0.0))
			{
				return EMoveDirection.Left;
			}
			return EMoveDirection.Right;
		}
		return EMoveDirection.None;
	}

	private bool NeedChangeDirect(double lengthMain, double lengthSecond)
	{
		double num = Math.Abs(lengthMain);
		if (num < 10.0)
		{
			return true;
		}
		double num2 = Math.Abs(lengthSecond);
		if (num * 1.3 < num2)
		{
			return num + 500.0 < num2;
		}
		return false;
	}

	protected override void OnClear()
	{
		if (((UBTTask_BlueprintBase)this).AIOwner is TsAiController tsAiController)
		{
			BaseMoveComponent component = ((EntityComponent)tsAiController.AiController.CharActorComp).Entity.GetComponent<BaseMoveComponent>();
			component?.MoveController.StopMoveToLocation("TsTaskTeamWander.OnClear");
			LastDestination.Reset();
			AiControllerLibrary.ClearInput(tsAiController);
			AiControllerLibrary.RestoreRootMotion(tsAiController.AiController?.CharActorComp, ref RootMotionSuppressState);
			if (!TsWalkOff)
			{
				component?.SetWalkOffLedgeRecord(walkOff: true);
			}
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskTeamWander.TsTaskTeamWander_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskTeamWander()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskTeamWander(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskTeamWander(nint NativeObjectPtr)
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
