using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.LevelGamePlay;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/TsTaskNpcMoveToVehicle.TsTaskNpcMoveToVehicle_C")]
public class TsTaskNpcMoveToVehicle : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const float DEBUG_BOX_HALF_HEIGHT = 100f;

	private const float DEBUG_DRAW_DURATION = 15f;

	private const float DEBUG_DRAW_THICKNESS = 3f;

	private const float DEBUG_PATH_ARROW_SIZE = 80f;

	private const float DEBUG_WAYPOINT_RADIUS = 40f;

	private const int DEBUG_WAYPOINT_SEGMENTS = 12;

	private static readonly FLinearColor ObstacleBoxColor = new FLinearColor(1f, 0f, 0f, 1f);

	private static readonly FLinearColor WaypointBoxColor = new FLinearColor(1f, 1f, 0f, 1f);

	private static readonly FLinearColor WaypointColor = new FLinearColor(0f, 1f, 0f, 1f);

	private static readonly FLinearColor StartColor = new FLinearColor(1f, 0f, 1f, 1f);

	private static readonly FLinearColor PathArrowColor = new FLinearColor(0f, 1f, 1f, 1f);

	private bool IsInitTsVariables;

	private int TsMoveState;

	private float TsEndDistance;

	private readonly List<Vector> TargetPath = new List<Vector>();

	private BaseMoveComponent? MoveComp;

	private int MoveHandleId;

	private int NpcEntityId;

	private int VehicleEntityId;

	private readonly VehicleEnterBoxDebugGeometry DebugBoxGeometry = new VehicleEnterBoxDebugGeometry();

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/TsTaskNpcMoveToVehicle.TsTaskNpcMoveToVehicle_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_MoveState;

	private static int __PropertyOffset_EndDistance;

	private static int __PropertyOffset_EnableDebugDraw;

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
	public unsafe float EndDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndDistance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnableDebugDraw
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDebugDraw);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDebugDraw) = value;
		}
	}

	private void OnMoveEnd(ELevelEventState result)
	{
		if (result == ELevelEventState.Success)
		{
			Finish(bSuccess: true);
			return;
		}
		LogMoveFailed(result);
		Finish(bSuccess: false);
	}

	private void LogMoveFailed(ELevelEventState result)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("NpcEntityId", NpcEntityId);
		buffer[1] = ("VehicleEntityId", VehicleEntityId);
		buffer[2] = ("Result", result);
		instance.Error((ELogModule)243, (ELogAuthor)104, "[TsTaskNpcMoveToVehicle] 失败:移动到载具上车点失败(路径中断/不可达)", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void DrawDebugWaypoints(Vector start)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)this, start.ToUeVector(false), 40f, 12, (Nullable)StartColor, 15f, 3f);
		foreach (Vector item in TargetPath)
		{
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)this, item.ToUeVector(false), 40f, 12, (Nullable)WaypointColor, 15f, 3f);
		}
	}

	private void DrawDebugEnterBoxes()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		VehicleEnterBoxDebugGeometry debugBoxGeometry = DebugBoxGeometry;
		if (NpcVehicleRiderController.Instance.GetVehicleEnterBoxDebugGeometry(NpcEntityId, VehicleEntityId, debugBoxGeometry))
		{
			FVectorDouble val = debugBoxGeometry.Center.ToUeVector(false);
			FRotator val2 = debugBoxGeometry.Rotation.ToUeRotator();
			UKismetSystemLibrary.D_DrawDebugBox((UObject)(object)this, val, new FVectorDouble((double)debugBoxGeometry.ObstacleHalfLength, (double)debugBoxGeometry.ObstacleHalfWidth, 100.0), ObstacleBoxColor, val2, 15f, 3f);
			UKismetSystemLibrary.D_DrawDebugBox((UObject)(object)this, val, new FVectorDouble((double)debugBoxGeometry.WaypointHalfLength, debugBoxGeometry.WaypointHalfWidth, 100.0), WaypointBoxColor, val2, 15f, 3f);
		}
	}

	private void DrawDebugPath(Vector start)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (TargetPath.Count == 0)
		{
			return;
		}
		Vector val = start;
		foreach (Vector item in TargetPath)
		{
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)this, val.ToUeVector(false), item.ToUeVector(false), 80f, PathArrowColor, 15f, 3f);
			val = item;
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsMoveState = MoveState;
			TsEndDistance = EndDistance;
			TargetPath.Clear();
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
		if (((object)this).GetType() == typeof(TsTaskNpcMoveToVehicle) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		if (!(ownerController is TsAiController))
		{
			Finish(bSuccess: false);
			return;
		}
		AiController aiController = ((TsAiController)(object)ownerController).AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)104, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			Finish(bSuccess: false);
			return;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		if (charActorComp == null)
		{
			Finish(bSuccess: false);
			return;
		}
		Entity entity = ((EntityComponent)charActorComp).Entity;
		NpcEntityId = ((ObjectBase)entity).Id;
		int? ridingVehicle = NpcVehicleRiderController.Instance.GetRidingVehicle(NpcEntityId);
		if (!ridingVehicle.HasValue)
		{
			Log.Instance.Error((ELogModule)243, (ELogAuthor)104, "[TsTaskNpcMoveToVehicle] 失败:NPC未绑定任何载具", new ReadOnlySpan<(string, object)>(("NpcEntityId", (object)NpcEntityId)));
			Finish(bSuccess: false);
			return;
		}
		VehicleEntityId = ridingVehicle.Value;
		Entity val2 = EntitySystem.Instance.Get(ridingVehicle.Value);
		if (val2 == null || !val2.Active)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("NpcEntityId", NpcEntityId);
			buffer[1] = ("VehicleEntityId", ridingVehicle);
			instance2.Error((ELogModule)243, (ELogAuthor)104, "[TsTaskNpcMoveToVehicle] 失败:载具实体失效", (ReadOnlySpan<(string, object)>)buffer);
			NpcVehicleRiderController.Instance.NotifyRideEntityInvalid(VehicleEntityId);
			Finish(bSuccess: false);
			return;
		}
		if (!NpcVehicleRiderController.Instance.GetVehicleEnterPath(NpcEntityId, ridingVehicle.Value, TargetPath))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("NpcEntityId", NpcEntityId);
			buffer2[1] = ("VehicleEntityId", ridingVehicle);
			instance3.Error((ELogModule)243, (ELogAuthor)104, "[TsTaskNpcMoveToVehicle] 失败:载具上车点不可达", (ReadOnlySpan<(string, object)>)buffer2);
			NpcVehicleRiderController.Instance.ReleaseVehicle(NpcEntityId);
			Finish(bSuccess: false);
			return;
		}
		MoveComp = entity.GetComponent<BaseMoveComponent>();
		if (MoveComp == null)
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "NPC缺少移动组件", new ReadOnlySpan<(string, object)>(("NpcEntityId", (object)NpcEntityId)));
			NpcVehicleRiderController.Instance.ReleaseVehicle(NpcEntityId);
			Finish(bSuccess: false);
			return;
		}
		List<MoveCharacterPoint> list = new List<MoveCharacterPoint>();
		for (int i = 0; i < TargetPath.Count; i++)
		{
			list.Add(new MoveCharacterPoint
			{
				Index = i,
				Position = TargetPath[i],
				MoveState = (EPatrolMoveState)TsMoveState
			});
		}
		if (EnableDebugDraw)
		{
			Vector val3 = entity.GetComponent<BaseActorComponent>()?.ActorLocationProxy;
			if (val3 != null)
			{
				DrawDebugEnterBoxes();
				DrawDebugWaypoints(val3);
				DrawDebugPath(val3);
			}
		}
		MoveCharacterConfig config = new MoveCharacterConfig
		{
			Points = OneOf<MoveCharacterPoint, IList<MoveCharacterPoint>>.op_Implicit((IList<MoveCharacterPoint>)list),
			Navigation = true,
			IsFly = false,
			DebugMode = false,
			Loop = false,
			Callback = OnMoveEnd,
			ReturnFalseWhenNavigationFailed = true,
			Distance = TsEndDistance,
			EnablePlayerAccurateMoveToTarget = true
		};
		MoveHandleId = MoveComp.MoveAlongPath(config, "TsTaskNpcMoveToVehicle.ReceiveExecuteAI");
		Log instance4 = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer3 = default;
		buffer3[0] = ("NpcEntityId", NpcEntityId);
		buffer3[1] = ("VehicleEntityId", ridingVehicle);
		buffer3[2] = ("PathPointCount", list.Count);
		buffer3[3] = ("MoveState", TsMoveState);
		buffer3[4] = ("EndDistance", TsEndDistance);
		instance4.Info((ELogModule)243, (ELogAuthor)104, "[TsTaskNpcMoveToVehicle] 开始移动到载具上车点", (ReadOnlySpan<(string, object)>)buffer3);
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
		if (((object)this).GetType() == typeof(TsTaskNpcMoveToVehicle) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		if (!(ownerController is TsAiController))
		{
			Finish(bSuccess: false);
			return;
		}
		Entity val = EntitySystem.Instance.Get(NpcEntityId);
		if (val == null || !val.Active)
		{
			Log.Instance.Error((ELogModule)243, (ELogAuthor)104, "[TsTaskNpcMoveToVehicle] 失败:NPC实体失效", new ReadOnlySpan<(string, object)>(("NpcEntityId", (object)NpcEntityId)));
			NpcVehicleRiderController.Instance.ReleaseVehicle(NpcEntityId);
			Finish(bSuccess: false);
			return;
		}
		Entity val2 = EntitySystem.Instance.Get(VehicleEntityId);
		if (val2 == null || !val2.Active)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("NpcEntityId", NpcEntityId);
			buffer[1] = ("VehicleEntityId", VehicleEntityId);
			instance.Error((ELogModule)243, (ELogAuthor)104, "[TsTaskNpcMoveToVehicle] 失败:载具实体失效", (ReadOnlySpan<(string, object)>)buffer);
			NpcVehicleRiderController.Instance.NotifyRideEntityInvalid(VehicleEntityId);
			Finish(bSuccess: false);
		}
	}

	protected override void OnClear()
	{
		if (MoveComp != null)
		{
			MoveComp.StopMoveByHandleId(MoveHandleId, "TsTaskNpcMoveToVehicle.OnClear");
			MoveComp = null;
		}
	}

	protected override void OnAbort()
	{
		if (MoveComp != null)
		{
			MoveComp.StopMoveByHandleId(MoveHandleId, "TsTaskNpcMoveToVehicle.OnAbort");
			MoveComp = null;
		}
		if (NpcVehicleRiderController.Instance.GetRidingVehicle(NpcEntityId).HasValue)
		{
			NpcVehicleRiderController.Instance.ReleaseVehicle(NpcEntityId);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/TsTaskNpcMoveToVehicle.TsTaskNpcMoveToVehicle_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskNpcMoveToVehicle()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskNpcMoveToVehicle(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskNpcMoveToVehicle(nint NativeObjectPtr)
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

	static TsTaskNpcMoveToVehicle()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
	}
}
