using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.Common;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/TsTaskVehicleMoveAlongRoute.TsTaskVehicleMoveAlongRoute_C")]
public class TsTaskVehicleMoveAlongRoute : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const int DEFAULT_MAX_EXECUTE_TIME = 300000;

	private const int DEFAULT_MOVE_STATE = 1;

	private bool IsInitTsVariables;

	private int TsMaxExecuteTime;

	private int VehicleEntityId;

	private int ServedNpcEntityId;

	private BaseMoveComponent? MoveComp;

	private int MoveHandleId;

	private double ExecuteTimeStamp;

	private bool Finished;

	private readonly Vector NearestSegmentVector = Vector.Create();

	private readonly Vector NearestToPointVector = Vector.Create();

	private readonly Vector NearestCrossVector = Vector.Create();

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/TsTaskVehicleMoveAlongRoute.TsTaskVehicleMoveAlongRoute_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_MaxExecuteTime;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int MaxExecuteTime
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxExecuteTime);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxExecuteTime) = value;
		}
	}

	private void OnMoveEnd(ELevelEventState result)
	{
		ConcludeAtEndpoint();
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsMaxExecuteTime = MaxExecuteTime;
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
		if (((object)this).GetType() == typeof(TsTaskVehicleMoveAlongRoute) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		ResetRuntimeState();
		if (!(ownerController is TsAiController))
		{
			FailExecute();
			return;
		}
		AiController aiController = ((TsAiController)(object)ownerController).AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)104, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			FailExecute();
			return;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		if (charActorComp == null)
		{
			FailExecute();
			return;
		}
		VehicleEntityId = ((ObjectBase)((EntityComponent)charActorComp).Entity).Id;
		int? availableRouteNpc = NpcVehicleRiderController.Instance.GetAvailableRouteNpc(VehicleEntityId);
		if (!availableRouteNpc.HasValue)
		{
			Log.Instance.Error((ELogModule)243, (ELogAuthor)104, "[TsTaskVehicleMoveAlongRoute] 失败:无可用移动目标乘客", new ReadOnlySpan<(string, object)>(("VehicleEntityId", (object)VehicleEntityId)));
			FailExecute();
			return;
		}
		int? npcTargetSplinePbDataId = NpcVehicleRiderController.Instance.GetNpcTargetSplinePbDataId(availableRouteNpc.Value);
		if (!npcTargetSplinePbDataId.HasValue || npcTargetSplinePbDataId <= 0)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("VehicleEntityId", VehicleEntityId);
			buffer[1] = ("NpcEntityId", availableRouteNpc);
			instance2.Error((ELogModule)243, (ELogAuthor)104, "[TsTaskVehicleMoveAlongRoute] 失败:乘客未登记有效样条", (ReadOnlySpan<(string, object)>)buffer);
			FailExecute();
			return;
		}
		int? num = NpcVehicleRiderController.Instance.ActivateNpcRouteBySpline(VehicleEntityId, npcTargetSplinePbDataId.Value);
		if (!num.HasValue)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("VehicleEntityId", VehicleEntityId);
			buffer2[1] = ("SplinePbDataId", npcTargetSplinePbDataId);
			instance3.Error((ELogModule)243, (ELogAuthor)104, "[TsTaskVehicleMoveAlongRoute] 失败:激活样条路线失败", (ReadOnlySpan<(string, object)>)buffer2);
			FailExecute();
			return;
		}
		ServedNpcEntityId = num.Value;
		MoveComp = ((EntityComponent)charActorComp).Entity.GetComponent<BaseMoveComponent>();
		if (MoveComp == null)
		{
			Log.Instance.Error((ELogModule)243, (ELogAuthor)104, "[TsTaskVehicleMoveAlongRoute] 失败:载具缺少移动组件", new ReadOnlySpan<(string, object)>(("VehicleEntityId", (object)VehicleEntityId)));
			FailExecute(releaseServedNpc: true);
			return;
		}
		ExecuteTimeStamp = Time.Instance.WorldTime;
		if (!StartMoveAlongRoute(npcTargetSplinePbDataId.Value, charActorComp.CreatureData.GetPbDataId()))
		{
			FailExecute(releaseServedNpc: true);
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
		if (((object)this).GetType() == typeof(TsTaskVehicleMoveAlongRoute) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		if (Finished)
		{
			return;
		}
		if (!(ownerController is TsAiController))
		{
			FailExecute();
			return;
		}
		Entity val = EntitySystem.Instance.Get(ServedNpcEntityId);
		if (val == null || !val.Active)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("VehicleEntityId", VehicleEntityId);
			buffer[1] = ("ServedNpcEntityId", ServedNpcEntityId);
			instance.Error((ELogModule)243, (ELogAuthor)104, "[TsTaskVehicleMoveAlongRoute] 失败:被服务NPC实体失效", (ReadOnlySpan<(string, object)>)buffer);
			NpcVehicleRiderController.Instance.ReleaseVehicle(ServedNpcEntityId);
			FailExecute();
		}
		else if (Time.Instance.WorldTime > ExecuteTimeStamp + (double)TsMaxExecuteTime)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("VehicleEntityId", VehicleEntityId);
			buffer2[1] = ("ServedNpcEntityId", ServedNpcEntityId);
			instance2.Warn((ELogModule)243, (ELogAuthor)104, "[TsTaskVehicleMoveAlongRoute] 样条移动超时, 按到达终点收尾", (ReadOnlySpan<(string, object)>)buffer2);
			ConcludeAtEndpoint();
		}
	}

	private void ConcludeAtEndpoint()
	{
		if (!Finished)
		{
			Finished = true;
			Finish(ApplyEndpointState());
		}
	}

	private void ResetRuntimeState()
	{
		VehicleEntityId = 0;
		ServedNpcEntityId = 0;
		MoveComp = null;
		MoveHandleId = 0;
		ExecuteTimeStamp = 0.0;
		Finished = false;
	}

	private void FailExecute(bool releaseServedNpc = false)
	{
		if (!Finished)
		{
			if (releaseServedNpc && ServedNpcEntityId != 0)
			{
				NpcVehicleRiderController.Instance.ReleaseVehicle(ServedNpcEntityId);
			}
			Finished = true;
			Finish(bSuccess: false);
		}
	}

	private bool StartMoveAlongRoute(int splinePbDataId, int vehiclePbDataId)
	{
		if (MoveComp == null)
		{
			return false;
		}
		MoveCharacterConfig moveCharacterConfig = CreateMoveConfig(splinePbDataId, vehiclePbDataId);
		if (moveCharacterConfig == null)
		{
			return false;
		}
		MoveHandleId = MoveComp.MoveAlongPath(moveCharacterConfig, "TsTaskVehicleMoveAlongRoute.StartMoveAlongRoute");
		return true;
	}

	private MoveCharacterConfig? CreateMoveConfig(int splinePbDataId, int vehiclePbDataId)
	{
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		GameSplineComponent gameSplineComponent = new GameSplineComponent(splinePbDataId);
		if (!gameSplineComponent.InitializeWithSubPoints(vehiclePbDataId))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("VehicleEntityId", VehicleEntityId);
			buffer[1] = ("SplinePbDataId", splinePbDataId);
			instance.Error((ELogModule)243, (ELogAuthor)104, "[TsTaskVehicleMoveAlongRoute] 失败:NPC移动组件初始化样条失败", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		if (gameSplineComponent.PathPoint.Count < 2)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("VehicleEntityId", VehicleEntityId);
			buffer2[1] = ("SplinePbDataId", splinePbDataId);
			instance2.Error((ELogModule)243, (ELogAuthor)104, "[TsTaskVehicleMoveAlongRoute] 失败:NPC移动组件样条点数量不足", (ReadOnlySpan<(string, object)>)buffer2);
			return null;
		}
		List<MoveCharacterPoint> list = new List<MoveCharacterPoint>();
		int num = 0;
		foreach (PatrolPoint item2 in gameSplineComponent.PathPoint)
		{
			MoveCharacterPoint item = new MoveCharacterPoint
			{
				Index = (item2.IsMain ? num : (-1)),
				Position = item2.Point,
				MoveState = (EPatrolMoveState)item2.MoveState
			};
			if (item2.IsMain)
			{
				num++;
			}
			list.Add(item);
		}
		CharacterActorComponent characterActorComponent = MoveComp?.ActorComp;
		int num2 = ((characterActorComponent != null) ? FindNearestNextPointIndex(list, characterActorComponent.ActorLocationProxy, characterActorComponent.ActorForwardProxy) : 0);
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer3 = default;
		buffer3[0] = ("VehicleEntityId", VehicleEntityId);
		buffer3[1] = ("SplinePbDataId", splinePbDataId);
		buffer3[2] = ("移动点数量", list.Count);
		buffer3[3] = ("主锚点数量", num);
		buffer3[4] = ("起始点Index", num2);
		buffer3[5] = ("载具位置", characterActorComponent?.ActorLocationProxy);
		instance3.Info((ELogModule)243, (ELogAuthor)104, "[TsTaskVehicleMoveAlongRoute] 创建移动配置完成", (ReadOnlySpan<(string, object)>)buffer3);
		return new MoveCharacterConfig
		{
			Points = OneOf<MoveCharacterPoint, IList<MoveCharacterPoint>>.op_Implicit((IList<MoveCharacterPoint>)list),
			Navigation = true,
			StrictNavigation = true,
			IsFly = false,
			DebugMode = true,
			Loop = false,
			CircleMove = false,
			UsePreviousIndex = false,
			UseNearestPoint = true,
			StartIndex = num2,
			TurnSpeed = 0f,
			ReturnFalseWhenNavigationFailed = true,
			ReturnTimeoutFailed = 300000f,
			Callback = OnMoveEnd
		};
	}

	private int FindNearestNextPointIndex(List<MoveCharacterPoint> movePoints, Vector currentLocation, Vector forward)
	{
		int result = 0;
		double num = double.MaxValue;
		for (int i = 0; i < movePoints.Count - 1; i++)
		{
			Vector position = movePoints[i].Position;
			Vector position2 = movePoints[i + 1].Position;
			position2.Subtraction(position, NearestSegmentVector);
			double num2 = NearestSegmentVector.Size();
			if (num2 <= 0.0)
			{
				continue;
			}
			currentLocation.Subtraction(position2, NearestToPointVector);
			if (NearestSegmentVector.DotProduct(NearestToPointVector) > 0.0)
			{
				continue;
			}
			currentLocation.Subtraction(position, NearestToPointVector);
			if (!(NearestSegmentVector.DotProduct(NearestToPointVector) < 0.0) && !(NearestSegmentVector.DotProduct(forward) < 0.0))
			{
				NearestSegmentVector.CrossProduct(NearestToPointVector, NearestCrossVector);
				double num3 = NearestCrossVector.Size() / num2;
				if (num3 < num)
				{
					num = num3;
					result = i + 1;
				}
			}
		}
		return result;
	}

	private bool ApplyEndpointState()
	{
		Entity val = EntitySystem.Instance.Get(ServedNpcEntityId);
		if (val != null && val.Active)
		{
			NpcVehicleRiderController.Instance.SetNpcVehicleRideState(ServedNpcEntityId, ENpcVehicleRideState.WaitingToDismount);
			return true;
		}
		NpcVehicleRiderController.Instance.ReleaseVehicle(ServedNpcEntityId);
		return false;
	}

	protected override void OnAbort()
	{
		if (!Finished && ServedNpcEntityId != 0)
		{
			Finished = true;
			ApplyEndpointState();
		}
	}

	protected override void OnClear()
	{
		if (MoveComp != null)
		{
			MoveComp.StopMoveByHandleId(MoveHandleId, "TsTaskVehicleMoveAlongRoute.OnClear");
		}
		MoveComp = null;
		MoveHandleId = 0;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/TsTaskVehicleMoveAlongRoute.TsTaskVehicleMoveAlongRoute_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskVehicleMoveAlongRoute()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskVehicleMoveAlongRoute(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskVehicleMoveAlongRoute(nint NativeObjectPtr)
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
