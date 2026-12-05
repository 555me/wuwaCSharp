using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/TsTaskNpcDismountVehicle.TsTaskNpcDismountVehicle_C")]
public class TsTaskNpcDismountVehicle : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private bool IsInitTsVariables;

	private int TsMaxExecuteTime;

	private int NpcEntityId;

	private int VehicleEntityId;

	private bool IsDismounting;

	private double ExecuteTimeStamp;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/TsTaskNpcDismountVehicle.TsTaskNpcDismountVehicle_C";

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
		if (((object)this).GetType() == typeof(TsTaskNpcDismountVehicle) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		InitTsVariables();
		if (!(ownerController is TsAiController))
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		AiController aiController = ((TsAiController)(object)ownerController).AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)104, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		if (charActorComp == null)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		NpcEntityId = ((ObjectBase)((EntityComponent)charActorComp).Entity).Id;
		int? ridingVehicle = NpcVehicleRiderController.Instance.GetRidingVehicle(NpcEntityId);
		if (!ridingVehicle.HasValue)
		{
			Log.Instance.Error((ELogModule)243, (ELogAuthor)104, "[TsTaskNpcDismountVehicle] 失败:NPC未绑定任何载具", new ReadOnlySpan<(string, object)>(("NpcEntityId", (object)NpcEntityId)));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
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
			instance2.Error((ELogModule)243, (ELogAuthor)104, "[TsTaskNpcDismountVehicle] 失败:载具实体失效", (ReadOnlySpan<(string, object)>)buffer);
			((UBTTask_BlueprintBase)this).FinishExecute(false);
		}
		else
		{
			IsDismounting = false;
			ExecuteTimeStamp = Time.Instance.WorldTime;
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
		if (((object)this).GetType() == typeof(TsTaskNpcDismountVehicle) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
			Log.Instance.Error((ELogModule)243, (ELogAuthor)104, "[TsTaskNpcDismountVehicle] 失败:NPC实体失效", new ReadOnlySpan<(string, object)>(("NpcEntityId", (object)NpcEntityId)));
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
			instance.Error((ELogModule)243, (ELogAuthor)104, "[TsTaskNpcDismountVehicle] 失败:载具实体失效", (ReadOnlySpan<(string, object)>)buffer);
			NpcVehicleRiderController.Instance.NotifyRideEntityInvalid(VehicleEntityId);
			Finish(bSuccess: false);
		}
		else if (Time.Instance.WorldTime > ExecuteTimeStamp + (double)TsMaxExecuteTime)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("NpcEntityId", NpcEntityId);
			buffer2[1] = ("VehicleEntityId", VehicleEntityId);
			instance2.Error((ELogModule)243, (ELogAuthor)104, "[TsTaskNpcDismountVehicle] 失败:下车超时", (ReadOnlySpan<(string, object)>)buffer2);
			Finish(bSuccess: false);
		}
		else
		{
			if (IsDismounting)
			{
				return;
			}
			LeaveVehicleDirectionAndMontage? randomLeaveVehicleDirectionAndMontage = NpcVehicleRiderController.Instance.GetRandomLeaveVehicleDirectionAndMontage(NpcEntityId);
			string montagePath = randomLeaveVehicleDirectionAndMontage?.Montage ?? "";
			CommonNpcPerformComponent.EEnterVehicleDirection direction = randomLeaveVehicleDirectionAndMontage?.Direction ?? CommonNpcPerformComponent.EEnterVehicleDirection.Left;
			IsDismounting = true;
			NpcVehicleRiderController.Instance.DismountVehicle(NpcEntityId, VehicleEntityId, montagePath, direction, (bool success, UAnimMontage? montage) =>
			{
				if (success)
				{
					if (!NpcVehicleRiderController.Instance.ReleaseVehicle(NpcEntityId))
					{
						Log instance3 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
						buffer3[0] = ("NpcEntityId", NpcEntityId);
						buffer3[1] = ("VehicleEntityId", VehicleEntityId);
						instance3.Error((ELogModule)243, (ELogAuthor)104, "[TsTaskNpcDismountVehicle] 失败:解绑NPC与载具失败", (ReadOnlySpan<(string, object)>)buffer3);
						Finish(bSuccess: false);
					}
					else
					{
						Finish(bSuccess: true);
					}
				}
				else
				{
					Finish(bSuccess: false);
				}
			});
		}
	}

	protected override void OnClear()
	{
		IsDismounting = false;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/TsTaskNpcDismountVehicle.TsTaskNpcDismountVehicle_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskNpcDismountVehicle()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskNpcDismountVehicle(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskNpcDismountVehicle(nint NativeObjectPtr)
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
