using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/TsTaskNpcReserveVehicle.TsTaskNpcReserveVehicle_C")]
public class TsTaskNpcReserveVehicle : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/TsTaskNpcReserveVehicle.TsTaskNpcReserveVehicle_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveExecuteAI(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTaskNpcReserveVehicle) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		Log.Instance.Info((ELogModule)27, (ELogAuthor)104, "尝试绑定", default(ReadOnlySpan<(string, object)>));
		if (!(ownerController is TsAiController))
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		CharacterActorComponent characterActorComponent = ((TsAiController)(object)ownerController).AiController?.CharActorComp;
		if (characterActorComponent == null)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		int id = ((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id;
		int? intValueByEntity = BlackboardController.Instance.GetIntValueByEntity(id, "SearchedRideableVehicleEntityId");
		if (!intValueByEntity.HasValue || intValueByEntity <= 0)
		{
			Log.Instance.Warn((ELogModule)27, (ELogAuthor)104, "黑板中没有可用载具", new ReadOnlySpan<(string, object)>(("vehicleEntityId", (object)intValueByEntity)));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
		}
		else if (!NpcVehicleRiderController.Instance.TryReserveVehicle(id, intValueByEntity.Value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("npcEntityId", id);
			buffer[1] = ("vehicleEntityId", intValueByEntity);
			instance.Warn((ELogModule)27, (ELogAuthor)104, "预占载具失败", (ReadOnlySpan<(string, object)>)buffer);
			((UBTTask_BlueprintBase)this).FinishExecute(false);
		}
		else if (!NpcVehicleRiderController.Instance.SetNpcVehicleRideState(id, ENpcVehicleRideState.MoveToVehicle))
		{
			NpcVehicleRiderController.Instance.ReleaseVehicle(id);
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("npcEntityId", id);
			buffer2[1] = ("vehicleEntityId", intValueByEntity);
			instance2.Warn((ELogModule)27, (ELogAuthor)104, "置前往状态失败，回滚预占", (ReadOnlySpan<(string, object)>)buffer2);
			((UBTTask_BlueprintBase)this).FinishExecute(false);
		}
		else
		{
			((UBTTask_BlueprintBase)this).FinishExecute(true);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/TsTaskNpcReserveVehicle.TsTaskNpcReserveVehicle_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskNpcReserveVehicle()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskNpcReserveVehicle(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskNpcReserveVehicle(nint NativeObjectPtr)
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
