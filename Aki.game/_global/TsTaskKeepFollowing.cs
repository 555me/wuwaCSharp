using System;
using AkiClient.Game.Aki.Data.Level.KeepFollowing;
using CSharpScript.Game;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Teleport;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Custom/TsTaskKeepFollowing.TsTaskKeepFollowing_C")]
public class TsTaskKeepFollowing : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const int ROLLBACK_CHECK_INTERVAL_MS = 100;

	private bool IsInitTsVariables;

	private string TsDataAssetPath = "";

	private int MoveHandleId;

	private bool IsRoleFollower;

	private TimerHandle? RollbackCheckTimer;

	private TsAiController? OwnerAiController;

	private BaseMoveComponent? MoveComp;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Custom/TsTaskKeepFollowing.TsTaskKeepFollowing_C";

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

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TSoftObjectPtr<BP_KeepFollowingConfig_C> dataAssetPath = DataAssetPath;
			TsDataAssetPath = ((dataAssetPath != null) ? ((FSoftObjectPtr)dataAssetPath).ToAssetPathName() : null) ?? "";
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
		if (((object)this).GetType() == typeof(TsTaskKeepFollowing) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		OwnerAiController = ownerController as TsAiController;
		AiController aiController = OwnerAiController?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			object obj;
			if (ownerController == null)
			{
				obj = null;
			}
			else
			{
				UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
				obj = val.GetName();
			}
			if (obj == null)
			{
				obj = "Unknown";
			}
			(string, object) reference = ("Type", obj);
			instance.Error((ELogModule)27, (ELogAuthor)43, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			Finish(bSuccess: false);
			return;
		}
		if (string.IsNullOrEmpty(TsDataAssetPath))
		{
			Log.Instance.Warn((ELogModule)27, (ELogAuthor)43, "DataAssetPath为空，无法启动持续跟随", default(ReadOnlySpan<(string, object)>));
			Finish(bSuccess: false);
			return;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		object moveComp;
		if (charActorComp == null)
		{
			moveComp = null;
		}
		else
		{
			Entity entity = ((EntityComponent)charActorComp).Entity;
			moveComp = ((entity != null) ? entity.GetComponent<BaseMoveComponent>() : null);
		}
		MoveComp = (BaseMoveComponent?)moveComp;
		BaseMoveComponent? moveComp2 = MoveComp;
		if (moveComp2 == null || !((EntityComponent)moveComp2).Valid)
		{
			Log.Instance.Warn((ELogModule)27, (ELogAuthor)114, "移动组件无效，无法启动持续跟随", default(ReadOnlySpan<(string, object)>));
			Finish(bSuccess: false);
			return;
		}
		IsRoleFollower = charActorComp?.CreatureData.IsRole() ?? false;
		if (ShouldWaitForRollback())
		{
			if (!WaitForRollback())
			{
				Finish(bSuccess: false);
			}
		}
		else
		{
			StartFollowing(aiController);
		}
	}

	private void StartFollowing(AiController aiController, bool isRollbackRecovery = false)
	{
		CharacterActorComponent characterActorComponent;
		if (string.IsNullOrEmpty(LeaderTargetBlackboardKey))
		{
			characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		}
		else
		{
			CharacterAiComponent? charAiDesignComp = aiController.CharAiDesignComp;
			int? num = ((charAiDesignComp != null) ? new int?(((ObjectBase)((EntityComponent)charAiDesignComp).Entity).Id) : ((int?)null));
			int? num2 = (num.HasValue ? BlackboardController.Instance.GetEntityIdByEntity(num.Value, LeaderTargetBlackboardKey) : ((int?)null));
			characterActorComponent = (num2.HasValue ? EntitySystem.Instance.GetComponent<CharacterActorComponent>(num2.Value) : null);
			if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("LeaderTargetKey", LeaderTargetBlackboardKey);
				buffer[1] = ("TargetEntityId", num2);
				instance.Error((ELogModule)27, (ELogAuthor)116, "黑板目标无效，无法启动持续跟随", (ReadOnlySpan<(string, object)>)buffer);
				Finish(bSuccess: false);
				return;
			}
		}
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid)
		{
			Log.Instance.Warn((ELogModule)27, (ELogAuthor)43, "不存在玩家CharacterActorComponent，无法启动持续跟随", default(ReadOnlySpan<(string, object)>));
			Finish(bSuccess: false);
			return;
		}
		MoveToLocationController moveController = MoveComp.MoveController;
		CharacterActorComponent leader = characterActorComponent;
		string tsDataAssetPath = TsDataAssetPath;
		Action<ELevelEventState> onFinish = OnMoveEnd;
		MoveHandleId = moveController.StartKeepFollowingWithDataAssetPath(leader, tsDataAssetPath, null, followingOnce: false, onFinish);
		if (MoveHandleId <= 0)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("DataAssetPath", TsDataAssetPath);
			buffer2[1] = ("TargetEntityId", ((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id);
			instance2.Warn((ELogModule)27, (ELogAuthor)114, "持续跟随启动失败", (ReadOnlySpan<(string, object)>)buffer2);
			Finish(bSuccess: false);
		}
		else if (isRollbackRecovery)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			ref(string, object) reference = ref buffer3[0];
			CharacterActorComponent? charActorComp = aiController.CharActorComp;
			reference = ("EntityId", (charActorComp != null) ? new int?(((ObjectBase)((EntityComponent)charActorComp).Entity).Id) : ((int?)null));
			buffer3[1] = ("TargetEntityId", ((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id);
			buffer3[2] = ("HandleId", MoveHandleId);
			instance3.Info((ELogModule)27, (ELogAuthor)114, "回退传送完成，已恢复持续跟随", (ReadOnlySpan<(string, object)>)buffer3);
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
		if (((object)this).GetType() == typeof(TsTaskKeepFollowing) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		if (RollbackCheckTimer != null)
		{
			return;
		}
		BaseMoveComponent? moveComp = MoveComp;
		if (moveComp == null || !((EntityComponent)moveComp).Valid)
		{
			Finish(bSuccess: false);
			return;
		}
		int currentMoveHandleId = MoveComp.MoveController.GetCurrentMoveHandleId();
		if ((MoveHandleId <= 0 || currentMoveHandleId != MoveHandleId) && (currentMoveHandleId != 0 || !ShouldWaitForRollback() || !WaitForRollback()))
		{
			Finish(bSuccess: false);
		}
	}

	private bool WaitForRollback()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		if (RollbackCheckTimer != null)
		{
			return true;
		}
		RollbackCheckTimer = TimerSystem.RealTimeInstance.Forever((TTimerAction)CheckRollbackFinished, 100f, 1f, (Stat)null, "TsTaskKeepFollowing", true);
		if (RollbackCheckTimer == null)
		{
			Log.Instance.Warn((ELogModule)27, (ELogAuthor)114, "持续跟随无法创建回退等待定时器", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return true;
	}

	private void CheckRollbackFinished(float delta)
	{
		TsAiController ownerAiController = OwnerAiController;
		if (!((UnrealObject)this).IsValid() || ownerAiController == null || !((UnrealObject)ownerAiController).IsValid())
		{
			OnClear();
		}
		else if (!((UBTTask_BlueprintBase)this).IsTaskExecuting())
		{
			OnClear();
		}
		else
		{
			if (ShouldWaitForRollback())
			{
				return;
			}
			UBrainComponent brainComponent = ((AAIController)ownerAiController).BrainComponent;
			if (brainComponent != null && brainComponent.IsPaused())
			{
				return;
			}
			StopRollbackCheck();
			AiController aiController = ownerAiController.AiController;
			CharacterActorComponent characterActorComponent = aiController?.CharActorComp;
			CharacterAiComponent characterAiComponent = aiController?.CharAiDesignComp;
			APawn val = ((AController)ownerAiController).K2_GetPawn();
			bool flag = val != null && ((UnrealObject)val).IsValid() && (object)characterActorComponent?.Actor == val;
			bool flag2 = characterAiComponent != null && ((EntityComponent)characterAiComponent).Valid && characterAiComponent.IsEnabled();
			bool flag3 = flag2 && characterAiComponent.IsActorUnderControl();
			BaseMoveComponent moveComp = MoveComp;
			if (aiController != null && characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid && val != null && ((UnrealObject)val).IsValid() && flag && flag3 && moveComp != null && ((EntityComponent)moveComp).Valid)
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				if (((entity != null) ? entity.GetComponent<BaseMoveComponent>() : null) == moveComp)
				{
					int currentMoveHandleId = moveComp.MoveController.GetCurrentMoveHandleId();
					if (MoveHandleId <= 0 || currentMoveHandleId != MoveHandleId)
					{
						if (currentMoveHandleId != 0)
						{
							Finish(bSuccess: false);
						}
						else
						{
							StartFollowing(aiController, isRollbackRecovery: true);
						}
					}
					return;
				}
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			buffer[0] = ("EntityId", (characterActorComponent != null) ? new int?(((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id) : ((int?)null));
			buffer[1] = ("PawnMatches", flag);
			buffer[2] = ("AIEnabled", flag2);
			buffer[3] = ("AIControlsActor", flag3);
			buffer[4] = ("MoveCompValid", (moveComp != null) ? new bool?(((EntityComponent)moveComp).Valid) : ((bool?)null));
			ref(string, object) reference = ref buffer[5];
			int num;
			if (moveComp != null)
			{
				object obj;
				if (characterActorComponent == null)
				{
					obj = null;
				}
				else
				{
					Entity entity2 = ((EntityComponent)characterActorComponent).Entity;
					obj = ((entity2 != null) ? entity2.GetComponent<BaseMoveComponent>() : null);
				}
				num = ((obj == moveComp) ? 1 : 0);
			}
			else
			{
				num = 0;
			}
			reference = ("MoveCompMatches", (byte)num != 0);
			instance.Warn((ELogModule)27, (ELogAuthor)114, "回退结束后无法恢复持续跟随：角色、AI控制权或移动组件无效", (ReadOnlySpan<(string, object)>)buffer);
			Finish(bSuccess: false);
		}
	}

	private bool ShouldWaitForRollback()
	{
		if (IsRoleFollower)
		{
			TeleportModel instance = TeleportModel.Instance;
			if (instance == null || !instance.HasPendingRollbackTeleport)
			{
				return LevelLoadingController.Instance?.HasLoadingOrPendingTransition(ELoadingReason.BehaviorTreeRollback) ?? false;
			}
			return true;
		}
		return false;
	}

	private void OnMoveEnd(ELevelEventState result)
	{
		if (MoveHandleId > 0 && result == ELevelEventState.Failure && ShouldWaitForRollback())
		{
			WaitForRollback();
		}
	}

	private void StopRollbackCheck()
	{
		TimerHandle? rollbackCheckTimer = RollbackCheckTimer;
		if (rollbackCheckTimer != null)
		{
			rollbackCheckTimer.Remove();
		}
		RollbackCheckTimer = null;
	}

	protected override void OnClear()
	{
		StopRollbackCheck();
		BaseMoveComponent moveComp = MoveComp;
		int moveHandleId = MoveHandleId;
		MoveComp = null;
		MoveHandleId = 0;
		IsRoleFollower = false;
		OwnerAiController = null;
		if (moveHandleId > 0 && moveComp != null && ((EntityComponent)moveComp).Valid)
		{
			moveComp.StopMoveByHandleId(moveHandleId, "TsTaskKeepFollowing.OnClear");
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Custom/TsTaskKeepFollowing.TsTaskKeepFollowing_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskKeepFollowing()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskKeepFollowing(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskKeepFollowing(nint NativeObjectPtr)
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
