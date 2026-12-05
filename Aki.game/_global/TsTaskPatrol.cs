using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.LevelGamePlay;
using Google.Protobuf;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskPatrol.TsTaskPatrol_C")]
public class TsTaskPatrol : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private Entity? Entity;

	private CharacterActorComponent? ActorComp;

	private BaseMoveComponent? MoveComp;

	private BaseUnifiedStateComponent? StateComp;

	private AiPatrolController? PatrolLogic;

	private AiPatrolConfig? PatrolConfig;

	private bool IsInitTsVariables;

	private int TsMoveState;

	private bool TsMoveOnePath;

	private bool TsUseLastMoveIndex;

	private bool TsOpenDebugNode;

	private int TsMoveHandleId;

	private Action<ELevelEventState>? HandleMoveEnd;

	private bool PatrolStopPending;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskPatrol.TsTaskPatrol_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_MoveState;

	private static int __PropertyOffset_MoveOnePath;

	private static int __PropertyOffset_UseSimpleMove;

	private static int __PropertyOffset_UseActorForward;

	private static int __PropertyOffset_UseLastMoveIndex;

	private static int __PropertyOffset_OpenDebugNode;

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
	public unsafe bool UseActorForward
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseActorForward);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseActorForward) = value;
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
	public unsafe bool OpenDebugNode
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OpenDebugNode);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OpenDebugNode) = value;
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsMoveState = MoveState;
			TsMoveOnePath = MoveOnePath;
			TsUseLastMoveIndex = UseLastMoveIndex;
			TsOpenDebugNode = OpenDebugNode;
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
		if (((object)this).GetType() == typeof(TsTaskPatrol) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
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
		PatrolLogic = aiController.AiPatrol;
		PatrolConfig = PatrolLogic.GetConfig();
		if (PatrolConfig == null)
		{
			Finish(bSuccess: false);
			return;
		}
		Entity = ((EntityComponent)aiController.CharAiDesignComp).Entity;
		MoveComp = Entity.GetComponent<BaseMoveComponent>();
		StateComp = Entity.GetComponent<BaseUnifiedStateComponent>();
		ActorComp = aiController.CharActorComp;
		if (PatrolConfig.ContainZ)
		{
			aiController.CharActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)5,
				Context = "[TsTaskPatrol.ReceiveExecuteAI]"
			});
		}
		if (HandleMoveEnd == null)
		{
			HandleMoveEnd = ExecuteMoveEnd;
		}
		InitPatrolInfo();
		if (PatrolLogic?.PatrolPoint == null)
		{
			Finish(bSuccess: false);
			return;
		}
		EntityPatrolStartRequest val2 = EntityPatrolStartRequest.Create();
		val2.EntityId = MathUtils.Instance.NumberToLong(aiController.CharActorComp.CreatureData.GetCreatureDataId());
		val2.Dir = PatrolLogic.StartWithInversePath != true;
		PatrolStopPending = true;
		Net.Instance.Call((ERequestMessageId)26715, (IMessage)(object)val2, (Action<IMessage, CallbackStatus>)((IMessage? _, CallbackStatus? _) =>
		{
		}), 0);
		MoveToPatrolPoint();
		if (aiController.AiPatrol.StartWithInversePath.HasValue)
		{
			aiController.AiPatrol.StartWithInversePath = null;
		}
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
		PatrolLogic.GeneratePatrol(initSubPoints: true);
		PatrolLogic.StartPatrol(TsUseLastMoveIndex, CallOutside);
		PatrolLogic.ResetBaseInfoByMainPoint(MoveComp, StateComp, TsMoveState);
	}

	private void MoveToPatrolPoint()
	{
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		PatrolPoint curPoint = PatrolLogic?.PatrolPoint;
		if (curPoint == null)
		{
			return;
		}
		List<MoveCharacterPoint> list = new List<MoveCharacterPoint>();
		int num = 0;
		for (int i = 0; i < PatrolLogic.AllPatrolPoints.Count; i++)
		{
			PatrolPoint patrolPoint = PatrolLogic.AllPatrolPoints[i];
			int currentIndex = i;
			MoveCharacterPoint moveCharacterPoint = new MoveCharacterPoint
			{
				Index = (patrolPoint.IsMain ? num : (-1)),
				Position = patrolPoint.Point,
				MoveState = (EPatrolMoveState)patrolPoint.MoveState,
				MoveSpeed = patrolPoint.MoveSpeed,
				Actions = patrolPoint.Actions,
				Callback = () =>
				{
					PatrolLogic.SetPatrolIndex(currentIndex);
					if (curPoint.IsMain)
					{
						CallOutside();
					}
				}
			};
			if (patrolPoint.IsMain)
			{
				num++;
			}
			if (moveCharacterPoint.Actions == null)
			{
				moveCharacterPoint.Actions = new List<ActionInfo>();
			}
			list.Add(moveCharacterPoint);
		}
		MoveCharacterConfig config = new MoveCharacterConfig
		{
			Points = OneOf<MoveCharacterPoint, IList<MoveCharacterPoint>>.op_Implicit((IList<MoveCharacterPoint>)list),
			Navigation = PatrolConfig.IsNavigation,
			IsFly = PatrolConfig.ContainZ,
			DebugMode = TsOpenDebugNode,
			Loop = PatrolConfig.Loop,
			CircleMove = PatrolConfig.CirclePatrol,
			StartWithInversePath = PatrolLogic.StartWithInversePath,
			Distance = PatrolConfig.EndDistance,
			TurnSpeed = PatrolConfig.TurnSpeed,
			Callback = (ELevelEventState result) =>
			{
				if (result == ELevelEventState.Success)
				{
					PatrolFinish();
				}
				Finish(bSuccess: true);
			},
			UsePreviousIndex = UseLastMoveIndex,
			UseNearestPoint = UseLastMoveIndex,
			ReturnFalseWhenNavigationFailed = false
		};
		TsMoveHandleId = MoveComp.MoveAlongPath(config, "TsTaskPatrol.MoveToPatrolPoint");
	}

	private void ExecuteMoveEnd(ELevelEventState result)
	{
		if (result == ELevelEventState.Success)
		{
			if (PatrolLogic?.PatrolPoint == null)
			{
				return;
			}
			PatrolPoint patrolPoint = PatrolLogic.PatrolPoint;
			if (CheckMoveEnd(patrolPoint))
			{
				PatrolFinish();
				Finish(bSuccess: true);
			}
			else
			{
				if (patrolPoint == PatrolLogic.PatrolPoint)
				{
					return;
				}
				patrolPoint = PatrolLogic.PatrolPoint;
				if (patrolPoint == null)
				{
					Finish(bSuccess: true);
					return;
				}
				if (patrolPoint.IsMain)
				{
					CallOutside();
					PatrolLogic.ResetBaseInfoByMainPoint(MoveComp, StateComp, TsMoveState);
				}
				MoveToPatrolPoint();
			}
		}
		else
		{
			Finish(bSuccess: false);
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
		if (((object)this).GetType() == typeof(TsTaskPatrol) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
	}

	private bool CheckMoveEnd(PatrolPoint curPoint)
	{
		bool result = PatrolLogic.CheckPatrolEnd();
		if (curPoint.IsMain)
		{
			if (TsMoveOnePath && !curPoint.IsIgnorePoint)
			{
				result = true;
			}
			if (curPoint.Actions != null)
			{
				LevelGeneralController.Instance.ExecuteActionsNew(curPoint.Actions, EntityContext.Create(((ObjectBase)Entity).Id));
			}
		}
		return result;
	}

	private void PatrolFinish()
	{
		CallOutside();
		PatrolLogic?.PatrolFinish();
	}

	protected override void OnAbort()
	{
		PatrolFinish();
		MoveComp?.StopMoveByHandleId(TsMoveHandleId, "TsTaskPatrol.OnAbort");
	}

	protected override void OnClear()
	{
		if (!(((UBTTask_BlueprintBase)this).AIOwner is TsAiController))
		{
			return;
		}
		if (PatrolStopPending)
		{
			PatrolStopPending = false;
			if (Entity != null && ActorComp != null && EntitySystem.Instance.Get(((ObjectBase)Entity).Id) != null)
			{
				EntityPatrolStopRequest val = EntityPatrolStopRequest.Create();
				val.EntityId = MathUtils.Instance.NumberToLong(ActorComp.CreatureData.GetCreatureDataId());
				Net.Instance.Call((ERequestMessageId)24266, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? _, CallbackStatus? _) =>
				{
				}), 0);
			}
		}
		if (MoveComp != null)
		{
			if (TsMoveOnePath)
			{
				MoveComp.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
			}
			MoveComp.IsSpecialMove = false;
		}
		Entity = null;
		ActorComp = null;
		MoveComp = null;
		StateComp = null;
		PatrolLogic = null;
		PatrolConfig = null;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskPatrol.TsTaskPatrol_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskPatrol()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskPatrol(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskPatrol(nint NativeObjectPtr)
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
