using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move.StrictSplineMove;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Custom/TsTaskPlayerSplineMove.TsTaskPlayerSplineMove_C")]
public class TsTaskPlayerSplineMove : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private BaseMoveComponent? MoveComp;

	private CharacterUnifiedStateComponent? StateComp;

	private int MoveHandleId;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Custom/TsTaskPlayerSplineMove.TsTaskPlayerSplineMove_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_SplineId;

	private static int __PropertyOffset_StartWithNearestPoint;

	private static int __PropertyOffset_MoveSpeed;

	private static int __PropertyOffset_IsFly;

	private static int __PropertyOffset_MoveState;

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
	public unsafe bool IsFly
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFly);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFly) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe ECharState MoveState
	{
		get
		{
			return *(ECharState*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveState);
		}
		set
		{
			*(ECharState*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveState) = value;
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
		if (((object)this).GetType() == typeof(TsTaskPlayerSplineMove) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		CharacterActorComponent characterActorComponent = (ownerController as TsAiController)?.AiController?.CharActorComp;
		CharacterAiComponent characterAiComponent = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity.GetComponent<CharacterAiComponent>() : null);
		ECharMoveState moveState = (ECharMoveState)MoveState;
		bool flag = characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid || !characterActorComponent.CreatureData.IsRole() || characterAiComponent == null || !characterAiComponent.IsPlayerBehaviorTreeControlled || SplineId <= 0 || MoveSpeed < 0f;
		if (!flag)
		{
			bool flag2 = ((moveState == ECharMoveState.Walk || moveState == ECharMoveState.Run) ? true : false);
			flag = !flag2;
		}
		if (flag)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("SplineId", SplineId);
			buffer[1] = ("MoveSpeed", MoveSpeed);
			buffer[2] = ("MoveState", MoveState);
			instance.Error((ELogModule)27, (ELogAuthor)104, "玩家样条移动启动条件或参数无效", (ReadOnlySpan<(string, object)>)buffer);
			Finish(bSuccess: false);
			return;
		}
		BaseMoveComponent component = ((EntityComponent)characterActorComponent).Entity.GetComponent<BaseMoveComponent>();
		CharacterUnifiedStateComponent component2 = ((EntityComponent)characterActorComponent).Entity.GetComponent<CharacterUnifiedStateComponent>();
		if (component == null || !((EntityComponent)component).Valid || component2 == null || !((EntityComponent)component2).Valid)
		{
			Finish(bSuccess: false);
			return;
		}
		MoveComp = component;
		StateComp = component2;
		if (!component2.SetPlayerWalkOrRun(moveState))
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "玩家样条移动无法设置走跑默认档位，请检查走跑锁定配置", new ReadOnlySpan<(string, object)>(("MoveState", (object)MoveState)));
			StateComp = null;
			Finish(bSuccess: false);
			return;
		}
		StrictSplineMoveConfig config = new StrictSplineMoveConfig
		{
			SplineId = SplineId,
			EntryMode = ((!StartWithNearestPoint) ? EStrictSplineEntryMode.TeleportToStart : EStrictSplineEntryMode.SmoothEnter),
			IsFly = IsFly,
			MoveState = moveState,
			MoveSpeed = ((MoveSpeed > 0f) ? new float?(MoveSpeed) : ((float?)null)),
			Callback = OnMoveFinished,
			Loop = false
		};
		MoveHandleId = component.MoveController.StrictSplineMove(config, "TsTaskPlayerSplineMove");
		if (MoveHandleId <= 0)
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "玩家样条移动启动失败", new ReadOnlySpan<(string, object)>(("SplineId", (object)SplineId)));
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
		if (((object)this).GetType() == typeof(TsTaskPlayerSplineMove) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		BaseMoveComponent? moveComp = MoveComp;
		if (moveComp != null && ((EntityComponent)moveComp).Valid)
		{
			CharacterUnifiedStateComponent? stateComp = StateComp;
			if (stateComp != null && ((EntityComponent)stateComp).Valid && MoveComp.MoveController.GetCurrentMoveHandleId() == MoveHandleId)
			{
				return;
			}
		}
		Finish(bSuccess: false);
	}

	private void OnMoveFinished(ELevelEventState result)
	{
		Finish(result == ELevelEventState.Success);
	}

	protected override void OnClear()
	{
		BaseMoveComponent moveComp = MoveComp;
		CharacterUnifiedStateComponent stateComp = StateComp;
		int moveHandleId = MoveHandleId;
		MoveComp = null;
		StateComp = null;
		MoveHandleId = 0;
		if (stateComp != null && ((EntityComponent)stateComp).Valid && !stateComp.SetPlayerWalkOrRun(ECharMoveState.Run))
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "玩家样条移动结束时无法还原回跑", default(ReadOnlySpan<(string, object)>));
		}
		if (moveHandleId > 0 && moveComp != null && ((EntityComponent)moveComp).Valid)
		{
			moveComp.StopMoveByHandleId(moveHandleId, "TsTaskPlayerSplineMove.OnClear");
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Custom/TsTaskPlayerSplineMove.TsTaskPlayerSplineMove_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskPlayerSplineMove()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskPlayerSplineMove(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskPlayerSplineMove(nint NativeObjectPtr)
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
