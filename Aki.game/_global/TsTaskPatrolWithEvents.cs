using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.LevelAi.BehaviorTree;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskPatrolWithEvents.TsTaskPatrolWithEvents_C")]
public class TsTaskPatrolWithEvents : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private BasePerformComponent? PerformComp;

	private bool IsInitTsVariables;

	private bool TsStartWithNearestPoint;

	private int TsSplineId;

	private int TsRandomDistanceMin;

	private int TsRandomDistanceMax;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskPatrolWithEvents.TsTaskPatrolWithEvents_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_UseLastMoveIndex;

	private static int __PropertyOffset_StartWithNearestPoint;

	private static int __PropertyOffset_SplineId;

	private static int __PropertyOffset_Version;

	private static int __PropertyOffset_RandomDistanceMin;

	private static int __PropertyOffset_RandomDistanceMax;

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
	public unsafe bool StartWithNearestPoint
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartWithNearestPoint);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartWithNearestPoint) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int SplineId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SplineId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SplineId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int Version
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Version);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Version) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int RandomDistanceMin
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomDistanceMin);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomDistanceMin) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int RandomDistanceMax
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomDistanceMax);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomDistanceMax) = value;
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsStartWithNearestPoint = StartWithNearestPoint;
			TsSplineId = SplineId;
			TsRandomDistanceMin = RandomDistanceMin;
			TsRandomDistanceMax = RandomDistanceMax;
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
		if (((object)this).GetType() == typeof(TsTaskPatrolWithEvents) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		Entity entity = ((EntityComponent)aiController.CharAiDesignComp).Entity;
		PerformComp = entity.GetComponent<BasePerformComponent>();
		if (PerformComp == null)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		if (entity.GetComponent<CharacterPatrolComponent>() == null)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		switch (Version)
		{
		case 0:
			ExecuteWithVersion0(entity);
			break;
		case 1:
			ExecuteWithVersion1(entity);
			break;
		default:
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			break;
		}
	}

	protected override void OnAbort()
	{
		PerformComp?.PerformStopMove(EPerformMode.Ecology, new IStopMoveParams
		{
			SplineId = TsSplineId,
			Context = "PatrolWithEvents",
			Method = EStopMoveMethod.Pause
		});
	}

	protected override void OnClear()
	{
		if (((UBTTask_BlueprintBase)this).AIOwner is TsAiController)
		{
			PerformComp = null;
		}
	}

	protected void ExecuteWithVersion0(Entity entity)
	{
		CharacterPatrolComponent patrolComp = entity.GetComponent<CharacterPatrolComponent>();
		Action<int> onArrivePointHandle = (int pIndex) =>
		{
			BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)entity).Id, "PATROL_POINT_INDEX", pIndex);
		};
		Action<ELevelEventState> onPatrolEndHandle = (ELevelEventState result) =>
		{
			BlackboardController.Instance.SetStringValueByEntity(((ObjectBase)entity).Id, "PATROL_STATE", "PATROL_COMPLETE");
			Finish(result == ELevelEventState.Success);
		};
		Action<IList<ActionInfo>> onTriggerActionsHandle = (IList<ActionInfo> _) =>
		{
			int lastPointRawIndex = patrolComp.GetLastPointRawIndex();
			string patrolActionStateName = BehaviorTreeDefines.GetPatrolActionStateName(TsSplineId, lastPointRawIndex);
			BlackboardController.Instance.SetStringValueByEntity(((ObjectBase)entity).Id, "PATROL_STATE", patrolActionStateName);
		};
		IStartMoveParams param = new IStartMoveParams
		{
			SplineId = TsSplineId,
			Context = "PatrolWithEvents",
			DebugMode = false,
			StartMode = (TsStartWithNearestPoint ? EPatrolStartMode.NearestPoint : EPatrolStartMode.Default),
			RandomDistanceRange = ((TsRandomDistanceMin != 0 || TsRandomDistanceMax != 0) ? new List<double> { TsRandomDistanceMin, TsRandomDistanceMax } : null),
			ReturnFalseWhenNavigationFailed = false,
			OnArrivePointHandle = onArrivePointHandle,
			OnTriggerActionsHandle = onTriggerActionsHandle,
			OnPatrolEndHandle = onPatrolEndHandle
		};
		PerformComp.PerformStartMove(EPerformMode.Ecology, param);
	}

	protected void ExecuteWithVersion1(Entity entity)
	{
		if (!TryResumeSplineActions(entity))
		{
			CharacterPatrolComponent patrolComp = entity.GetComponent<CharacterPatrolComponent>();
			Action<int> onArrivePointHandle = (int pIndex) =>
			{
				BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)entity).Id, "PATROL_POINT_INDEX", pIndex);
			};
			Action<ELevelEventState> onPatrolEndHandle = (ELevelEventState result) =>
			{
				BlackboardController.Instance.SetStringValueByEntity(((ObjectBase)entity).Id, "PATROL_STATE", "PATROL_COMPLETE");
				Finish(result == ELevelEventState.Success);
			};
			Action<IList<ActionInfo>> onTriggerActionsHandle = (IList<ActionInfo> _) =>
			{
				//IL_0081: Unknown result type (might be due to invalid IL or missing references)
				int lastPointRawIndex = patrolComp.GetLastPointRawIndex();
				IList<ActionInfo> pointActions = patrolComp.GetPointActions(lastPointRawIndex);
				BlackboardController.Instance.SetStringValueByEntity(((ObjectBase)entity).Id, "PATROL_STATE", BehaviorTreeDefines.GetPatrolActionStateName(TsSplineId, lastPointRawIndex, noIndex: true));
				BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)entity).Id, "PATROL_ACTION_INDEX", 1);
				BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)entity).Id, "PATROL_ACTION_TYPE", CommonBtRuntimeHelper.Instance.GetCommonActionNodeId(pointActions[0].Name) ?? (-1));
			};
			Action<int> onBeforeExecute = (int _) =>
			{
				BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)entity).Id, "PATROL_ACTION_INDEX", 0);
			};
			IStartMoveParams param = new IStartMoveParams
			{
				SplineId = TsSplineId,
				Context = "PatrolWithEvents",
				DebugMode = false,
				StartMode = (TsStartWithNearestPoint ? EPatrolStartMode.NearestPoint : EPatrolStartMode.Default),
				ReturnFalseWhenNavigationFailed = false,
				OnArrivePointHandle = onArrivePointHandle,
				OnTriggerActionsHandle = onTriggerActionsHandle,
				OnPatrolEndHandle = onPatrolEndHandle
			};
			PerformComp.PerformStartMove(EPerformMode.Ecology, param, onBeforeExecute);
		}
	}

	protected bool TryResumeSplineActions(Entity entity)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		CharacterPatrolComponent component = entity.GetComponent<CharacterPatrolComponent>();
		if (!component.HasPatrolRecord(TsSplineId))
		{
			return false;
		}
		int lastPointRawIndex = component.GetLastPointRawIndex();
		int valueOrDefault = BlackboardController.Instance.GetIntValueByEntity(((ObjectBase)entity).Id, "PATROL_ACTION_INDEX").GetValueOrDefault();
		if (valueOrDefault == 0)
		{
			return false;
		}
		IList<ActionInfo> pointActions = component.GetPointActions(lastPointRawIndex);
		int num = pointActions?.Count ?? 0;
		if (valueOrDefault >= num)
		{
			return false;
		}
		BlackboardController.Instance.SetStringValueByEntity(((ObjectBase)entity).Id, "PATROL_STATE", BehaviorTreeDefines.GetPatrolActionStateName(TsSplineId, lastPointRawIndex, noIndex: true));
		BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)entity).Id, "PATROL_ACTION_INDEX", valueOrDefault + 1);
		BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)entity).Id, "PATROL_ACTION_TYPE", CommonBtRuntimeHelper.Instance.GetCommonActionNodeId(pointActions[valueOrDefault].Name) ?? (-1));
		return true;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskPatrolWithEvents.TsTaskPatrolWithEvents_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskPatrolWithEvents()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskPatrolWithEvents(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskPatrolWithEvents(nint NativeObjectPtr)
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
