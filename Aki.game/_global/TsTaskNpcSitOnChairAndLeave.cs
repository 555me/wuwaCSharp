using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.NewWorld.Pawn.Controllers;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskNpcSitOnChairAndLeave.TsTaskNpcSitOnChairAndLeave_C")]
public class TsTaskNpcSitOnChairAndLeave : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private enum ETaskPhase
	{
		None,
		Execute,
		PlayMontage,
		MoveAway,
		Finish
	}

	private const int NEARBY_CHAIR_OFFSET = 70;

	private const int MOVE_TO_CHAIR_SPEED = 70;

	private const int MOVE_TO_CHAIR_DISTANCE_TOLERANCE = 5;

	private const int MODEL_BUFFER_SMOOTH_TIME = 200;

	private int PlayingMontage = -1;

	private ETaskPhase PhaseInternal;

	private bool IsExecutePlayMontage;

	private bool IsExecuteMoveAway;

	private bool IsPossessed;

	private Entity? Entity;

	private CharacterActorComponent? Character;

	private BaseMoveComponent? MoveComp;

	private CharacterAnimationComponent? AnimComp;

	private PawnChairController? ChairController;

	private bool IsInitTsVariables;

	private int TsChairEntityId;

	private string TsMontagePath = "";

	private float TsLoopDuration;

	private int TsRepeatTimes;

	private bool TsEndOnBlendOut;

	private bool TsSkipLeave;

	private Vector? ChairNearbyPos;

	private Vector? ChairSitPos;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskNpcSitOnChairAndLeave.TsTaskNpcSitOnChairAndLeave_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_ChairEntityId;

	private static int __PropertyOffset_MontagePath;

	private static int __PropertyOffset_LoopDuration;

	private static int __PropertyOffset_RepeatTimes;

	private static int __PropertyOffset_EndOnBlendOut;

	private static int __PropertyOffset_SkipLeave;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int ChairEntityId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChairEntityId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChairEntityId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string MontagePath
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MontagePath));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MontagePath), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float LoopDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LoopDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LoopDuration) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int RepeatTimes
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RepeatTimes);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RepeatTimes) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EndOnBlendOut
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndOnBlendOut);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndOnBlendOut) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool SkipLeave
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkipLeave);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkipLeave) = value;
		}
	}

	private ETaskPhase Phase
	{
		get
		{
			return PhaseInternal;
		}
		set
		{
			if (PhaseInternal != value)
			{
				PhaseInternal = value;
			}
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsChairEntityId = ChairEntityId;
			TsMontagePath = MontagePath;
			TsLoopDuration = LoopDuration;
			TsRepeatTimes = RepeatTimes;
			TsEndOnBlendOut = EndOnBlendOut;
			TsSkipLeave = SkipLeave;
			ChairNearbyPos = Vector.Create();
			ChairSitPos = Vector.Create();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override void ReceiveExecuteAI(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController)?.AiController;
		UClassStackOnlyPtr val;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(true);
			return;
		}
		Entity = ((EntityComponent)aiController.CharAiDesignComp).Entity;
		Character = Entity.GetComponent<CharacterActorComponent>();
		MoveComp = Entity.GetComponent<BaseMoveComponent>();
		AnimComp = Entity.GetComponent<CharacterAnimationComponent>();
		BaseMoveComponent? moveComp = MoveComp;
		if (moveComp != null)
		{
			UCharacterMovementComponent? characterMovement = moveComp.CharacterMovement;
			if (((characterMovement != null) ? new bool?(((UnrealObject)characterMovement).IsValid()) : ((bool?)null)) == true)
			{
				EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(TsChairEntityId);
				object obj;
				if (entityByPbDataId == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity = entityByPbDataId.Entity;
					obj = ((entity == null) ? null : ((Entity)entity).GetComponent<PawnInteractNewComponent>()?.GetSubEntityInteractLogicController());
				}
				ChairController = obj as PawnChairController;
				if (ChairController == null || !ChairController.IsSceneInteractionLoadCompleted())
				{
					((UBTTask_BlueprintBase)this).FinishExecute(true);
				}
				else if (TsMontagePath == "")
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					ref(string, object) reference2 = ref buffer[0];
					val = ((UnrealUObject)ownerController).GetClass();
					reference2 = ("Type", val.GetName());
					buffer[1] = ("PbDataId", Character.CreatureData.GetPbDataId());
					instance2.Error((ELogModule)27, (ELogAuthor)51, "[TsTaskNpcSitOnChairAndLeave]无效的Montage路径", (ReadOnlySpan<(string, object)>)buffer);
					((UBTTask_BlueprintBase)this).FinishExecute(true);
				}
				else
				{
					ChairController.Possess(Entity);
					ChairController.IgnoreCollision();
					IsPossessed = true;
					Vector actorLocationProxy = Character.ActorLocationProxy;
					Vector sitLocation = ChairController.GetSitLocation();
					ChairSitPos.Set(sitLocation.X, sitLocation.Y, actorLocationProxy.Z);
					ChairController.GetForwardDirection().Multiply(70.0, ChairNearbyPos);
					ChairNearbyPos.AdditionEqual(sitLocation);
					Phase = ETaskPhase.Execute;
				}
				return;
			}
		}
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		ref(string, object) reference3 = ref buffer2[0];
		val = ((UnrealUObject)ownerController).GetClass();
		reference3 = ("Type", val.GetName());
		buffer2[1] = ("PbDataId", Character.CreatureData.GetPbDataId());
		instance3.Error((ELogModule)27, (ELogAuthor)51, "[TsTaskNpcSitOnChairAndLeave]MoveComp不合法", (ReadOnlySpan<(string, object)>)buffer2);
		((UBTTask_BlueprintBase)this).FinishExecute(true);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override void ReceiveTickAI(AAIController? ownerController, APawn? controlledPawn, float deltaSeconds)
	{
		switch (Phase)
		{
		case ETaskPhase.Execute:
			Phase = ETaskPhase.PlayMontage;
			break;
		case ETaskPhase.PlayMontage:
			ExecutePlayMontage();
			break;
		case ETaskPhase.MoveAway:
			ExecuteMoveAway();
			break;
		case ETaskPhase.Finish:
			ReleaseChair();
			Finish(bSuccess: true);
			break;
		default:
			Log.Instance.Error((ELogModule)27, (ELogAuthor)51, "[TsTaskNpcSitOnChairAndLeave] 阶段切换出错", new ReadOnlySpan<(string, object)>(("CurPhase", (object)Phase)));
			break;
		}
	}

	protected override void OnAbort()
	{
		if (Phase == ETaskPhase.MoveAway)
		{
			MoveComp?.StopMoveNew();
		}
		else if (Phase == ETaskPhase.PlayMontage)
		{
			Entity? entity = Entity;
			BasePerformComponent basePerformComponent = ((entity != null) ? entity.GetComponent<BasePerformComponent>() : null);
			if (PlayingMontage != -1)
			{
				basePerformComponent?.VolatileMontageStopByLoad(EPerformMode.Ecology, PlayingMontage, EStopMethod.BlendOut);
				PlayingMontage = -1;
			}
		}
		ReleaseChair();
	}

	protected override void OnClear()
	{
		Character = null;
		IsExecutePlayMontage = false;
		IsExecuteMoveAway = false;
	}

	private void ReleaseChair()
	{
		if (IsPossessed && ChairController != null)
		{
			ChairController.ResetCollision();
			ChairController.UnPossess(Entity);
			IsPossessed = false;
		}
	}

	private void ExecutePlayMontage()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (IsExecutePlayMontage)
		{
			return;
		}
		IsExecutePlayMontage = true;
		AnimComp?.SetLocationAndRotatorWithModelBuffer(ChairSitPos.ToUeVector(false), Character.ActorRotationProxy.ToUeRotator(), 200f, "TsTaskNpcSitOnChairAndLeave.ExecutePlayMontage");
		BasePerformComponent component = Entity.GetComponent<BasePerformComponent>();
		PlayingMontage = component.VolatileMontagePlayByLoad(EPerformMode.Ecology, TsMontagePath, null, null, (UAnimMontage? montage, bool _) =>
		{
			if (montage != null)
			{
				Phase = (TsSkipLeave ? ETaskPhase.Finish : ETaskPhase.MoveAway);
			}
			else
			{
				((UBTTask_BlueprintBase)this).FinishExecute(true);
			}
		}, TsLoopDuration, TsRepeatTimes, false, false, TsEndOnBlendOut);
	}

	private void ExecuteMoveAway()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (!IsExecuteMoveAway)
		{
			IsExecuteMoveAway = true;
			MoveCharacterPoint item = new MoveCharacterPoint
			{
				Index = 0,
				Position = ChairNearbyPos,
				MoveState = (EPatrolMoveState)1,
				MoveSpeed = 70f
			};
			List<MoveCharacterPoint> list = new List<MoveCharacterPoint> { item };
			MoveCharacterConfig config = new MoveCharacterConfig
			{
				Points = OneOf<MoveCharacterPoint, IList<MoveCharacterPoint>>.op_Implicit((IList<MoveCharacterPoint>)list),
				Navigation = true,
				IsFly = false,
				DebugMode = true,
				Loop = false,
				Distance = 5f,
				Callback = (ELevelEventState result) =>
				{
					MoveComp.StopMoveNew();
					Phase = ETaskPhase.Finish;
				},
				ReturnFalseWhenNavigationFailed = false
			};
			MoveComp.MoveAlongPath(config);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskNpcSitOnChairAndLeave.TsTaskNpcSitOnChairAndLeave_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskNpcSitOnChairAndLeave()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskNpcSitOnChairAndLeave(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskNpcSitOnChairAndLeave(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_ReceiveExecuteAI_Implementation(__ReceiveExecuteAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveExecuteAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveExecuteAI_FunctionParams)__Params).ControlledPawn);
		((UBTTask_BlueprintBase)this).ReceiveExecuteAI(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_ReceiveTickAI_Implementation(__ReceiveTickAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveTickAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveTickAI_FunctionParams)__Params).ControlledPawn);
		((UBTTask_BlueprintBase)this).ReceiveTickAI(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__ReceiveTickAI_FunctionParams)__Params).DeltaSeconds);
	}
}
