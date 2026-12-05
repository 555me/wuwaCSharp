using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.NewWorld.Pawn.Controllers;
using NpcSitOnChair;
using UnrealEngine;

public class NpcSitOnChairComponent : EntityComponent
{
	private const int TOLERANCE = 10;

	private const int TURN_SPEED = 200;

	private const int NEARBY_CHAIR_TOLERANCE_SQUARED = 2500;

	private const int NEARBY_CHAIR_OFFSET = 50;

	private const int MOVE_TO_CHAIR_SPEED = 70;

	private const int MOVE_TO_NEARBY_CHAIR_SPEED = 100;

	private const int MOVE_TO_NEARBY_CHAIR_RUN_SPEED = 400;

	private const int MOVE_TO_CHAIR_DISTANCE_TOLERANCE = 5;

	private const int NEARBY_RUN_DISTANCE_SQUARED = 160000;

	private const int MODEL_BUFFER_TIME = 200;

	private const int SIT_UP_TIME = 2000;

	private const int SIT_DOWN_TIME = 1500;

	private const int MOVE_TIMEOUT_1 = 1;

	private const int MOVE_TIMEOUT_2 = 2;

	private const int FOURTY_FIVE = 45;

	private const double ZERO_EIGHT = 0.8;

	private const int FIVETY = 50;

	private const int ONE_HUNDRED_FOURTY = 140;

	private const int TWO_HUNDRED_TWENTY = 220;

	private const double PI_DEG_DOUBLE = 360.0;

	private readonly Vector ChairNearbyPos = Vector.Create();

	private readonly Vector TempVector = Vector.Create();

	private readonly Vector TempVector2 = Vector.Create();

	private readonly Rotator TempRotator = Rotator.Create();

	private CharacterActorComponent? ActorComp;

	private BaseMoveComponent? MoveComp;

	private BasePerformComponent? PerformComp;

	private CharacterAnimationComponent? AnimComp;

	private bool IsRoleNpc;

	private int PlayingMontage = -1;

	private EMovementMode MovementMode;

	private PawnChairController? ChairController;

	private INpcSitOnChairParams? Params;

	private readonly Vector CloseMoveLocation = Vector.Create();

	private bool IsExecuting;

	private bool IsAbortRequested;

	private int FlowId;

	private int MoveHandleId;

	private bool IsActorChairCollisionIgnored;

	private bool IsChairPossessed;

	private bool IsChairInteractLocked;

	private bool LastChairClientCanInteraction = true;

	private bool IsExecuteMoveNearby;

	private bool IsExecuteMoveClose;

	private bool IsExecuteTurnTo;

	private bool IsExecutePlayMontage;

	private bool IsExecuteMoveAway;

	private bool IsAlignedToChair;

	private NpcSitOnChair.ETaskPhase PhaseInternal;

	private double LastFinishTime;

	private double StartSitOnChairTime;

	private double StartStandUpTime;

	private TimerHandle? ExitSitTimerHandle;

	public NpcSitOnChair.ETaskPhase Phase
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

	public bool IsSitOnChairTaskRunning => Params != null;

	public Entity? CurrentChairEntity
	{
		get
		{
			if (Phase != NpcSitOnChair.ETaskPhase.SitOnChair || !IsExecutePlayMontage)
			{
				return null;
			}
			return ChairController?.Entity;
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<BaseMoveComponent>();
		PerformComp = ((EntityComponent)this).Entity.GetComponent<BasePerformComponent>();
		AnimComp = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		if (AnimComp?.MainAnimInstance != null && IsRoleAnimInstance())
		{
			IsRoleNpc = true;
		}
		return true;
	}

	private bool IsRoleAnimInstance()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		UAnimInstance val = AnimComp?.MainAnimInstance;
		if (!UKuroStaticLibrary.IsObjectClassByName((UObject)(object)val, CharacterNameDefines.Instance.ABP_BASEROLENPC))
		{
			return UKuroStaticLibrary.IsObjectClassByName((UObject)(object)val, CharacterNameDefines.Instance.ABP_BASEROLE);
		}
		return true;
	}

	protected override void OnActivate()
	{
	}

	protected override void OnTick(float deltaTime)
	{
		if (Params != null && !IsAbortRequested && Params.InterruptCondition())
		{
			AbortGracefully();
		}
		else if (IsExecuting)
		{
			NpcSitOnChairTick();
		}
	}

	protected override bool OnEnd()
	{
		AbortImmediately();
		return true;
	}

	public void RequestExit()
	{
		if (Params != null)
		{
			AbortGracefully();
		}
	}

	public void StartNpcSitOnChair(INpcSitOnChairParams @params)
	{
		if (ActorComp == null)
		{
			return;
		}
		if (Params != null)
		{
			AbortImmediately();
		}
		FlowId++;
		int flowId = FlowId;
		IsAbortRequested = false;
		Params = @params;
		BaseMoveComponent? moveComp = MoveComp;
		if (moveComp != null)
		{
			UCharacterMovementComponent? characterMovement = moveComp.CharacterMovement;
			if (((characterMovement != null) ? new bool?(((UnrealObject)characterMovement).IsValid()) : ((bool?)null)) == true)
			{
				EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(Params.ChairEntityId);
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
					AbortImmediately();
					return;
				}
				if (!IsRoleNpc && string.IsNullOrEmpty(Params.MontagePath))
				{
					Log.Instance.Error((ELogModule)27, (ELogAuthor)43, "[NpcSitOnChairComponent] 无效的Montage路径", new ReadOnlySpan<(string, object)>(("PbDataId", (object)ActorComp.CreatureData.GetPbDataId())));
					AbortImmediately();
					return;
				}
				if (!TryPossessAndLockChair())
				{
					AbortImmediately();
					return;
				}
				DelayExecuteAction(() =>
				{
					if (IsCurrentFlow(flowId))
					{
						Phase = NpcSitOnChair.ETaskPhase.Execute;
						IsExecuting = true;
					}
				}, 2000, LastFinishTime);
				return;
			}
		}
		Log.Instance.Error((ELogModule)27, (ELogAuthor)43, "[NpcSitOnChairComponent] MoveComp不合法", new ReadOnlySpan<(string, object)>(("PbDataId", (object)ActorComp.CreatureData.GetPbDataId())));
		AbortImmediately();
	}

	private void NpcSitOnChairTick()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		switch (Phase)
		{
		case NpcSitOnChair.ETaskPhase.Execute:
			Phase = NpcSitOnChair.ETaskPhase.MoveNearby;
			break;
		case NpcSitOnChair.ETaskPhase.MoveNearby:
			ExecuteMoveNearby();
			break;
		case NpcSitOnChair.ETaskPhase.MoveClose:
			ExecuteMoveClose();
			break;
		case NpcSitOnChair.ETaskPhase.TurnTo:
			ExecuteTurnTo();
			if (GravityUtils.Instance.GetAngleOffsetFromCurrentToInputAbs(ActorComp) < 10f)
			{
				MoveComp.CharacterMovement.MovementMode = TEnumAsByte<EMovementMode>.op_Implicit(MovementMode);
				Phase = NpcSitOnChair.ETaskPhase.SitOnChair;
			}
			break;
		case NpcSitOnChair.ETaskPhase.SitOnChair:
			ExecutePlaySitOnChairAnim();
			break;
		case NpcSitOnChair.ETaskPhase.MoveAway:
			ExecuteMoveAway();
			TickRoleNpcStandUp();
			break;
		case NpcSitOnChair.ETaskPhase.Finish:
			CompleteTask();
			break;
		default:
			Log.Instance.Error((ELogModule)27, (ELogAuthor)43, "[NpcSitOnChairComponent] 阶段切换出错", new ReadOnlySpan<(string, object)>(("CurPhase", (object)Phase)));
			break;
		}
	}

	private void NpcSitOnChairEnd()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		ReleaseChairPossession();
		UnlockChairInteract();
		FlowId++;
		Phase = NpcSitOnChair.ETaskPhase.None;
		MovementMode = (EMovementMode)0;
		IsExecuteMoveNearby = false;
		IsExecuteMoveClose = false;
		IsExecuteTurnTo = false;
		IsExecutePlayMontage = false;
		IsExecuteMoveAway = false;
		IsAlignedToChair = false;
		MoveHandleId = 0;
		Params = null;
		ChairController = null;
		IsExecuting = false;
		CloseMoveLocation.Reset();
		ClearExitSitTimerHandle();
	}

	private bool TryPossessAndLockChair()
	{
		PawnChairController chairController = ChairController;
		Entity entity = ((EntityComponent)this).Entity;
		object obj;
		if (chairController == null)
		{
			obj = null;
		}
		else
		{
			Entity? entity2 = chairController.Entity;
			obj = ((entity2 != null) ? entity2.GetComponent<PawnInteractNewComponent>() : null);
		}
		PawnInteractNewComponent pawnInteractNewComponent = (PawnInteractNewComponent)obj;
		if (chairController == null || entity == null || pawnInteractNewComponent == null || IsChairPossessed || IsChairInteractLocked || chairController.IsPossessed() || !pawnInteractNewComponent.CanInteraction || pawnInteractNewComponent.GetIsExecutingInteract())
		{
			return false;
		}
		if (!chairController.Possess(entity))
		{
			return false;
		}
		IsChairPossessed = true;
		LastChairClientCanInteraction = pawnInteractNewComponent.GetClientCanInteraction();
		IsChairInteractLocked = true;
		pawnInteractNewComponent.SetInteractionState(canInteraction: false, "NpcSitOnChairComponent.TryPossessAndLockChair");
		return true;
	}

	private void ReleaseChairPossession()
	{
		if (IsChairPossessed)
		{
			PawnChairController chairController = ChairController;
			Entity entity = ((EntityComponent)this).Entity;
			if (chairController != null && entity != null && chairController.IsPossessedBy(entity))
			{
				chairController.UnPossess(entity);
			}
			IsChairPossessed = false;
		}
	}

	private void UnlockChairInteract()
	{
		if (IsChairInteractLocked)
		{
			PawnChairController? chairController = ChairController;
			object obj;
			if (chairController == null)
			{
				obj = null;
			}
			else
			{
				Entity? entity = chairController.Entity;
				obj = ((entity != null) ? entity.GetComponent<PawnInteractNewComponent>() : null);
			}
			((PawnInteractNewComponent)obj)?.SetInteractionState(LastChairClientCanInteraction, "NpcSitOnChairComponent.UnlockChairInteract");
			IsChairInteractLocked = false;
			LastChairClientCanInteraction = true;
		}
	}

	private void AbortGracefully()
	{
		if (IsAbortRequested)
		{
			return;
		}
		switch (Phase)
		{
		case NpcSitOnChair.ETaskPhase.SitOnChair:
			if (!IsExecutePlayMontage)
			{
				AbortImmediately();
				break;
			}
			IsAbortRequested = true;
			RequestMoveAwayAfterSitDown();
			break;
		case NpcSitOnChair.ETaskPhase.MoveAway:
		case NpcSitOnChair.ETaskPhase.Finish:
			IsAbortRequested = true;
			break;
		default:
			AbortImmediately();
			break;
		}
	}

	public void AbortImmediately()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (Params == null)
		{
			ClearExitSitTimerHandle();
			return;
		}
		Action? abort = Params.Abort;
		NpcSitOnChair.ETaskPhase phase = Phase;
		FlowId++;
		ActorComp?.ClearInput();
		UCharacterMovementComponent val = MoveComp?.CharacterMovement;
		if ((int)MovementMode != 0 && val != null && ((UnrealObject)val).IsValid())
		{
			val.MovementMode = TEnumAsByte<EMovementMode>.op_Implicit(MovementMode);
		}
		bool flag = phase == NpcSitOnChair.ETaskPhase.SitOnChair || phase == NpcSitOnChair.ETaskPhase.MoveAway;
		if (flag && IsExecutePlayMontage)
		{
			PlayStandUpAnim();
		}
		if (((phase == NpcSitOnChair.ETaskPhase.MoveClose || phase == NpcSitOnChair.ETaskPhase.TurnTo) | flag) && !ChairNearbyPos.IsNearlyZero(9.999999747378752E-05))
		{
			SetActorLocation(ChairNearbyPos, "AbortImmediately.立即离开椅子");
		}
		OnMoveAwayEnd();
		LastFinishTime = Time.Instance.Now;
		NpcSitOnChairEnd();
		abort?.Invoke();
	}

	private void CompleteTask()
	{
		Action? obj = ((!IsAbortRequested) ? Params?.Finish : Params?.Abort);
		LastFinishTime = Time.Instance.Now;
		NpcSitOnChairEnd();
		obj?.Invoke();
	}

	private void ExecuteMoveNearby()
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		if (IsExecuteMoveNearby)
		{
			return;
		}
		IsExecuteMoveNearby = true;
		Vector sitLocation = ChairController.GetSitLocation();
		ChairController.GetForwardDirection().Multiply(50.0, ChairNearbyPos);
		ChairNearbyPos.AdditionEqual(sitLocation);
		double distSquared2dForActor = GravityUtils.Instance.GetDistSquared2dForActor(ActorComp, ChairNearbyPos, ActorComp.ActorLocationProxy);
		if (distSquared2dForActor < 2500.0 && AnimComp != null)
		{
			SkipMoveToChair();
			return;
		}
		MoveCharacterPoint moveCharacterPoint = new MoveCharacterPoint
		{
			Index = 0,
			Position = ChairNearbyPos,
			MoveState = (EPatrolMoveState)((!(distSquared2dForActor > 160000.0)) ? 1 : 2),
			MoveSpeed = ((distSquared2dForActor > 160000.0) ? 400 : 100)
		};
		MoveCharacterConfig moveCharacterConfig = new MoveCharacterConfig();
		moveCharacterConfig.Points = OneOf<MoveCharacterPoint, IList<MoveCharacterPoint>>.op_Implicit((IList<MoveCharacterPoint>)new MoveCharacterPoint[1] { moveCharacterPoint });
		moveCharacterConfig.Navigation = true;
		moveCharacterConfig.IsFly = false;
		moveCharacterConfig.DebugMode = true;
		moveCharacterConfig.Loop = false;
		moveCharacterConfig.Distance = 5f;
		moveCharacterConfig.Callback = (ELevelEventState result) =>
		{
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			StopCurrentMove();
			if (result == ELevelEventState.Failure)
			{
				ChairController.IgnoreCollision();
				INpcSitOnChairParams? npcSitOnChairParams = Params;
				if (npcSitOnChairParams != null && npcSitOnChairParams.TeleportEffect?.Length > 0)
				{
					Entity entity = ((EntityComponent)this).Entity;
					BaseGameplayCueComponent baseGameplayCueComponent = ((entity != null) ? entity.GetComponent<BaseGameplayCueComponent>() : null);
					int[] teleportEffect = Params.TeleportEffect;
					foreach (int num in teleportEffect)
					{
						baseGameplayCueComponent?.AddCue(num, new GameplayCueParam
						{
							Instant = true
						});
					}
				}
				ActorComp?.SetActorLocation(ChairNearbyPos.ToUeVector(false), "[NpcSitOnChairComponent] ExecuteMoveNearby", sweep: false);
				Vector sitLocation2 = ChairController.GetSitLocation();
				CloseMoveLocation.Set(sitLocation2.X, sitLocation2.Y, ActorComp.ActorLocationProxy.Z);
				ResetMoveStateAtChair();
				Phase = NpcSitOnChair.ETaskPhase.TurnTo;
			}
			else
			{
				Phase = NpcSitOnChair.ETaskPhase.MoveClose;
			}
		};
		moveCharacterConfig.ReturnTimeoutFailed = 1f;
		moveCharacterConfig.ReturnFalseWhenNavigationFailed = true;
		moveCharacterConfig.StrictNavigation = true;
		MoveCharacterConfig config = moveCharacterConfig;
		MoveHandleId = MoveComp.MoveAlongPath(config, "NpcSitOnChairComponent.ExecuteMoveNearby");
	}

	private void ExecuteMoveClose()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (IsExecuteMoveClose)
		{
			return;
		}
		IsExecuteMoveClose = true;
		ChairController.IgnoreCollision();
		Vector actorLocationProxy = ActorComp.ActorLocationProxy;
		Vector sitLocation = ChairController.GetSitLocation();
		CloseMoveLocation.Set(sitLocation.X, sitLocation.Y, actorLocationProxy.Z);
		MoveCharacterPoint moveCharacterPoint = new MoveCharacterPoint
		{
			Index = 0,
			Position = CloseMoveLocation,
			MoveState = (EPatrolMoveState)1,
			MoveSpeed = 70f
		};
		MoveCharacterConfig moveCharacterConfig = new MoveCharacterConfig();
		moveCharacterConfig.Points = OneOf<MoveCharacterPoint, IList<MoveCharacterPoint>>.op_Implicit((IList<MoveCharacterPoint>)new MoveCharacterPoint[1] { moveCharacterPoint });
		moveCharacterConfig.Navigation = true;
		moveCharacterConfig.IsFly = false;
		moveCharacterConfig.DebugMode = true;
		moveCharacterConfig.Loop = false;
		moveCharacterConfig.Distance = 5f;
		moveCharacterConfig.Callback = (ELevelEventState result) =>
		{
			StopCurrentMove();
			if (result == ELevelEventState.Failure)
			{
				SetActorLocation(CloseMoveLocation, "ExecuteMoveClose.移动靠近椅子保底");
			}
			ResetMoveStateAtChair();
			Phase = NpcSitOnChair.ETaskPhase.TurnTo;
		};
		moveCharacterConfig.ReturnTimeoutFailed = 1f;
		moveCharacterConfig.ReturnFalseWhenNavigationFailed = true;
		moveCharacterConfig.StrictNavigation = true;
		MoveCharacterConfig config = moveCharacterConfig;
		MoveHandleId = MoveComp.MoveAlongPath(config, "NpcSitOnChairComponent.ExecuteMoveClose");
	}

	private void ExecuteTurnTo()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (!IsExecuteTurnTo)
		{
			IsExecuteTurnTo = true;
			int num = 200;
			ChairController.GetForwardDirection().Multiply((double)num, TempVector);
			TempVector.AdditionEqual(ChairNearbyPos);
			MovementMode = TEnumAsByte<EMovementMode>.op_Implicit(MoveComp.CharacterMovement.MovementMode);
			MoveComp.CharacterMovement.MovementMode = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)1);
			AiControllerLibrary.TurnToTarget(ActorComp, TempVector, 200f);
		}
	}

	private void ExecutePlaySitOnChairAnim()
	{
		if (!IsExecutePlayMontage)
		{
			StartSitOnChairTime = Time.Instance.Now;
			IsExecutePlayMontage = true;
			PlaySitDownAnim();
		}
	}

	private void RequestMoveAwayAfterSitDown()
	{
		int flowId = FlowId;
		DelayExecuteAction(() =>
		{
			if (IsCurrentPhase(flowId, NpcSitOnChair.ETaskPhase.SitOnChair))
			{
				Phase = NpcSitOnChair.ETaskPhase.MoveAway;
			}
		}, 1500, StartSitOnChairTime);
	}

	private void ExecuteMoveAway()
	{
		if (!IsExecuteMoveAway)
		{
			PlayStandUpAnim();
			IsExecuteMoveAway = true;
			if (IsRoleNpc)
			{
				StartStandUpTime = Time.Instance.Now;
			}
			else
			{
				StartMoveAwayPath();
			}
		}
	}

	private void StartMoveAwayPath()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		MoveCharacterPoint moveCharacterPoint = new MoveCharacterPoint
		{
			Index = 0,
			Position = ChairNearbyPos,
			MoveState = (EPatrolMoveState)1,
			MoveSpeed = 70f
		};
		MoveCharacterConfig moveCharacterConfig = new MoveCharacterConfig();
		moveCharacterConfig.Points = OneOf<MoveCharacterPoint, IList<MoveCharacterPoint>>.op_Implicit((IList<MoveCharacterPoint>)new MoveCharacterPoint[1] { moveCharacterPoint });
		moveCharacterConfig.Navigation = true;
		moveCharacterConfig.IsFly = false;
		moveCharacterConfig.DebugMode = true;
		moveCharacterConfig.Loop = false;
		moveCharacterConfig.Distance = 5f;
		moveCharacterConfig.Callback = (ELevelEventState result) =>
		{
			if (result == ELevelEventState.Failure)
			{
				SetActorLocation(ChairNearbyPos, "ExecuteMoveAway.移动离开椅子保底");
			}
			OnMoveAwayEnd();
			Phase = NpcSitOnChair.ETaskPhase.Finish;
		};
		moveCharacterConfig.ReturnTimeoutFailed = 2f;
		moveCharacterConfig.ReturnFalseWhenNavigationFailed = false;
		MoveCharacterConfig config = moveCharacterConfig;
		MoveHandleId = MoveComp.MoveAlongPath(config, "NpcSitOnChairComponent.StartMoveAwayPath");
	}

	private void TickRoleNpcStandUp()
	{
		if (IsRoleNpc && StartStandUpTime != 0.0 && Time.Instance.Now - StartStandUpTime >= 2000.0)
		{
			StartStandUpTime = 0.0;
			StartMoveAwayPath();
		}
	}

	private void OnMoveAwayEnd()
	{
		StopCurrentMove();
		PawnChairController chairController = ChairController;
		if (chairController != null && IsExecuteMoveNearby)
		{
			if (IsActorChairCollisionIgnored && chairController.Entity != null)
			{
				ResetCollision(chairController.Entity);
			}
			IsActorChairCollisionIgnored = false;
			chairController.ResetCollision();
		}
		ReleaseChairPossession();
		IsExecuteMoveNearby = false;
	}

	private void StopCurrentMove()
	{
		if (MoveHandleId != 0)
		{
			int moveHandleId = MoveHandleId;
			MoveHandleId = 0;
			MoveComp?.StopMoveByHandleId(moveHandleId, "NpcSitOnChairComponent.StopCurrentMove");
		}
	}

	private void ResetMoveStateAtChair()
	{
		MoveComp.Speed = 0f;
		MoveComp.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
		Entity entity = ((EntityComponent)this).Entity;
		if (entity != null)
		{
			entity.GetComponent<BaseUnifiedStateComponent>()?.SetMoveState(ECharMoveState.Stand);
		}
	}

	private void SkipMoveToChair()
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		ChairController.IgnoreCollision();
		Vector sitLocation = ChairController.GetSitLocation();
		CloseMoveLocation.Set(sitLocation.X, sitLocation.Y, ActorComp.ActorLocationProxy.Z);
		ResetMoveStateAtChair();
		ChairController.GetForwardDirection().Multiply(200.0, TempVector);
		TempVector.AdditionEqual(ChairNearbyPos);
		TempVector.Subtraction(ActorComp.ActorLocationProxy, TempVector2);
		ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)TempVector2), clearGravityDirect: true);
		bool flag = (double)GravityUtils.Instance.GetAngleOffsetFromCurrentToInputAbs(ActorComp) < 10.0;
		if (flag)
		{
			ActorComp.SetActorLocationAndRotation(CloseMoveLocation.ToUeVector(false), ActorComp.InputRotatorProxy.ToUeRotator(), "NpcSitOnChairComponent.SkipMoveToChair");
		}
		else
		{
			AnimComp.SetLocationAndRotatorWithModelBuffer(CloseMoveLocation.ToUeVector(false), ActorComp.ActorRotationProxy.ToUeRotator(), 200f, "NpcSitOnChairComponent.SkipMoveToChair");
		}
		IsAlignedToChair = flag;
		Phase = (flag ? NpcSitOnChair.ETaskPhase.SitOnChair : NpcSitOnChair.ETaskPhase.TurnTo);
	}

	private bool IsCurrentFlow(int flowId)
	{
		if (FlowId == flowId)
		{
			return Params != null;
		}
		return false;
	}

	private bool IsCurrentPhase(int flowId, NpcSitOnChair.ETaskPhase phase)
	{
		if (IsCurrentFlow(flowId) && IsExecuting)
		{
			return Phase == phase;
		}
		return false;
	}

	private void SetActorLocation(Vector target, string context)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble meshTransform = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>().GetMeshTransform();
		ActorComp?.SetActorLocation(target.ToUeVector(false), "[NpcSitOnChairComponent]" + context, sweep: false);
		((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>()?.SetModelBuffer(meshTransform, 200f);
	}

	private void DelayExecuteAction(Action action, int time, double lastTime)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		ClearExitSitTimerHandle();
		double num = (double)time - (Time.Instance.Now - lastTime);
		if (num <= 20.0)
		{
			action();
			return;
		}
		ExitSitTimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			action?.Invoke();
			ExitSitTimerHandle = null;
		}), (float)(int)num, (Stat)null, (string)null, true, 1f);
	}

	private void ClearExitSitTimerHandle()
	{
		if (ExitSitTimerHandle != null && TimerSystem.Instance.Has(ExitSitTimerHandle))
		{
			TimerSystem.Instance.Remove(ExitSitTimerHandle);
		}
		ExitSitTimerHandle = null;
	}

	private void PlaySitDownAnim()
	{
		if (IsRoleNpc)
		{
			RoleNpcSitOnChair();
		}
		else
		{
			NormalNpcSitOnChair();
		}
	}

	private void PlayStandUpAnim()
	{
		if (IsRoleNpc)
		{
			RoleNpcStandUp();
		}
		else
		{
			NormalNpcStopMontage();
		}
	}

	private void NormalNpcSitOnChair()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(Params.MontagePath))
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)43, "[NpcSitOnChairComponent] 没有MontagePath", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!IsAlignedToChair)
		{
			AnimComp?.SetLocationAndRotatorWithModelBuffer(CloseMoveLocation.ToUeVector(false), ActorComp.ActorRotationProxy.ToUeRotator(), 200f, "NpcSitOnChairComp.NormalNpcSitOnChair");
		}
		int flowId = FlowId;
		PlayingMontage = PerformComp.VolatileMontagePlayByLoad(EPerformMode.Ecology, Params.MontagePath, null, null, (UAnimMontage? montage, bool _) =>
		{
			if (IsCurrentPhase(flowId, NpcSitOnChair.ETaskPhase.SitOnChair))
			{
				if (montage != null)
				{
					Phase = NpcSitOnChair.ETaskPhase.MoveAway;
				}
				else
				{
					AbortImmediately();
				}
			}
		}, -1f, -1f, false, false, false);
	}

	private void NormalNpcStopMontage()
	{
		if (PlayingMontage != -1)
		{
			PerformComp?.VolatileMontageStopByLoad(EPerformMode.Ecology, PlayingMontage, EStopMethod.BlendOut);
			PlayingMontage = -1;
		}
	}

	private void RoleNpcSitOnChair()
	{
		UAnimInstance val = AnimComp?.MainAnimInstance;
		if (IsRoleAnimInstance())
		{
			UKuroAnimInstanceChar val2 = (UKuroAnimInstanceChar)(object)((val is UKuroAnimInstanceChar) ? val : null);
			if (((val2 != null) ? val2.LogicParams : null) != null)
			{
				IgnoreCollision(ChairController.Entity);
				IsActorChairCollisionIgnored = true;
				val2.LogicParams.SitDownDirect = (int)(IsChairCanInteract(ChairController.Entity) - 1);
				val2.LogicParams.SitDownType = 1;
				val2.LogicParams.bSitDown = true;
				return;
			}
		}
		Log.Instance.Error((ELogModule)27, (ELogAuthor)43, "[NpcSitOnChairComponent] RoleNpcSitOnChair执行异常", new ReadOnlySpan<(string, object)>(("instance", (object)(val != null))));
	}

	private void RoleNpcStandUp()
	{
		UAnimInstance val = AnimComp?.MainAnimInstance;
		if (IsRoleAnimInstance())
		{
			UKuroAnimInstanceChar val2 = (UKuroAnimInstanceChar)(object)((val is UKuroAnimInstanceChar) ? val : null);
			if (((val2 != null) ? val2.LogicParams : null) != null)
			{
				val2.LogicParams.StandUpDirect = CalculateLeaveSitDownIndex(ChairController.Entity);
				val2.LogicParams.bSitDown = false;
				return;
			}
		}
		Log.Instance.Error((ELogModule)27, (ELogAuthor)43, "[NpcSitOnChairComponent] RoleNpcStandUp执行异常", new ReadOnlySpan<(string, object)>(("instance", (object)(val != null))));
	}

	public void DoSitDownAction(Entity chair)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (chair != null)
		{
			TempVector.Reset();
			MoveComp.SetForceSpeed((IVector)(object)TempVector);
			SceneItemActorComponent component = chair.GetComponent<SceneItemActorComponent>();
			PawnInteractNewComponent component2 = chair.GetComponent<PawnInteractNewComponent>();
			TempVector.DeepCopy(component2.GetInteractPoint());
			Vector tempVector = TempVector;
			tempVector.Z += (double)ActorComp.HalfHeight;
			TempRotator.DeepCopy(component.ActorRotationProxy);
			Rotator tempRotator = TempRotator;
			tempRotator.Yaw += 90f;
			ActorComp.SetInputRotator((IRotator)(object)TempRotator);
			ActorComp.SetActorLocationAndRotation(TempVector.ToUeVector(false), TempRotator.ToUeRotator(), "角色坐下");
		}
	}

	private int CalculateLeaveSitDownIndex(Entity chair)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (chair == null)
		{
			return 0;
		}
		ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)1,
			Context = "[NpcSitOnChairComponent.CalculateLeaveSitDownIndex]"
		});
		TempVector.DeepCopy(ActorComp.InputDirectProxy);
		if (TempVector.IsNearlyZero(9.999999747378752E-05))
		{
			return 0;
		}
		TempVector.Normalize(9.99999993922529E-09);
		IInteractSectorRange sectorRange = chair.GetComponent<PawnInteractNewComponent>().GetInteractController().SectorRange;
		if (TempVector.DotProduct(ActorComp.ActorForwardProxy) > 0.8 || sectorRange == null)
		{
			return 0;
		}
		TempVector.CrossProduct(ActorComp.ActorForwardProxy, TempVector2);
		if (TempVector2.Z >= 0.0)
		{
			if (sectorRange.Begin < -45f)
			{
				return 1;
			}
			return 0;
		}
		if (sectorRange.End > 45f)
		{
			return 2;
		}
		return 0;
	}

	private EChairInteractDirection IsChairCanInteract(Entity sceneItem)
	{
		SceneItemActorComponent component = sceneItem.GetComponent<SceneItemActorComponent>();
		if (component == null)
		{
			return EChairInteractDirection.None;
		}
		ActorComp.ActorLocationProxy.Subtraction(component.ActorLocationProxy, TempVector);
		TempVector.Z = 0.0;
		TempVector.Normalize(9.99999993922529E-09);
		double num = Math.Acos(Math.Clamp(TempVector.DotProduct(component.ActorRightProxy), -1.0, 1.0)) * 57.295780181884766;
		TempVector.CrossProduct(component.ActorRightProxy, TempVector2);
		if (TempVector2.Z < 0.0)
		{
			num *= -1.0;
		}
		if (num >= -50.0 && num <= 50.0)
		{
			return EChairInteractDirection.Forward;
		}
		if (num >= 50.0 && num <= 140.0)
		{
			return EChairInteractDirection.Left;
		}
		if (num >= -140.0 && num <= -50.0)
		{
			return EChairInteractDirection.Right;
		}
		if (num < 0.0)
		{
			num += 360.0;
		}
		if (num >= 140.0 && num <= 220.0)
		{
			return EChairInteractDirection.Backward;
		}
		return EChairInteractDirection.None;
	}

	public void ResetCollision(Entity chair)
	{
		((UPrimitiveComponent)((ACharacter)ActorComp.Actor).CapsuleComponent).SetCollisionResponseToChannel((ECollisionChannel)2, (ECollisionResponse)2);
		if (chair != null)
		{
			SceneItemActorComponent component = chair.GetComponent<SceneItemActorComponent>();
			if (component != null && ((EntityComponent)component).Entity != null)
			{
				IgnoreActorsCollision(component, bCollision: false);
			}
		}
	}

	private void IgnoreCollision(Entity chair)
	{
		SceneItemActorComponent component = chair.GetComponent<SceneItemActorComponent>();
		if (component != null && ((EntityComponent)component).Entity != null)
		{
			IgnoreActorsCollision(component, bCollision: true);
		}
		((UPrimitiveComponent)((ACharacter)ActorComp.Actor).CapsuleComponent).SetCollisionResponseToChannel((ECollisionChannel)2, (ECollisionResponse)0);
	}

	private void IgnoreActorsCollision(SceneItemActorComponent actorComp, bool bCollision)
	{
		int pbDataId = ((EntityComponent)actorComp).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId() ?? 0;
		int? ownerEntity = CreatureModel.Instance.GetOwnerEntity(pbDataId);
		SceneItemActorComponent sceneItemActorComponent = null;
		if (ownerEntity.HasValue)
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(ownerEntity.Value);
			sceneItemActorComponent = ((entityByPbDataId == null || !entityByPbDataId.Valid) ? actorComp : ((Entity)entityByPbDataId.Entity).GetComponent<SceneItemActorComponent>());
		}
		else
		{
			sceneItemActorComponent = actorComp;
		}
		TArray<AActor> val = new TArray<AActor>();
		sceneItemActorComponent.Owner.GetAttachedActors(ref val, true);
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			AActor val2 = val.Get(i);
			TArray<AActor> val3 = new TArray<AActor>();
			val2.GetAttachedActors(ref val3, true);
			int num2 = val3.Num();
			for (int j = 0; j < num2; j++)
			{
				((UPrimitiveComponent)((ACharacter)ActorComp.Actor).CapsuleComponent).IgnoreActorWhenMoving(val3.Get(j), bCollision);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		NpcSitOnChairComponent npcSitOnChairComponent = (NpcSitOnChairComponent)(object)componentTemplate;
		if (npcSitOnChairComponent.ChairNearbyPos != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ChairNearbyPos), "ChairNearbyPos"))
		{
			return false;
		}
		if (npcSitOnChairComponent.TempVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector), "TempVector"))
		{
			return false;
		}
		if (npcSitOnChairComponent.TempVector2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector2), "TempVector2"))
		{
			return false;
		}
		if (npcSitOnChairComponent.TempRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempRotator), "TempRotator"))
		{
			return false;
		}
		if (npcSitOnChairComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (npcSitOnChairComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (npcSitOnChairComponent.PerformComp == null)
		{
			PerformComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PerformComp), "PerformComp"))
		{
			return false;
		}
		if (npcSitOnChairComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		IsRoleNpc = npcSitOnChairComponent.IsRoleNpc;
		PlayingMontage = npcSitOnChairComponent.PlayingMontage;
		MovementMode = npcSitOnChairComponent.MovementMode;
		if (npcSitOnChairComponent.ChairController == null)
		{
			ChairController = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ChairController), "ChairController"))
		{
			return false;
		}
		if (npcSitOnChairComponent.Params == null)
		{
			Params = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Params), "Params"))
		{
			return false;
		}
		if (npcSitOnChairComponent.CloseMoveLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CloseMoveLocation), "CloseMoveLocation"))
		{
			return false;
		}
		IsExecuting = npcSitOnChairComponent.IsExecuting;
		IsAbortRequested = npcSitOnChairComponent.IsAbortRequested;
		FlowId = npcSitOnChairComponent.FlowId;
		MoveHandleId = npcSitOnChairComponent.MoveHandleId;
		IsActorChairCollisionIgnored = npcSitOnChairComponent.IsActorChairCollisionIgnored;
		IsChairPossessed = npcSitOnChairComponent.IsChairPossessed;
		IsChairInteractLocked = npcSitOnChairComponent.IsChairInteractLocked;
		LastChairClientCanInteraction = npcSitOnChairComponent.LastChairClientCanInteraction;
		IsExecuteMoveNearby = npcSitOnChairComponent.IsExecuteMoveNearby;
		IsExecuteMoveClose = npcSitOnChairComponent.IsExecuteMoveClose;
		IsExecuteTurnTo = npcSitOnChairComponent.IsExecuteTurnTo;
		IsExecutePlayMontage = npcSitOnChairComponent.IsExecutePlayMontage;
		IsExecuteMoveAway = npcSitOnChairComponent.IsExecuteMoveAway;
		IsAlignedToChair = npcSitOnChairComponent.IsAlignedToChair;
		PhaseInternal = npcSitOnChairComponent.PhaseInternal;
		LastFinishTime = npcSitOnChairComponent.LastFinishTime;
		StartSitOnChairTime = npcSitOnChairComponent.StartSitOnChairTime;
		StartStandUpTime = npcSitOnChairComponent.StartStandUpTime;
		if (npcSitOnChairComponent.ExitSitTimerHandle == null)
		{
			ExitSitTimerHandle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ExitSitTimerHandle), "ExitSitTimerHandle"))
		{
			return false;
		}
		return true;
	}
}
