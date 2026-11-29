using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Utils;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/TsTaskNpcPatrol.TsTaskNpcPatrol_C")]
public class TsTaskNpcPatrol : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const string PROFILE_KEY = "TsTaskNpcPatrol_GetObstacleLocation";

	private const float CHECK_RAYCAST_INTERVAL = 0.5f;

	private readonly int[] DEBUG_CONFIG_ID = new int[2] { 109002526, 109002530 };

	private Entity? Entity;

	private CharacterActorComponent? ActorComp;

	private BaseMoveComponent? MoveComp;

	private CharacterUnifiedStateComponent? StateComp;

	private CharacterAnimationComponent? AnimComp;

	private CharacterAiComponent? AiComp;

	private Vector? CacheCrossVector;

	private Vector? CacheVector;

	private Vector? SingleMoveForward;

	private float CurTime;

	private float ChangeMoveTimeInternal;

	private UTraceBoxElement? TraceElement;

	private bool IsInit;

	private bool IsPause;

	private bool ForceExit;

	private int EntityConfigId;

	private bool IsDebugEntity;

	private TsCharacterDebugComponent? DebugComp;

	private AiPatrolController? PatrolLogic;

	private AiPatrolConfig? PatrolConfig;

	private bool IsInitTsVariables;

	private bool TsDebugMode;

	private int TsMoveState;

	private bool TsMoveOnePath;

	private bool TsUseSimpleMove;

	private float TsRaycastLength;

	private float TsChangeMoveTime;

	private float TsChangeMoveAngle;

	private float TsMaxChangeAngle;

	private float TsChangeMoveDistance;

	private Action<ELevelEventState>? HandleMoveEnd;

	private Action<ECharMoveState, ECharMoveState>? ChangeStateHandle;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/TsTaskNpcPatrol.TsTaskNpcPatrol_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_DebugMode;

	private static int __PropertyOffset_MoveState;

	private static int __PropertyOffset_MoveOnePath;

	private static int __PropertyOffset_UseSimpleMove;

	private static int __PropertyOffset_RaycastLength;

	private static int __PropertyOffset_ChangeMoveTime;

	private static int __PropertyOffset_ChangeMoveAngle;

	private static int __PropertyOffset_MaxChangeAngle;

	private static int __PropertyOffset_ChangeMoveDistance;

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
	public unsafe bool UseSimpleMove
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseSimpleMove);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseSimpleMove) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float RaycastLength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RaycastLength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RaycastLength) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float ChangeMoveTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChangeMoveTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChangeMoveTime) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float ChangeMoveAngle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChangeMoveAngle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChangeMoveAngle) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MaxChangeAngle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxChangeAngle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxChangeAngle) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float ChangeMoveDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChangeMoveDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChangeMoveDistance) = value;
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsDebugMode = DebugMode;
			TsMoveState = MoveState;
			TsMoveOnePath = MoveOnePath;
			TsUseSimpleMove = UseSimpleMove;
			TsRaycastLength = RaycastLength;
			TsChangeMoveTime = ChangeMoveTime;
			TsChangeMoveAngle = ChangeMoveAngle;
			TsMaxChangeAngle = MaxChangeAngle;
			TsChangeMoveDistance = ChangeMoveDistance;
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
		if (((object)this).GetType() == typeof(TsTaskNpcPatrol) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		if (!(ownerController is TsAiController))
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			Finish(bSuccess: false);
			return;
		}
		AiController aiController = ((TsAiController)(object)ownerController).AiController;
		PatrolLogic = aiController.AiPatrol;
		PatrolConfig = PatrolLogic.GetConfig();
		if (PatrolConfig == null)
		{
			Finish(bSuccess: false);
			return;
		}
		ActorComp = aiController.CharActorComp;
		if (GlobalData.IsPlayInEditor)
		{
			DebugComp = ActorComp.Actor.TsCharacterDebugComponent;
		}
		Entity = ((EntityComponent)aiController.CharAiDesignComp).Entity;
		InitBaseInfo();
		InitTraceElement();
		if (AiPatrolController.OpenNpcPatrolDebugMode)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Id", EntityConfigId);
			buffer[1] = ("IsLogicAutonomousProxy", ActorComp.IsAutonomousProxy);
			buffer[2] = ("IsMoveAutonomousProxy", ActorComp.IsMoveAutonomousProxy);
			instance2.Info((ELogModule)97, (ELogAuthor)43, "NPC开始巡逻", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (HandleMoveEnd == null)
		{
			HandleMoveEnd = ExecuteMoveEnd;
		}
		PatrolLogic.GeneratePatrol(initSubPoints: false);
		InitPatrolInfo();
	}

	private void InitBaseInfo()
	{
		if (CacheVector == null)
		{
			CacheCrossVector = Vector.Create();
			CacheVector = Vector.Create();
			SingleMoveForward = Vector.Create();
		}
		MoveComp = Entity.GetComponent<BaseMoveComponent>();
		StateComp = Entity.GetComponent<CharacterUnifiedStateComponent>();
		AnimComp = Entity.GetComponent<CharacterAnimationComponent>();
		AiComp = Entity.GetComponent<CharacterAiComponent>();
		CurTime = 0f;
		IsInit = false;
		IsPause = false;
		ForceExit = false;
		EntityConfigId = ActorComp.CreatureData.GetPbDataId();
		IsDebugEntity = false;
		int[] dEBUG_CONFIG_ID = DEBUG_CONFIG_ID;
		for (int i = 0; i < dEBUG_CONFIG_ID.Length; i++)
		{
			if (dEBUG_CONFIG_ID[i] == EntityConfigId)
			{
				IsDebugEntity = true;
				break;
			}
		}
		if (DebugComp != null)
		{
			DebugComp.ClearDebugPatrolPoints();
		}
		if (IsDebugEntity && AiPatrolController.OpenNpcPatrolDebugMode)
		{
			ChangeStateHandle = HandleChangedState;
			EventSystem.Instance.AddWithTarget(Entity, EEventName.CharOnUnifiedMoveStateChanged, ChangeStateHandle);
		}
	}

	private void HandleChangedState(ECharMoveState oldState, ECharMoveState newState)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		if (!IsInit)
		{
			return;
		}
		if (newState == ECharMoveState.Other)
		{
			ForceExit = true;
		}
		else if (AiComp.AiController.AiPatrol.CheckMoveStateChanged(StateComp, TsMoveState))
		{
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				(AiComp?.AiController?.AiPatrol)?.ChangeMoveState(StateComp, TsMoveState);
			}), (Stat)null, (string)null);
		}
	}

	private void InitTraceElement()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (TraceElement == null)
		{
			TraceElement = new UTraceBoxElement();
			((UTraceBaseElement)TraceElement).bIsSingle = true;
			((UTraceBaseElement)TraceElement).bIgnoreSelf = true;
			TraceElement.SetBoxHalfSize(TsRaycastLength / 2f, 20f, ActorComp.HalfHeight / 2f);
			((UTraceBaseElement)TraceElement).DrawTime = 0.5f;
			TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)TraceElement, ColorUtils.LinearGreen);
			TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)TraceElement, ColorUtils.LinearRed);
			((UTraceBaseElement)TraceElement).AddObjectTypeQuery(KuroObjectTypeQuery.Pawn);
			((UTraceBaseElement)TraceElement).SetDrawDebugTrace((EDrawDebugTrace)(TsDebugMode ? 2 : 0));
		}
		((UTraceBaseElement)TraceElement).WorldContextObject = (UObject)(object)ActorComp.Owner;
	}

	private void InitPatrolInfo()
	{
		Vector actorLocationProxy = ActorComp.ActorLocationProxy;
		CreatureDataComponent creatureData = ActorComp.CreatureData;
		PatrolLogic.StartPatrol(useLastIndex: false, null);
		creatureData.SetPosAbnormal(value: false);
		PatrolLogic.ResetBaseInfoByMainPoint(MoveComp, StateComp, TsMoveState);
		if (TsDebugMode && DebugComp != null)
		{
			DebugComp.SaveDebugPatrolPoint(actorLocationProxy);
		}
		MoveToPatrolPoint();
		IsInit = true;
	}

	private void MoveToPatrolPoint()
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		PatrolPoint patrolPoint = PatrolLogic.PatrolPoint;
		if (patrolPoint == null)
		{
			Finish(bSuccess: false);
			return;
		}
		CacheVector.FromUeVector(patrolPoint.Point);
		CacheVector.SubtractionEqual(ActorComp.ActorLocationProxy);
		CacheVector.Normalize(9.99999993922529E-09);
		SingleMoveForward.FromUeVector(CacheVector);
		MoveCharacterPoint item = new MoveCharacterPoint
		{
			Index = 0,
			Position = patrolPoint.Point,
			MoveState = (EPatrolMoveState)TsMoveState
		};
		List<MoveCharacterPoint> list = new List<MoveCharacterPoint> { item };
		MoveCharacterConfig config = new MoveCharacterConfig
		{
			Points = OneOf<MoveCharacterPoint, IList<MoveCharacterPoint>>.op_Implicit((IList<MoveCharacterPoint>)list),
			Navigation = true,
			IsFly = PatrolConfig.ContainZ,
			DebugMode = TsDebugMode,
			Loop = false,
			Callback = HandleMoveEnd,
			ReturnFalseWhenNavigationFailed = false
		};
		MoveComp.MoveAlongPath(config, "TsTaskNpcPatrol.MoveToPatrolPoint");
	}

	private void ExecuteMoveEnd(ELevelEventState result)
	{
		switch (result)
		{
		case ELevelEventState.Success:
		{
			PatrolPoint patrolPoint = PatrolLogic.PatrolPoint;
			if (CheckMoveEnd(patrolPoint))
			{
				PatrolLogic.PatrolFinish();
				Finish(bSuccess: true);
			}
			else
			{
				if (patrolPoint == PatrolLogic.PatrolPoint)
				{
					break;
				}
				patrolPoint = PatrolLogic.PatrolPoint;
				if (patrolPoint == null)
				{
					Finish(bSuccess: true);
					break;
				}
				if (patrolPoint.IsMain)
				{
					PatrolLogic.ResetBaseInfoByMainPoint(MoveComp, StateComp, TsMoveState);
				}
				MoveToPatrolPoint();
			}
			break;
		}
		case ELevelEventState.Failure:
			Finish(bSuccess: false);
			break;
		case ELevelEventState.Error:
			PatrolError();
			break;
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
		if (((object)this).GetType() == typeof(TsTaskNpcPatrol) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
			if (ChangeMoveTimeInternal > 0f)
			{
				ChangeMoveTimeInternal -= deltaSeconds;
				if (ChangeMoveTimeInternal < 0f)
				{
					MoveToPatrolPoint();
				}
			}
			CurTime += deltaSeconds;
			if (CurTime > 0.5f)
			{
				CurTime = 0f;
				ExecuteObstacle();
			}
		}
	}

	private void ExecuteObstacle()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (IsDebugEntity && AiPatrolController.OpenNpcPatrolDebugMode && DebugComp != null)
		{
			DebugComp.SaveDebugPatrolPoint(ActorComp.ActorLocationProxy);
		}
		if (GetObstacleLocation())
		{
			Vector currentToLocation = MoveComp.MoveController.GetCurrentToLocation();
			Vector val = CalculateAmendForward(currentToLocation);
			if (!(Math.Abs(MathUtils.Instance.GetAngleByVectorDot(Vector.op_Implicit(SingleMoveForward), Vector.op_Implicit(val))) > (double)TsMaxChangeAngle))
			{
				CalculateAmendMovePoint(val);
			}
		}
	}

	private Vector CalculateAmendForward(Vector toLocation)
	{
		CacheVector.FromUeVector(toLocation);
		CacheVector.SubtractionEqual(ActorComp.ActorLocationProxy);
		CacheVector.Z = 0.0;
		CacheVector.Normalize(9.99999993922529E-09);
		Vector.CrossProduct(ActorComp.ActorForwardProxy, CacheVector, CacheCrossVector);
		CacheVector.FromUeVector(ActorComp.ActorForwardProxy);
		if (CacheCrossVector.Z > 0.0)
		{
			CacheVector.RotateAngleAxis((double)(0f - TsChangeMoveAngle), Vector.UpVectorProxy, CacheVector);
		}
		else
		{
			CacheVector.RotateAngleAxis((double)TsChangeMoveAngle, Vector.UpVectorProxy, CacheVector);
		}
		return CacheVector;
	}

	private void CalculateAmendMovePoint(Vector newForward)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		CacheVector.FromUeVector(newForward);
		CacheVector.MultiplyEqual((double)TsChangeMoveDistance);
		CacheVector.AdditionEqual(ActorComp.ActorLocationProxy);
		MoveCharacterPoint item = new MoveCharacterPoint
		{
			Index = 0,
			Position = CacheVector,
			MoveState = (EPatrolMoveState)TsMoveState
		};
		List<MoveCharacterPoint> list = new List<MoveCharacterPoint> { item };
		MoveCharacterConfig config = new MoveCharacterConfig
		{
			Points = OneOf<MoveCharacterPoint, IList<MoveCharacterPoint>>.op_Implicit((IList<MoveCharacterPoint>)list),
			Navigation = true,
			IsFly = PatrolConfig.ContainZ,
			DebugMode = TsDebugMode,
			Loop = false,
			Callback = HandleMoveEnd,
			ReturnFalseWhenNavigationFailed = false
		};
		MoveComp.MoveAlongPath(config, "TsTaskNpcPatrol.CalculateAmendMovePoint");
		ChangeMoveTimeInternal = TsChangeMoveTime;
	}

	private bool GetObstacleLocation()
	{
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		CacheVector.FromUeVector(ActorComp.ActorForwardProxy);
		CacheVector.MultiplyEqual((double)TraceElement.HalfSizeX);
		CacheVector.AdditionEqual(ActorComp.ActorLocationProxy);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)TraceElement, (IVector)(object)CacheVector);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)TraceElement, (IVector)(object)CacheVector);
		TraceElementCommon.Instance.SetBoxOrientation(TraceElement, (IRotator)(object)ActorComp.ActorRotationProxy);
		bool flag = TraceElementCommon.Instance.BoxTrace(TraceElement, "TsTaskNpcPatrol_GetObstacleLocation");
		UKuroHitResult hitResult = ((UTraceBaseElement)TraceElement).HitResult;
		if (!flag || !hitResult.bBlockingHit)
		{
			return false;
		}
		TraceElementCommon.Instance.GetImpactPoint(hitResult, 0, (IVector)(object)CacheVector);
		if (IsDebugEntity && AiPatrolController.OpenNpcPatrolDebugMode)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("Id", EntityConfigId);
			buffer[1] = ("Actor", hitResult.Actors.Get(0).GetName());
			buffer[2] = ("NowLocation", ActorComp.ActorLocationProxy);
			buffer[3] = ("HitLocation", CacheVector);
			instance.Info((ELogModule)33, (ELogAuthor)43, "NPC巡逻，碰撞到实体", (ReadOnlySpan<(string, object)>)buffer);
		}
		return true;
	}

	private bool CheckMoveEnd(PatrolPoint curPoint)
	{
		bool result = false;
		if (ChangeMoveTimeInternal > 0f)
		{
			ChangeMoveTimeInternal = 0f;
			MoveToPatrolPoint();
		}
		else
		{
			result = PatrolLogic.CheckPatrolEnd();
			if (TsMoveOnePath && curPoint.IsMain && !curPoint.IsIgnorePoint && curPoint.Actions != null)
			{
				LevelGeneralController.Instance.ExecuteActionsNew(curPoint.Actions, EntityContext.Create(((ObjectBase)Entity).Id));
			}
		}
		return result;
	}

	private void PatrolError()
	{
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		IsPause = true;
		if (AiPatrolController.OpenNpcPatrolDebugMode)
		{
			Vector actorLocationProxy = ActorComp.ActorLocationProxy;
			Vector actorLocationProxy2 = Global.BaseCharacter.CharacterActorComponent.ActorLocationProxy;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray7<(string, object)> buffer = default;
			buffer[0] = ("Id", EntityConfigId);
			buffer[1] = ("EntityActive", Entity.Active);
			buffer[2] = ("HasMove", MoveComp.HasMoveInput);
			buffer[3] = ("TickInterval", Entity.GetTickInterval());
			buffer[4] = ("HasModelBuffer", AnimComp.HasModelBuffer());
			buffer[5] = ("WasRecentlyRenderedOnScreen", ActorComp.Owner.WasRecentlyRenderedOnScreen(0.2f));
			buffer[6] = ("CustomTimeDilation", ActorComp.Owner.CustomTimeDilation);
			instance.Warn((ELogModule)97, (ELogAuthor)43, "NPC巡逻，触发异常停止", (ReadOnlySpan<(string, object)>)buffer);
			Vector point = PatrolLogic.PatrolPoint.Point;
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
			buffer2[0] = ("PlayerDist", Math.Ceiling(Vector.Dist2D(actorLocationProxy, actorLocationProxy2)));
			buffer2[1] = ("PatrolDist", Math.Ceiling(Vector.Dist2D(actorLocationProxy, point)));
			buffer2[2] = ("PatrolIndex", PatrolLogic.PatrolIndex);
			buffer2[3] = ("NowLocation", actorLocationProxy);
			buffer2[4] = ("ToLocation", point);
			instance2.Warn((ELogModule)97, (ELogAuthor)43, "NPC巡逻，巡逻信息", (ReadOnlySpan<(string, object)>)buffer2);
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray10<(string, object)> buffer3 = default;
			buffer3[0] = ("SimpleMove", TsUseSimpleMove);
			buffer3[1] = ("MoveState", StateComp?.MoveState);
			buffer3[2] = ("MovementMode", MoveComp.CharacterMovement.MovementMode);
			buffer3[3] = ("MoveSpeed", MoveComp.Speed);
			buffer3[4] = ("MaxSpeed", MoveComp.CharacterMovement.MaxWalkSpeed);
			buffer3[5] = ("MoveInput", ((APawn)ActorComp.Actor).K2_GetMovementInputVector());
			buffer3[6] = ("InputDirect", ActorComp.InputDirectProxy);
			buffer3[7] = ("InputFacing", ActorComp.InputFacingProxy);
			buffer3[8] = ("ActorForward", ActorComp.ActorForwardProxy);
			buffer3[9] = ("Velocity", ActorComp.Owner.D_GetVelocity());
			instance3.Warn((ELogModule)97, (ELogAuthor)43, "NPC巡逻，角色输入信息", (ReadOnlySpan<(string, object)>)buffer3);
			UAnimInstance? mainAnimInstance = AnimComp.MainAnimInstance;
			UKuroAnimInstance val = (UKuroAnimInstance)(object)((mainAnimInstance is UKuroAnimInstance) ? mainAnimInstance : null);
			Log.Instance.Warn((ELogModule)97, (ELogAuthor)43, "NPC巡逻，角色ABP动画详细信息", new ReadOnlySpan<(string, object)>(("Anims", (object)val.GetDebugAnimNodeString())));
		}
		ActorComp.CreatureData.RequestPosAbnormal();
		ActorComp.ClearInput();
		AnimComp.StopModelBuffer();
		MoveComp.StopMove(isStop: true, "TsTaskNpcPatrol.PatrolError");
		MoveComp.IsSpecialMove = false;
		MoveComp.HasMoveInput = false;
	}

	protected override void OnAbort()
	{
		PatrolLogic?.PatrolFinish();
	}

	protected override void OnClear()
	{
		if (!(((UBTTask_BlueprintBase)this).AIOwner is TsAiController))
		{
			return;
		}
		if (AiPatrolController.OpenNpcPatrolDebugMode)
		{
			Log.Instance.Info((ELogModule)97, (ELogAuthor)43, "NPC退出巡逻", new ReadOnlySpan<(string, object)>(("Id", (object)EntityConfigId)));
		}
		if (MoveComp != null)
		{
			if (TsMoveOnePath)
			{
				MoveComp.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
			}
			MoveComp.IsSpecialMove = false;
			MoveComp.HasMoveInput = false;
		}
		if (IsDebugEntity && AiPatrolController.OpenNpcPatrolDebugMode)
		{
			EventSystem.Instance.RemoveWithTarget(Entity, EEventName.CharOnUnifiedMoveStateChanged, ChangeStateHandle);
		}
		Entity = null;
		ActorComp = null;
		DebugComp = null;
		MoveComp = null;
		StateComp = null;
		AnimComp = null;
		AiComp = null;
		PatrolLogic = null;
		PatrolConfig = null;
		CurTime = 0f;
		IsPause = false;
		ForceExit = false;
		IsInit = false;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/TsTaskNpcPatrol.TsTaskNpcPatrol_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskNpcPatrol()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskNpcPatrol(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskNpcPatrol(nint NativeObjectPtr)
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
