using System;
using AkiClient.Game.Aki.Data.Level.KeepFollowing;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Custom/TsTaskPlayerKeepFollowing.TsTaskPlayerKeepFollowing_C")]
public class TsTaskPlayerKeepFollowing : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private CharacterActorComponent? ActorComp;

	private CharacterActorComponent? LeaderActorComp;

	private BaseMoveComponent? MoveComp;

	private int MoveHandleId;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Custom/TsTaskPlayerKeepFollowing.TsTaskPlayerKeepFollowing_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_DataAssetPath;

	private TSoftObjectPtr<BP_KeepFollowingConfig_C>? _DataAssetPath;

	private static int __PropertyOffset_LeaderTargetBlackboardKey;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<BP_KeepFollowingConfig_C> DataAssetPath
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DataAssetPath ?? (_DataAssetPath = new TSoftObjectPtr<BP_KeepFollowingConfig_C>(((UnrealObject)this).NativePtr + __PropertyOffset_DataAssetPath, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_DataAssetPath, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string LeaderTargetBlackboardKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeaderTargetBlackboardKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeaderTargetBlackboardKey), value);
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
		if (((object)this).GetType() == typeof(TsTaskPlayerKeepFollowing) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		ActorComp = (ownerController as TsAiController)?.AiController?.CharActorComp;
		TSoftObjectPtr<BP_KeepFollowingConfig_C> dataAssetPath = DataAssetPath;
		string text = ((dataAssetPath != null) ? ((FSoftObjectPtr)dataAssetPath).ToAssetPathName() : null);
		if (!CanFollow() || string.IsNullOrEmpty(text) || string.IsNullOrEmpty(LeaderTargetBlackboardKey))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("DataAssetPath", text);
			buffer[1] = ("LeaderTargetKey", LeaderTargetBlackboardKey);
			instance.Error((ELogModule)27, (ELogAuthor)104, "玩家跟随启动条件或配置无效", (ReadOnlySpan<(string, object)>)buffer);
			Finish(bSuccess: false);
			return;
		}
		int? entityIdByEntity = BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)((EntityComponent)ActorComp).Entity).Id, LeaderTargetBlackboardKey);
		LeaderActorComp = (entityIdByEntity.HasValue ? EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityIdByEntity.Value) : null);
		MoveComp = ((EntityComponent)ActorComp).Entity.GetComponent<BaseMoveComponent>();
		CharacterActorComponent? leaderActorComp = LeaderActorComp;
		if (leaderActorComp != null && ((EntityComponent)leaderActorComp).Valid && ((EntityComponent)LeaderActorComp).Active && ((ObjectBase)((EntityComponent)LeaderActorComp).Entity).Id != ((ObjectBase)((EntityComponent)ActorComp).Entity).Id)
		{
			BaseMoveComponent? moveComp = MoveComp;
			if (moveComp != null && ((EntityComponent)moveComp).Valid)
			{
				MoveHandleId = MoveComp.MoveController.StartKeepFollowingWithDataAssetPath(LeaderActorComp, text);
				if (MoveHandleId <= 0)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("DataAssetPath", text);
					buffer2[1] = ("TargetEntityId", entityIdByEntity);
					instance2.Error((ELogModule)27, (ELogAuthor)104, "玩家跟随启动失败", (ReadOnlySpan<(string, object)>)buffer2);
					Finish(bSuccess: false);
				}
				return;
			}
		}
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
		buffer3[0] = ("LeaderTargetKey", LeaderTargetBlackboardKey);
		buffer3[1] = ("TargetEntityId", entityIdByEntity);
		instance3.Error((ELogModule)27, (ELogAuthor)104, "玩家跟随目标或移动组件无效，目标必须已激活且不能是自身", (ReadOnlySpan<(string, object)>)buffer3);
		Finish(bSuccess: false);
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
		if (((object)this).GetType() == typeof(TsTaskPlayerKeepFollowing) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		if (MoveHandleId <= 0)
		{
			return;
		}
		if (CanFollow())
		{
			CharacterActorComponent? leaderActorComp = LeaderActorComp;
			if (leaderActorComp != null && ((EntityComponent)leaderActorComp).Valid && ((EntityComponent)LeaderActorComp).Active)
			{
				BaseMoveComponent? moveComp = MoveComp;
				if (moveComp != null && ((EntityComponent)moveComp).Valid && MoveComp.MoveController.GetCurrentMoveHandleId() == MoveHandleId)
				{
					return;
				}
			}
		}
		Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "玩家跟随控制或目标失效，或移动已被替换", new ReadOnlySpan<(string, object)>(("LeaderTargetKey", (object)LeaderTargetBlackboardKey)));
		Finish(bSuccess: false);
	}

	private bool CanFollow()
	{
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && ((EntityComponent)actorComp).Valid && ActorComp.CreatureData.IsRole() && !ActorComp.CreatureData.IsAutoRole())
		{
			return ((EntityComponent)ActorComp).Entity.GetComponent<CharacterAiComponent>()?.IsPlayerBehaviorTreeControlled ?? false;
		}
		return false;
	}

	protected override void OnClear()
	{
		BaseMoveComponent moveComp = MoveComp;
		int moveHandleId = MoveHandleId;
		MoveHandleId = 0;
		MoveComp = null;
		ActorComp = null;
		LeaderActorComp = null;
		if (moveHandleId > 0 && moveComp != null && ((EntityComponent)moveComp).Valid)
		{
			moveComp.StopMoveByHandleId(moveHandleId, "TsTaskPlayerKeepFollowing.OnClear");
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Custom/TsTaskPlayerKeepFollowing.TsTaskPlayerKeepFollowing_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskPlayerKeepFollowing()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskPlayerKeepFollowing(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskPlayerKeepFollowing(nint NativeObjectPtr)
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
