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
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskNpcMoveToChair.TsTaskNpcMoveToChair_C")]
public class TsTaskNpcMoveToChair : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private enum ETaskPhase
	{
		None,
		Execute,
		MoveNearby,
		MoveClose,
		TurnTo,
		Finish
	}

	private const int TOLERANCE = 10;

	private const int TURN_SPEED = 200;

	private const int NEARBY_CHAIR_OFFSET = 70;

	private const int MOVE_TO_CHAIR_SPEED = 70;

	private const int MOVE_TO_NEARBY_CHAIR_SPEED = 100;

	private const int MOVE_TO_CHAIR_DISTANCE_TOLERANCE = 5;

	private EMovementMode MovementMode;

	private ETaskPhase PhaseInternal;

	private bool IsExecuteMoveNearby;

	private bool IsExecuteMoveClose;

	private bool IsExecuteTurnTo;

	private bool IsPossessed;

	private Entity? Entity;

	private CharacterActorComponent? Character;

	private BaseMoveComponent? MoveComp;

	private PawnChairController? ChairController;

	private bool IsInitTsVariables;

	private int TsChairEntityId;

	private bool TsQuickFinish;

	private Vector? ChairNearbyPos;

	private Vector? ChairSitPos;

	private Vector? TempVec;

	private Rotator? TempRotator;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskNpcMoveToChair.TsTaskNpcMoveToChair_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_ChairEntityId;

	private static int __PropertyOffset_QuickFinish;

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
	public unsafe bool QuickFinish
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_QuickFinish);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_QuickFinish) = value;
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
			TsQuickFinish = QuickFinish;
			ChairNearbyPos = Vector.Create();
			ChairSitPos = Vector.Create();
			TempVec = Vector.Create();
			TempRotator = Rotator.Create();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override void ReceiveExecuteAI(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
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
					return;
				}
				ChairController.Possess(Entity);
				ChairController.IgnoreCollision();
				IsPossessed = true;
				if (TsQuickFinish)
				{
					Vector actorLocationProxy = Character.ActorLocationProxy;
					Vector sitLocation = ChairController.GetSitLocation();
					ChairSitPos.Set(sitLocation.X, sitLocation.Y, actorLocationProxy.Z);
					Vector forwardDirection = ChairController.GetForwardDirection();
					MathUtils.Instance.VectorToRotator((IVector)(object)forwardDirection, (IRotator)(object)TempRotator);
					Character.SetActorLocationAndRotation(ChairSitPos.ToUeVector(false), TempRotator.ToUeRotator(), "TsTaskNpcMoveToChair.QuickFinish");
					Character.ClearInput(onlyMove: true);
					Character.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)forwardDirection));
					ReleaseChair();
					((UBTTask_BlueprintBase)this).FinishExecute(true);
				}
				else
				{
					Phase = ETaskPhase.Execute;
				}
				return;
			}
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		ref(string, object) reference2 = ref buffer[0];
		val = ((UnrealUObject)ownerController).GetClass();
		reference2 = ("Type", val.GetName());
		buffer[1] = ("PbDataId", Character.CreatureData.GetPbDataId());
		instance2.Error((ELogModule)27, (ELogAuthor)51, "[TsTaskNpcMoveToChair]MoveComp不合法", (ReadOnlySpan<(string, object)>)buffer);
		((UBTTask_BlueprintBase)this).FinishExecute(true);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override void ReceiveTickAI(AAIController? ownerController, APawn? controlledPawn, float deltaSeconds)
	{
		if (TsQuickFinish)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(true);
			return;
		}
		switch (Phase)
		{
		case ETaskPhase.Execute:
			Phase = ETaskPhase.MoveNearby;
			break;
		case ETaskPhase.MoveNearby:
			ExecuteMoveNearby();
			break;
		case ETaskPhase.MoveClose:
			ExecuteMoveClose();
			break;
		case ETaskPhase.TurnTo:
			ExecuteTurnTo();
			break;
		case ETaskPhase.Finish:
			ReleaseChair();
			Finish(bSuccess: true);
			break;
		default:
			Log.Instance.Error((ELogModule)27, (ELogAuthor)51, "[TsTaskNpcMoveToChair] 阶段切换出错", new ReadOnlySpan<(string, object)>(("CurPhase", (object)Phase)));
			break;
		}
	}

	protected override void OnAbort()
	{
		if (Phase == ETaskPhase.MoveNearby || Phase == ETaskPhase.MoveClose)
		{
			MoveComp?.StopMoveNew();
		}
		else if (Phase == ETaskPhase.TurnTo)
		{
			Character?.ClearInput();
		}
		ReleaseChair();
	}

	protected override void OnClear()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Character = null;
		MovementMode = (EMovementMode)0;
		IsExecuteMoveNearby = false;
		IsExecuteMoveClose = false;
		IsExecuteTurnTo = false;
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

	private void ExecuteMoveNearby()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (!IsExecuteMoveNearby)
		{
			IsExecuteMoveNearby = true;
			Vector sitLocation = ChairController.GetSitLocation();
			ChairController.GetForwardDirection().Multiply(70.0, ChairNearbyPos);
			ChairNearbyPos.AdditionEqual(sitLocation);
			MoveCharacterPoint item = new MoveCharacterPoint
			{
				Index = 0,
				Position = ChairNearbyPos,
				MoveState = (EPatrolMoveState)1,
				MoveSpeed = 100f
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
					MoveComp?.StopMoveNew();
					Phase = ETaskPhase.MoveClose;
				},
				ReturnFalseWhenNavigationFailed = false
			};
			MoveComp.MoveAlongPath(config);
		}
	}

	private void ExecuteMoveClose()
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (!IsExecuteMoveClose)
		{
			IsExecuteMoveClose = true;
			Vector actorLocationProxy = Character.ActorLocationProxy;
			Vector sitLocation = ChairController.GetSitLocation();
			ChairSitPos.Set(sitLocation.X, sitLocation.Y, actorLocationProxy.Z);
			MoveCharacterPoint item = new MoveCharacterPoint
			{
				Index = 0,
				Position = ChairSitPos,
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
					MoveComp?.StopMoveNew();
					Phase = ETaskPhase.TurnTo;
				},
				ReturnFalseWhenNavigationFailed = false
			};
			MoveComp.MoveAlongPath(config);
		}
	}

	private void ExecuteTurnTo()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if (GravityUtils.Instance.GetAngleOffsetFromCurrentToInputAbs(Character) < 10f)
		{
			MoveComp.CharacterMovement.MovementMode = TEnumAsByte<EMovementMode>.op_Implicit(MovementMode);
			Phase = ETaskPhase.Finish;
		}
		else if (!IsExecuteTurnTo)
		{
			IsExecuteTurnTo = true;
			ChairController.GetForwardDirection().Multiply(200.0, TempVec);
			TempVec.AdditionEqual(ChairNearbyPos);
			MovementMode = TEnumAsByte<EMovementMode>.op_Implicit(MoveComp.CharacterMovement.MovementMode);
			MoveComp.CharacterMovement.MovementMode = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)1);
			AiControllerLibrary.TurnToTarget(Character, TempVec, 200f);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskNpcMoveToChair.TsTaskNpcMoveToChair_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskNpcMoveToChair()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskNpcMoveToChair(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskNpcMoveToChair(nint NativeObjectPtr)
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
