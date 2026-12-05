using System;
using CSharpScript.Game.LevelGamePlay;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskPatrolLogic.TsTaskPatrolLogic_C")]
public class TsTaskPatrolLogic : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const string PROFILE_KEY = "TsTaskNpcPatrol_GetObstacleLocation";

	private const float PATROL_TURN_SPEED = 540f;

	private const float NO_FORWARD_DISTANCE = 100f;

	private const float NO_FORWARD_TURN_SPEED = 10000f;

	private int TsMoveState;

	private bool TsMoveOnePath;

	private bool TsUseLastMoveIndex;

	private float TsMoveSpeed;

	private bool TsCheckObstacles;

	private float TsCheckObstacleTime;

	private float TsCheckObstacleLength;

	private Entity? Entity;

	private CharacterActorComponent? ActorComp;

	private BaseMoveComponent? MoveComp;

	private BaseUnifiedStateComponent? StateComp;

	private CharacterAnimationComponent? AnimComp;

	private AiPatrolController? PatrolLogic;

	private AiPatrolConfig? PatrolConfig;

	private UTraceCapsuleElement? TraceElement;

	private bool IsSplineLoading;

	private bool IsInitTsVariables;

	private bool IsInitComp;

	private bool IsAvoidObstacles;

	private Vector CacheVector = Vector.Create();

	private float CurTime;

	private bool IsMoveFlyingState;

	private float FrameSeconds;

	private float FrameRate;

	private bool IsPause;

	private bool ForceExit;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskPatrolLogic.TsTaskPatrolLogic_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_MoveState;

	private static int __PropertyOffset_MoveOnePath;

	private static int __PropertyOffset_UseLastMoveIndex;

	private static int __PropertyOffset_MoveSpeed;

	private static int __PropertyOffset_CheckObstacles;

	private static int __PropertyOffset_CheckObstacleTime;

	private static int __PropertyOffset_CheckObstacleLength;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int MoveState
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveState);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveState) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool MoveOnePath
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveOnePath);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveOnePath) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool UseLastMoveIndex
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseLastMoveIndex);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseLastMoveIndex) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MoveSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveSpeed) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool CheckObstacles
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckObstacles);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckObstacles) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float CheckObstacleTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckObstacleTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckObstacleTime) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float CheckObstacleLength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckObstacleLength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckObstacleLength) = value;
		}
	}

	private void InitTsVariables()
	{
		TsMoveState = MoveState;
		TsMoveOnePath = MoveOnePath;
		TsCheckObstacleLength = CheckObstacleLength;
		TsCheckObstacleTime = CheckObstacleTime;
		TsCheckObstacles = CheckObstacles;
		TsUseLastMoveIndex = UseLastMoveIndex;
		TsMoveSpeed = MoveSpeed;
		IsInitTsVariables = true;
	}

	private void InitComp(AiController aiController)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		FrameRate = GameSettingsDeviceRender.Instance.FrameRate;
		FrameSeconds = GameSettingsDeviceRender.Instance.FrameSeconds;
		PatrolLogic = aiController.AiPatrol;
		PatrolConfig = PatrolLogic.GetConfig();
		if (PatrolConfig == null)
		{
			Finish(bSuccess: false);
			return;
		}
		IsMoveFlyingState = PatrolConfig.ContainZ;
		Entity = ((EntityComponent)aiController.CharAiDesignComp).Entity;
		ActorComp = aiController.CharActorComp;
		MoveComp = Entity.GetComponent<BaseMoveComponent>();
		if (IsMoveFlyingState && MoveComp != null)
		{
			ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)5,
				Context = "[TsTaskPatrolLogic.InitComp]"
			});
		}
		StateComp = Entity.GetComponent<BaseUnifiedStateComponent>();
		AnimComp = Entity.GetComponent<CharacterAnimationComponent>();
		if (!PatrolLogic.IsInitialized)
		{
			PatrolLogic.GeneratePatrol(initSubPoints: false);
		}
		IsSplineLoading = true;
		IsInitComp = true;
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
		if (((object)this).GetType() == typeof(TsTaskPatrolLogic) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			InitTsVariables();
		}
		if (!IsInitComp)
		{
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
			InitComp(aiController);
		}
		InitBaseInfo();
		if (TraceElement == null)
		{
			InitTraceElement();
		}
	}

	private void InitBaseInfo()
	{
		if (CacheVector == null)
		{
			CacheVector = Vector.Create();
		}
		CurTime = 0f;
		IsPause = false;
		ForceExit = false;
		IsAvoidObstacles = false;
	}

	private void InitTraceElement()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		TraceElement = new UTraceCapsuleElement();
		((UTraceBaseElement)TraceElement).bIsSingle = true;
		((UTraceBaseElement)TraceElement).bIgnoreSelf = true;
		((UTraceBaseElement)TraceElement).AddObjectTypeQuery(KuroObjectTypeQuery.Pawn);
		TraceElement.HalfHeight = ActorComp.DefaultHalfHeight;
		TraceElement.Radius = ActorComp.DefaultRadius;
		((UTraceBaseElement)TraceElement).WorldContextObject = (UObject)(object)ActorComp.Owner;
	}

	private bool SetTraceElement(Vector startLocation, Vector endLocation)
	{
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)TraceElement, (IVector)(object)startLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)TraceElement, (IVector)(object)endLocation);
		return TraceElementCommon.Instance.CapsuleTrace(TraceElement, "TsTaskNpcPatrol_GetObstacleLocation");
	}

	private void CallOutside()
	{
		if (GlobalData.BpEventManager != null)
		{
			PatrolPoint patrolPoint = PatrolLogic?.PatrolPoint;
			if (patrolPoint != null && patrolPoint.IsMain)
			{
				GlobalData.BpEventManager.AI巡逻达到样条点.Broadcast(ActorComp.Actor, PatrolLogic.PatrolIndex);
			}
		}
	}

	private void InitPatrolInfo()
	{
		CreatureDataComponent creatureData = ActorComp.CreatureData;
		PatrolLogic.StartPatrol(TsUseLastMoveIndex, CallOutside);
		creatureData.SetPosAbnormal(value: false);
		PatrolLogic.ResetBaseInfoByMainPoint(MoveComp, StateComp, TsMoveState);
	}

	private bool CheckSplineLoading()
	{
		if (IsSplineLoading)
		{
			AiPatrolController? patrolLogic = PatrolLogic;
			if (patrolLogic != null && patrolLogic.IsInitialized)
			{
				IsSplineLoading = false;
				return true;
			}
		}
		return false;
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
		if (((object)this).GetType() == typeof(TsTaskPatrolLogic) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		if (ForceExit)
		{
			Finish(bSuccess: false);
		}
		else
		{
			if (IsPause)
			{
				return;
			}
			if (CheckSplineLoading())
			{
				InitPatrolInfo();
				PatrolLogic.CheckPatrolEnd();
				return;
			}
			CurTime += deltaSeconds;
			if (TsCheckObstacles && CurTime > TsCheckObstacleTime)
			{
				CurTime = 0f;
				ExecuteObstacle();
				if (IsAvoidObstacles)
				{
					return;
				}
			}
			if (PatrolLogic == null || CheckMoveEnd(PatrolLogic.PatrolPoint))
			{
				PatrolFinish();
				Finish(bSuccess: true);
			}
			else if (CheckCanMove())
			{
				MoveToPatrolPoint(deltaSeconds);
			}
		}
	}

	private bool CheckCanMove()
	{
		if (ForceExit || IsPause || MoveComp == null || !MoveComp.CanMove() || !MoveComp.CanUpdateMovingRotation())
		{
			return false;
		}
		return true;
	}

	private void MoveToPatrolPoint(float deltaSeconds)
	{
		CacheVector.FromUeVector(PatrolLogic.PatrolPoint.Point);
		CacheVector.SubtractionEqual(ActorComp.ActorLocationProxy);
		if (!IsMoveFlyingState)
		{
			Vector cacheVector = CacheVector;
			cacheVector.Z -= (double)ActorComp.HalfHeight;
		}
		double x = CacheVector.X;
		double y = CacheVector.Y;
		double z = CacheVector.Z;
		CacheVector.Z = 0.0;
		double distance = CacheVector.Size();
		CacheVector.Z = z;
		TurnToDirect(CacheVector, distance, deltaSeconds);
		CacheVector.Set(x, y, z);
		MoveCharacter(CacheVector, distance, deltaSeconds);
	}

	private bool TurnToNextPoint()
	{
		if (PatrolLogic?.PatrolPoint == null)
		{
			return false;
		}
		CacheVector.FromUeVector(PatrolLogic.PatrolPoint.Point);
		CacheVector.SubtractionEqual(ActorComp.ActorLocationProxy);
		if (CacheVector.Size() < 100.0)
		{
			return PatrolLogic.CheckPatrolEnd();
		}
		return false;
	}

	private bool CheckMoveEnd(PatrolPoint curPoint)
	{
		if (TurnToNextPoint())
		{
			return true;
		}
		if (curPoint != PatrolLogic.PatrolPoint)
		{
			if (TsMoveOnePath && curPoint.IsMain && !curPoint.IsIgnorePoint && curPoint.Actions != null)
			{
				LevelGeneralController.Instance.ExecuteActionsNew(curPoint.Actions, EntityContext.Create(((ObjectBase)Entity).Id));
			}
			if (PatrolLogic.PatrolPoint.IsMain)
			{
				CallOutside();
				PatrolLogic.ResetBaseInfoByMainPoint(MoveComp, StateComp, TsMoveState);
			}
		}
		return false;
	}

	private void TurnToDirect(Vector moveDirect, double distance, float deltaSeconds)
	{
		CacheVector.FromUeVector(moveDirect);
		CacheVector.Normalize(9.99999993922529E-09);
		float speed = 540f;
		if (distance < 100.0)
		{
			speed = 10000f;
		}
		MoveComp.SmoothCharacterRotation((IRotator)(object)Rotator.Create(0f, (float)MathUtils.Instance.GetAngleByVector2D((IVector)(object)CacheVector), 0f), speed, deltaSeconds);
	}

	private void MoveCharacter(Vector moveDirect, double distance, float deltaSeconds)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		CacheVector.FromUeVector(moveDirect);
		CacheVector.Normalize(9.99999993922529E-09);
		if (!CacheVector.IsNearlyZero(9.999999747378752E-05))
		{
			float num = TsMoveSpeed / FrameRate * (deltaSeconds / FrameSeconds);
			float num2 = deltaSeconds;
			CacheVector.Addition(ActorComp.ActorForwardProxy, CacheVector);
			CacheVector.Normalize(9.99999993922529E-09);
			CacheVector.MultiplyEqual((double)num);
			Nullable val = AnimComp?.GetMeshTransform();
			if ((double)num > distance)
			{
				num2 = (float)(distance / (double)TsMoveSpeed);
				SetPatrolPointLocation();
			}
			else
			{
				MoveComp.MoveCharacter(CacheVector, num2);
			}
			CharacterAnimationComponent? animComp = AnimComp;
			if (animComp != null && ((EntityComponent)animComp).Valid && Entity.GetTickInterval() > 1)
			{
				AActor? owner = ActorComp.Owner;
				if (owner != null && owner.WasRecentlyRenderedOnScreen(0.2f) && val.HasValue)
				{
					AnimComp.SetModelBuffer(val.Value, num2 * 1000f * CharacterModel.Instance.InverseSelfCenteredTimeDilation);
				}
			}
		}
		else if (Entity.GetTickInterval() <= 1)
		{
			AnimComp.StopModelBuffer();
		}
		MoveComp.IsSpecialMove = true;
		MoveComp.HasMoveInput = true;
		MoveComp.Speed = TsMoveSpeed;
	}

	private void SetPatrolPointLocation()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		CacheVector.FromUeVector(PatrolLogic.PatrolPoint.Point);
		if (!IsMoveFlyingState)
		{
			Vector cacheVector = CacheVector;
			cacheVector.Z += (double)ActorComp.HalfHeight;
		}
		ActorComp.SetActorLocation(CacheVector.ToUeVector(false), "角色移动到位置.MoveCharacter", sweep: false);
	}

	private void ExecuteObstacle()
	{
		if (PatrolLogic?.PatrolPoint?.Point == null)
		{
			IsAvoidObstacles = false;
			return;
		}
		CacheVector.FromUeVector(PatrolLogic.PatrolPoint.Point);
		CacheVector.SubtractionEqual(ActorComp.ActorLocationProxy);
		CacheVector.Z = 0.0;
		CacheVector.Normalize(9.99999993922529E-09);
		CacheVector.MultiplyEqual((double)TsCheckObstacleLength);
		CacheVector.AdditionEqual(ActorComp.ActorLocationProxy);
		bool flag = SetTraceElement(ActorComp.ActorLocationProxy, CacheVector);
		UKuroHitResult hitResult = ((UTraceBaseElement)TraceElement).HitResult;
		if (!flag || hitResult == null || !hitResult.bBlockingHit)
		{
			IsAvoidObstacles = false;
			return;
		}
		if (!IsAvoidObstacles)
		{
			StopMove();
		}
		IsAvoidObstacles = true;
	}

	private void StopMove()
	{
		if (AnimComp != null)
		{
			AnimComp.StopModelBuffer();
		}
		if (MoveComp != null)
		{
			MoveComp.Speed = 0f;
			MoveComp.HasMoveInput = false;
			MoveComp.IsSpecialMove = false;
			MoveComp.StopMove(isStop: true, "TsTaskPatrolLogic.OnClear");
		}
		if (ActorComp != null)
		{
			ActorComp.ClearInput();
		}
	}

	private void PatrolFinish()
	{
		ForceExit = true;
		StopMove();
		CallOutside();
		PatrolLogic?.PatrolFinish();
	}

	protected override void OnAbort()
	{
		PatrolFinish();
	}

	protected override void OnClear()
	{
		if (((UBTTask_BlueprintBase)this).AIOwner is TsAiController)
		{
			StopMove();
			CurTime = 0f;
			ForceExit = false;
			IsPause = false;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskPatrolLogic.TsTaskPatrolLogic_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskPatrolLogic()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskPatrolLogic(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskPatrolLogic(nint NativeObjectPtr)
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
