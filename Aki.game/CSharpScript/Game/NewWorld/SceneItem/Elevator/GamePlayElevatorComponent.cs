using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Core.Common;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using CSharpScript.Game.Render;
using CSharpScript.Game.Utils;
using CSharpScript.Game.World.Controller;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Elevator;

public class GamePlayElevatorComponent : EntityComponent
{
	private readonly Dictionary<object, HashSet<Action<float>>> AfterElevatorTickHandlers = new Dictionary<object, HashSet<Action<float>>>();

	private readonly List<Action<float>> TempAfterElevatorTickHandlers = new List<Action<float>>();

	private BaseActorComponent? ActorComp;

	private List<AActor>? ActorHitElevator;

	private List<AActor>? ActorOnElevator;

	private string AFMEKey = "";

	private CreatureDataComponent? CreatureDataComp;

	private Nullable CustomLiftBuffType;

	private float CustomTimeScale = 1f;

	private bool EnableCustomTimeScale;

	private int? EntityConfigId;

	private float HoveringTime;

	private float HoverTime;

	private bool IsAnnular;

	private bool IsAutoMove;

	private bool IsDescending;

	private bool? IsInStateChange;

	private bool IsReverseAutoRunning;

	private bool IsSendEventOnArrive;

	private int PendingAutoRunNextFloor;

	private bool PendingAutoRunCircular;

	private int PendingServerTargetFloor;

	private bool PendingServerCircular;

	private int PendingInitTargetFloor;

	private bool PendingInitCircular;

	private UPrimitiveComponent? PrimitiveComp;

	private SceneItemPropertyComponent? PropComp;

	private RangeComponent? RangeComp;

	private GamePlayElevatorPassByNpcHandler? PassByNpcHandler;

	private Vector? SafePosition;

	private EGamePlayElevatorState State;

	private int TargetFloor;

	private Vector? TempLocation;

	private Vector? TempVector;

	private ElevatorContext MoveCtx;

	private IElevatorMoveStrategy MoveStrategy;

	private TimerHandle? DelayMoveTimer;

	public int CurLiftFloor { get; private set; } = 1;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedForceTickInternal => true;

	public override bool NeedChangeTimeDilationInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		object? param = args.GetP1<CreateEntityData>().GetParam<GamePlayElevatorComponent>();
		LiftComponent val = (LiftComponent)((param is LiftComponent) ? param : null);
		if (val == null)
		{
			throw new Exception("创建GamePlayElevatorComponent缺少配置参数");
		}
		PassByNpcHandler = new GamePlayElevatorPassByNpcHandler(((EntityComponent)this).Entity);
		CustomLiftBuffType = val.CustomLiftBuffType;
		TempVector = Vector.Create(0.0, 0.0, 0.0);
		TempLocation = Vector.Create(0.0, 0.0, 0.0);
		ActorHitElevator = new List<AActor>();
		ActorOnElevator = new List<AActor>();
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		EntityConfigId = CreatureDataComp.GetPbDataId();
		AFMEKey = $"Elevator_{EntityConfigId}";
		Vector initLocation = CreatureDataComp.GetInitLocation();
		float initLocationX = ((initLocation.X != 0f) ? initLocation.X : 0f);
		float initLocationY = ((initLocation.Y != 0f) ? initLocation.Y : 0f);
		float initLocationZ = ((initLocation.Z != 0f) ? initLocation.Z : 0f);
		CurLiftFloor = ((CreatureDataComp.LiftFloor <= 0) ? 1 : CreatureDataComp.LiftFloor);
		TargetFloor = 0;
		IsDescending = false;
		IsAutoMove = val.AutoConfig != null;
		IAutoConfig autoConfig = val.AutoConfig;
		IsAnnular = autoConfig != null && autoConfig.IsCircle;
		IsReverseAutoRunning = false;
		PendingAutoRunCircular = false;
		PendingServerCircular = false;
		PendingInitTargetFloor = 0;
		PendingInitCircular = false;
		IAutoConfig autoConfig2 = val.AutoConfig;
		HoverTime = ((autoConfig2 != null) ? autoConfig2.Interval : 0);
		HoveringTime = 0f;
		EnableCustomTimeScale = val.IsAffectedByTimeDilation == true;
		IsSendEventOnArrive = val.IsSendEventOnArrive == true;
		if (IsSendEventOnArrive && IsAutoMove && HoverTime <= 0f)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityConfigId", EntityConfigId);
			buffer[1] = ("IsAnnular", IsAnnular);
			instance.Warn((ELogModule)76, (ELogAuthor)116, "电梯勾选了到达发事件，但自动运行Interval=0永不停靠，事件不会触发", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (val.SafePoint != null)
		{
			SafePosition = Vector.Create((double)val.SafePoint.X.GetValueOrDefault(), (double)val.SafePoint.Y.GetValueOrDefault(), (double)val.SafePoint.Z.GetValueOrDefault());
		}
		ActorComp = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		MoveCtx = new ElevatorContext();
		MoveCtx.ActorComp = ActorComp;
		MoveCtx.Entity = ((EntityComponent)this).Entity;
		MoveCtx.EntityConfigId = EntityConfigId;
		MoveCtx.CurFloor = CurLiftFloor;
		MoveCtx.TargetFloor = TargetFloor;
		MoveCtx.State = State;
		MoveCtx.IsAnnular = IsAnnular;
		MoveCtx.MaxSpeed = val.MaxSpeed;
		MoveCtx.UniformMovement = val.UniformMovement;
		MoveCtx.DelayMoveTime = val.TurnTime;
		if (val.UseFloorSeqMarkMapping == true)
		{
			MoveStrategy = new ElevatorSequenceMoveStrategy();
		}
		else
		{
			MoveStrategy = new ElevatorNormalMoveStrategy();
		}
		MoveStrategy.InitFromConfig(val, MoveCtx, initLocationX, initLocationY, initLocationZ);
		return true;
	}

	protected override bool OnInit()
	{
		MoveStrategy.OnInit();
		return true;
	}

	protected override bool OnStart()
	{
		RangeComp = ((EntityComponent)this).Entity.GetComponent<RangeComponent>();
		if (RangeComp != null)
		{
			RangeComp.AddOnPlayerOverlapCallback(SetPlayerOnElevatorBuff);
			RangeComp.AddOnEntityOverlapCallback(HandleEntityOverlap);
		}
		PropComp = ((EntityComponent)this).Entity.GetComponent<SceneItemPropertyComponent>();
		MoveStrategy.OnStart(() =>
		{
			int pendingInitTargetFloor = PendingInitTargetFloor;
			bool pendingInitCircular = PendingInitCircular;
			PendingInitTargetFloor = 0;
			PendingInitCircular = false;
			if (pendingInitTargetFloor > 0)
			{
				if (pendingInitTargetFloor == CurLiftFloor)
				{
					SyncElevatorStateToServer(pendingInitTargetFloor, isMoving: false);
				}
				else
				{
					MoveToTargetFloor(pendingInitTargetFloor, "InitComplete_PendingServerTargetFloor", pendingInitCircular);
				}
			}
			else
			{
				TryStartAutoMove();
			}
		});
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionLoadCompleted, OnSceneInteractionLoadCompleted);
		return true;
	}

	protected override bool OnClear()
	{
		if (RangeComp != null)
		{
			RangeComp.RemoveOnPlayerOverlapCallback(SetPlayerOnElevatorBuff);
			RangeComp.RemoveOnEntityOverlapCallback(HandleEntityOverlap);
		}
		PassByNpcHandler?.DetachAllNpcs();
		PassByNpcHandler = null;
		if (EventSystem.Instance.HasWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionLoadCompleted, OnSceneInteractionLoadCompleted))
		{
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionLoadCompleted, OnSceneInteractionLoadCompleted);
		}
		EnableAFME();
		ClearStartMoveDelayTimer();
		PendingAutoRunCircular = false;
		PendingServerCircular = false;
		PendingInitTargetFloor = 0;
		PendingInitCircular = false;
		MoveStrategy.OnClear();
		return true;
	}

	protected override void OnChangeTimeDilation(float timeDilation)
	{
		if (EnableCustomTimeScale)
		{
			CustomTimeScale = ((EntityComponent)this).Entity.GetComponent<PawnTimeScaleComponent>()?.CurrentTimeScale ?? 1f;
		}
		if (CustomTimeScale <= 0f)
		{
			MoveStrategy?.OnMovePaused();
		}
	}

	protected override void OnForceTick(float deltaSeconds)
	{
		ForceTickInternal(deltaSeconds);
	}

	private void ForceTickInternal(float deltaSeconds)
	{
		float deltaSeconds2 = deltaSeconds * CustomTimeScale;
		ForceTickElevatorTick(deltaSeconds2);
		ForceTickAfterElevatorTick(deltaSeconds2);
	}

	private void ForceTickElevatorTick(float deltaSeconds)
	{
		if (GetLock())
		{
			MoveStrategy.OnMovePaused();
			return;
		}
		if (State == EGamePlayElevatorState.Hovering)
		{
			MoveStrategy.OnMovePaused();
			TickHovering(deltaSeconds);
			return;
		}
		if (State != EGamePlayElevatorState.Moving && State != EGamePlayElevatorState.MovingPhaseTwo)
		{
			MoveStrategy.OnMovePaused();
			return;
		}
		if (IsDescending && HasEntityBelow())
		{
			MoveStrategy.OnMovePaused();
			return;
		}
		MoveStrategy.TickMove(deltaSeconds);
		MoveStrategy.CheckAndFinishMove(() =>
		{
			OnMoveArrived();
		});
	}

	private void EnterState(EGamePlayElevatorState newState)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("EntityConfigId", EntityConfigId);
		buffer[1] = ("Before", State);
		buffer[2] = ("After", newState);
		instance.Info((ELogModule)76, (ELogAuthor)80, "EnterState", (ReadOnlySpan<(string, object)>)buffer);
		EGamePlayElevatorState state = State;
		State = newState;
		MoveCtx.State = newState;
		switch (newState)
		{
		case EGamePlayElevatorState.Stop:
		case EGamePlayElevatorState.Hovering:
			MoveStrategy.OnMovePaused();
			SetIsMoving(value: false);
			UpdateIsDescending();
			break;
		case EGamePlayElevatorState.Moving:
			if (MoveStrategy is ElevatorNormalMoveStrategy elevatorNormalMoveStrategy)
			{
				elevatorNormalMoveStrategy.SetPathMoveStartTimeStamp(UGameplayStatics.GetTimeSeconds((UObject)(object)ActorComp.Owner));
			}
			EnterMovePhase();
			break;
		case EGamePlayElevatorState.MovingPhaseTwo:
			EnterMovePhase();
			break;
		}
		OnStateChange(state, newState);
	}

	private void ExecuteTeleport()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		EnterState(EGamePlayElevatorState.Teleporting);
		Vector teleportEndPosition = ((ElevatorNormalMoveStrategy)MoveStrategy).GetTeleportEndPosition();
		if (HasPlayerInElevator())
		{
			UniTaskExtension.Finally<bool>(TeleportController.Instance.TeleportElevatorAndPlayerSeparately(new ITeleportContextParam
			{
				ClientReason = "ElevatorTeleportPlayer",
				TargetPosition = teleportEndPosition.ToUeVector(false),
				ElevatorEntity = ((EntityComponent)this).Entity
			}), (Action)(() =>
			{
				EnterState(EGamePlayElevatorState.MovingPhaseTwo);
			}));
		}
		else
		{
			((EntityComponent)this).Entity.GetComponent<BaseActorComponent>().SetActorLocation(teleportEndPosition.ToUeVector(false));
			EnterState(EGamePlayElevatorState.MovingPhaseTwo);
		}
	}

	private void EnterMovePhase()
	{
		SetIsMoving(value: true);
		UpdateIsDescending();
		MoveStrategy.OnEnterMovePhase();
	}

	private void SetIsMoving(bool value)
	{
		if (PropComp != null)
		{
			PropComp.IsMoving = value;
		}
	}

	private void UpdateIsDescending()
	{
		IsDescending = TargetFloor > 0 && TargetFloor < CurLiftFloor;
	}

	private void OnStateChange(EGamePlayElevatorState oldState, EGamePlayElevatorState newState)
	{
		if (oldState == newState)
		{
			return;
		}
		bool flag = ((oldState == EGamePlayElevatorState.Stop || oldState == EGamePlayElevatorState.Hovering) ? true : false);
		bool flag2 = flag;
		if (flag2)
		{
			bool flag3 = (uint)(newState - 1) <= 1u;
			flag2 = flag3;
		}
		if (flag2)
		{
			OnMovingStateChange(isMoving: true);
			return;
		}
		flag2 = (uint)(oldState - 1) <= 1u;
		flag = flag2;
		if (flag)
		{
			bool flag3 = ((newState == EGamePlayElevatorState.Stop || newState == EGamePlayElevatorState.Hovering) ? true : false);
			flag = flag3;
		}
		if (flag)
		{
			OnMovingStateChange(isMoving: false);
		}
	}

	private long GetActiveElevatorBuffId()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)CustomLiftBuffType.GetValueOrDefault() == 1)
		{
			return 640003037L;
		}
		return 640003011L;
	}

	public static bool IsCharacterOnMovingElevator(Entity? entity)
	{
		if (entity == null || !((ObjectBase)entity).Valid)
		{
			return false;
		}
		CharacterBuffComponent component = entity.GetComponent<CharacterBuffComponent>();
		if (component?.GetBuffById(640003011L) == null)
		{
			return component?.GetBuffById(640003037L) != null;
		}
		return true;
	}

	private void OnMovingStateChange(bool isMoving)
	{
		PassByNpcHandler?.HandleMovingStateChange(isMoving);
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj;
		if (baseCharacter == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
			if (characterActorComponent == null)
			{
				obj = null;
			}
			else
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				obj = ((entity != null) ? entity.GetComponent<CharacterBuffComponent>() : null);
			}
		}
		CharacterBuffComponent characterBuffComponent = (CharacterBuffComponent)obj;
		long activeElevatorBuffId = GetActiveElevatorBuffId();
		if (characterBuffComponent != null && HasPlayerInElevator())
		{
			if (isMoving)
			{
				characterBuffComponent.AddBuff(activeElevatorBuffId, new AddBuffParam
				{
					InstigatorId = characterBuffComponent.CreatureDataId,
					Duration = GetRunDuration() + MoveCtx.DelayMoveTime.GetValueOrDefault(),
					Reason = "电梯添加buff"
				});
				EventSystem.Instance.EmitWithTarget(((EntityComponent)characterBuffComponent).Entity, EEventName.ElevatorMove);
			}
			else
			{
				characterBuffComponent.RemoveBuff(activeElevatorBuffId, -1, "电梯移除buff");
			}
		}
		if (ActorHitElevator.Count > 0)
		{
			foreach (AActor item in ActorHitElevator)
			{
				if (ActorOnElevator.IndexOf(item) != -1)
				{
					if (isMoving)
					{
						AttachToElevator(item);
					}
					else
					{
						DetachFromElevator(item);
					}
				}
			}
		}
		if (isMoving)
		{
			DisableAFME();
			if (HasPlayerInElevator())
			{
				DisableMotionBlur();
			}
		}
		else
		{
			EnableAFME();
			if (HasPlayerInElevator())
			{
				EnableMotionBlur();
			}
		}
	}

	private void DisableAFME()
	{
		if (GameSettingsDeviceRender.Instance.IsSupportedAFME)
		{
			GameSettingsDeviceRender.Instance.TemporaryDisableAFME(AFMEKey);
		}
	}

	private void EnableAFME()
	{
		if (GameSettingsDeviceRender.Instance.IsSupportedAFME)
		{
			GameSettingsDeviceRender.Instance.CancelTemporaryDisableAFME(AFMEKey);
		}
	}

	private void DisableMotionBlur()
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.MotionBlur.Amount 0", (APlayerController)null);
	}

	private void EnableMotionBlur()
	{
		GameSettingsManager.Instance.ReApply(EFunction.MOTIONBLUR);
	}

	private void SyncElevatorStateToServer(int floor, bool isMoving)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (!GetLock() && IsInStateChange != true)
		{
			IsInStateChange = true;
			ElevatorState state = (ElevatorState)0;
			if (isMoving)
			{
				state = (ElevatorState)((TargetFloor > CurLiftFloor) ? 1 : 2);
			}
			LevelGamePlayController.Instance.ElevatorStateChangeRequest(((ObjectBase)((EntityComponent)this).Entity).Id, floor, state, HandleStateChangeResponse);
		}
	}

	private void OnMoveArrived()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		ElevatorNormalMoveStrategy elevatorNormalMoveStrategy = ((MoveStrategy is ElevatorNormalMoveStrategy elevatorNormalMoveStrategy2) ? elevatorNormalMoveStrategy2 : null);
		bool flag = elevatorNormalMoveStrategy != null && (int)elevatorNormalMoveStrategy.GetMoveType() == 1;
		if (flag && State == EGamePlayElevatorState.Moving)
		{
			ExecuteTeleport();
			return;
		}
		if (!IsAutoMove && PendingServerTargetFloor == 0)
		{
			SyncElevatorStateToServer(TargetFloor, isMoving: false);
		}
		int num = (CurLiftFloor = TargetFloor);
		MoveCtx.CurFloor = num;
		int num2 = 0;
		bool flag2 = false;
		if (PendingServerTargetFloor > 0)
		{
			if (CurLiftFloor != PendingServerTargetFloor)
			{
				num2 = PendingServerTargetFloor;
				flag2 = PendingServerCircular;
			}
			PendingServerTargetFloor = 0;
			PendingServerCircular = false;
		}
		TargetFloor = 0;
		MoveCtx.TargetFloor = 0;
		if (!IsAutoMove || HoverTime > 0f)
		{
			PassByNpcHandler?.DetachAllNpcs();
		}
		if (IsSendEventOnArrive && (!IsAutoMove || HoverTime > 0f))
		{
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.ElevatorArrived, num);
		}
		if (flag && State == EGamePlayElevatorState.MovingPhaseTwo)
		{
			EnterState(EGamePlayElevatorState.Stop);
			if (num2 > 0)
			{
				MoveToTargetFloor(num2, "TeleportPhaseTwoComplete_PendingServerTargetFloor", flag2);
			}
		}
		else if (IsAutoMove)
		{
			if (num2 <= 0)
			{
				num2 = GetNextTargetFloor();
			}
			if (HoverTime > 0f)
			{
				PendingAutoRunNextFloor = num2;
				PendingAutoRunCircular = flag2;
				EnterState(EGamePlayElevatorState.Hovering);
			}
			else
			{
				MoveToTargetFloor(num2, "AutoRun", flag2);
			}
		}
		else
		{
			EnterState(EGamePlayElevatorState.Stop);
			if (num2 > 0)
			{
				MoveToTargetFloor(num2, "MoveComplete_PendingServerTargetFloor", flag2);
			}
		}
	}

	private bool CheckTargetFloorValid(int targetFloor, bool circular = false)
	{
		if (GetLock())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("EntityConfigId", EntityConfigId);
			buffer[1] = ("CurFloor", CurLiftFloor);
			buffer[2] = ("TargetFloor", targetFloor);
			buffer[3] = ("RunningTargetFloor", TargetFloor);
			buffer[4] = ("State", State);
			instance.Warn((ELogModule)76, (ELogAuthor)80, "CheckTargetFloorValid Failed, Elevator is Locked", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		int floorCount = MoveStrategy.GetFloorCount();
		if (targetFloor < 1 || targetFloor > floorCount)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityConfigId", EntityConfigId);
			buffer2[1] = ("CurFloor", CurLiftFloor);
			buffer2[2] = ("TargetFloor", targetFloor);
			buffer2[3] = ("FloorCount", floorCount);
			buffer2[4] = ("RunningTargetFloor", TargetFloor);
			buffer2[5] = ("State", State);
			instance2.Warn((ELogModule)76, (ELogAuthor)80, "CheckTargetFloorValid Failed, Target Floor Out Of Range", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		if (TargetFloor == targetFloor)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer3 = default;
			buffer3[0] = ("EntityConfigId", EntityConfigId);
			buffer3[1] = ("CurFloor", CurLiftFloor);
			buffer3[2] = ("TargetFloor", targetFloor);
			buffer3[3] = ("FloorCount", floorCount);
			buffer3[4] = ("State", State);
			instance3.Warn((ELogModule)76, (ELogAuthor)80, "CheckTargetFloorValid Failed, Target Floor Already Running", (ReadOnlySpan<(string, object)>)buffer3);
			PendingServerTargetFloor = 0;
			return false;
		}
		if (TargetFloor != 0)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer4 = default;
			buffer4[0] = ("EntityConfigId", EntityConfigId);
			buffer4[1] = ("CurFloor", CurLiftFloor);
			buffer4[2] = ("TargetFloor", targetFloor);
			buffer4[3] = ("RunningTargetFloor", TargetFloor);
			buffer4[4] = ("FloorCount", floorCount);
			buffer4[5] = ("State", State);
			instance4.Warn((ELogModule)76, (ELogAuthor)80, "CheckTargetFloorValid Failed, Elevator Is Running", (ReadOnlySpan<(string, object)>)buffer4);
			PendingServerTargetFloor = targetFloor;
			PendingServerCircular = circular;
			return false;
		}
		return true;
	}

	public bool IsMovingOrTeleporting()
	{
		if (State != EGamePlayElevatorState.Moving && State != EGamePlayElevatorState.MovingPhaseTwo)
		{
			return State == EGamePlayElevatorState.Teleporting;
		}
		return true;
	}

	public ALevelSequenceActor? GetPlayingSequenceActor()
	{
		if (MoveStrategy is ElevatorSequenceMoveStrategy elevatorSequenceMoveStrategy)
		{
			return elevatorSequenceMoveStrategy.GetPlayingSequenceActor();
		}
		return null;
	}

	private void TryStartAutoMove()
	{
		if (IsAutoMove)
		{
			int nextTargetFloor = GetNextTargetFloor();
			MoveToTargetFloor(nextTargetFloor, "AutoMoveStart");
		}
	}

	public void MoveToTargetFloor(int targetFloor, string reason, bool circular = false)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("EntityConfigId", EntityConfigId);
		buffer[1] = ("TargetFloor", targetFloor);
		buffer[2] = ("Reason", reason);
		buffer[3] = ("Circular", circular);
		instance.Info((ELogModule)76, (ELogAuthor)80, "MoveToTargetFloor", (ReadOnlySpan<(string, object)>)buffer);
		if (MoveStrategy is ElevatorSequenceMoveStrategy { IsInitializing: not false })
		{
			PendingInitTargetFloor = targetFloor;
			PendingInitCircular = circular;
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityConfigId", EntityConfigId);
			buffer2[1] = ("TargetFloor", targetFloor);
			buffer2[2] = ("Reason", reason);
			buffer2[3] = ("Circular", circular);
			instance2.Info((ELogModule)76, (ELogAuthor)80, "MoveToTargetFloor 电梯正在初始化, 暂存移动请求", (ReadOnlySpan<(string, object)>)buffer2);
		}
		else if (PrepareMoveToFloor(targetFloor, circular))
		{
			if (MoveStrategy is ElevatorNormalMoveStrategy elevatorNormalMoveStrategy)
			{
				elevatorNormalMoveStrategy.StartMoveByDefault();
			}
			StartPreparedMove(targetFloor, circular);
		}
	}

	public void MoveToTargetFloorByTeleport(int targetFloor, float startOffset, float endOffset, bool needEmitEvent = false, float startEventOffset = 0f)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("EntityConfigId", EntityConfigId);
		buffer[1] = ("TargetFloor", targetFloor);
		instance.Info((ELogModule)76, (ELogAuthor)80, "MoveToTargetFloorByTeleport", (ReadOnlySpan<(string, object)>)buffer);
		if (PrepareMoveToFloor(targetFloor))
		{
			((ElevatorNormalMoveStrategy)MoveStrategy).StartMoveByTeleport(startOffset, endOffset, needEmitEvent, startEventOffset);
			StartPreparedMove(targetFloor);
		}
	}

	public void MoveToTargetFloorByCurve(int targetFloor, string curveName, float duration)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("EntityConfigId", EntityConfigId);
		buffer[1] = ("TargetFloor", targetFloor);
		instance.Info((ELogModule)76, (ELogAuthor)80, "MoveToTargetFloorByPath", (ReadOnlySpan<(string, object)>)buffer);
		if (PrepareMoveToFloor(targetFloor))
		{
			((ElevatorNormalMoveStrategy)MoveStrategy).StartMoveByCurve(curveName, duration);
			StartPreparedMove(targetFloor);
		}
	}

	private bool PrepareMoveToFloor(int targetFloor, bool circular = false)
	{
		if (!CheckTargetFloorValid(targetFloor, circular))
		{
			return false;
		}
		TargetFloor = targetFloor;
		MoveCtx.TargetFloor = targetFloor;
		return true;
	}

	private void StartPreparedMove(int targetFloor, bool circular = false)
	{
		MoveStrategy.PrepareMoveToFloor(() =>
		{
			if (MoveStrategy is ElevatorSequenceMoveStrategy elevatorSequenceMoveStrategy)
			{
				elevatorSequenceMoveStrategy.SetCircularMove(circular);
			}
			StartMoveWithDelay(targetFloor);
		});
	}

	private void StartMoveWithDelay(int targetFloor)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		ClearStartMoveDelayTimer();
		if (MoveCtx.DelayMoveTime.HasValue && MoveCtx.DelayMoveTime.Value != 0f)
		{
			DelayMoveTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				DelayMoveTimer = null;
				DoEnter();
			}), MoveCtx.DelayMoveTime.Value * 1000f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			DoEnter();
		}
		void DoEnter()
		{
			if (!MoveStrategy.OnBeforeEnterMoving())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer = default;
				buffer[0] = ("EntityConfigId", EntityConfigId);
				buffer[1] = ("CurFloor", CurLiftFloor);
				buffer[2] = ("TargetFloor", targetFloor);
				buffer[3] = ("State", State);
				buffer[4] = ("StrategyName", MoveStrategy.GetType().Name);
				instance.Warn((ELogModule)76, (ELogAuthor)80, "StartMoveWithDelay Failed, OnBeforeEnterMoving Returned False", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				EnterState(EGamePlayElevatorState.Moving);
				PostMoveToFloor(targetFloor);
			}
		}
	}

	private void ClearStartMoveDelayTimer()
	{
		if (DelayMoveTimer != null)
		{
			TimerSystem.Instance.Remove(DelayMoveTimer);
			DelayMoveTimer = null;
		}
	}

	private void PostMoveToFloor(int targetFloor)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (IsAutoMove)
		{
			SyncElevatorStateToServer(targetFloor, isMoving: true);
		}
		if (!IsAutoMove)
		{
			TsBaseCharacter baseCharacter = Global.BaseCharacter;
			if (baseCharacter != null)
			{
				Vector actorLocationProxy = baseCharacter.CharacterActorComponent.ActorLocationProxy;
				ElevatorUsedRecord elevatorUsedRecord = new ElevatorUsedRecord();
				elevatorUsedRecord.i_config_id = EntityConfigId?.ToString() ?? "";
				Area value = AreaModel.Instance.AreaInfo.Value;
				elevatorUsedRecord.i_area_id = value.AreaId.ToString();
				elevatorUsedRecord.i_state_id = targetFloor.ToString();
				elevatorUsedRecord.f_player_pos_x = actorLocationProxy.X.ToString("F2");
				elevatorUsedRecord.f_player_pos_y = actorLocationProxy.Y.ToString("F2");
				elevatorUsedRecord.f_player_pos_z = actorLocationProxy.Z.ToString("F2");
				LogController.Instance.LogElevatorUsedPush(elevatorUsedRecord);
			}
		}
	}

	private void TickHovering(float deltaSeconds)
	{
		HoveringTime += deltaSeconds * 0.001f;
		if (HoveringTime > HoverTime)
		{
			HoveringTime = 0f;
			int pendingAutoRunNextFloor = PendingAutoRunNextFloor;
			bool pendingAutoRunCircular = PendingAutoRunCircular;
			PendingAutoRunNextFloor = 0;
			PendingAutoRunCircular = false;
			EnterState(EGamePlayElevatorState.Stop);
			if (pendingAutoRunNextFloor > 0)
			{
				MoveToTargetFloor(pendingAutoRunNextFloor, "HoverFinished", pendingAutoRunCircular);
			}
		}
	}

	private bool GetLock()
	{
		return ((EntityComponent)this).Entity.GetComponent<LevelTagComponent>().HasTag(GameplayTagDefine.EGameplayTagId["关卡.Common.属性.锁定"]);
	}

	private void HandleStateChangeResponse()
	{
		IsInStateChange = false;
	}

	private bool HasEntityBelow()
	{
		if (RangeComp == null)
		{
			return false;
		}
		IEnumerable<KeyValuePair<int, EntityHandle>> entitiesInRangeLocal = RangeComp.GetEntitiesInRangeLocal();
		Dictionary<int, EntityHandle> dictionary = ((entitiesInRangeLocal != null) ? NoLinq.ToDictionary<int, EntityHandle>(entitiesInRangeLocal) : null);
		if (dictionary == null)
		{
			return false;
		}
		bool result = false;
		foreach (EntityHandle value in dictionary.Values)
		{
			if (value == null || !value.Valid || (object)value.Entity == ((EntityComponent)this).Entity)
			{
				continue;
			}
			Vector val = ((Entity)value.Entity).GetComponent<BaseActorComponent>()?.ActorLocationProxy;
			bool? flag = ((Entity)value.Entity).GetComponent<BaseActorComponent>()?.HasMesh();
			long? num = ((Entity)value.Entity).GetComponent<CreatureDataComponent>()?.GetSummonerId();
			bool flag2 = num.HasValue && num != 0;
			Vector val2 = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>()?.ActorLocationProxy;
			if (flag != true || val == null || !(val.Z < val2.Z - 100.0) || flag2)
			{
				continue;
			}
			WorldEntity? entity = value.Entity;
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			if ((object)entity == ((baseCharacter != null) ? ((EntityComponent)baseCharacter.CharacterActorComponent).Entity : null))
			{
				WorldEntity? entity2 = value.Entity;
				if (entity2 != null)
				{
					((Entity)entity2).GetComponent<CharacterManipulateComponent>()?.StopManipulate();
				}
			}
			SetEntitySafePos((Entity)(object)value.Entity);
			result = true;
		}
		return result;
	}

	private void SetEntitySafePos(Entity entity)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		Vector val = entity.GetComponent<BaseActorComponent>()?.ActorLocationProxy;
		Vector actorLocationProxy = ActorComp.ActorLocationProxy;
		if (val == null || actorLocationProxy == null)
		{
			return;
		}
		if (SafePosition != null)
		{
			BaseActorComponent component = entity.GetComponent<BaseActorComponent>();
			float radius = component.GetRadius();
			Vector val2 = Vector.Create(actorLocationProxy.X + SafePosition.X, actorLocationProxy.Y + SafePosition.Y, actorLocationProxy.Z + SafePosition.Z + (double)radius);
			CharacterActorComponent component2 = entity.GetComponent<CharacterActorComponent>();
			if (component2 != null)
			{
				int handle = component.DisableCollision("[GamePlayElevatorComponent.SetEntitySafePos]");
				component2.TeleportAndFindStandLocation(val2);
				component.EnableCollision(handle);
			}
			else
			{
				component.SetActorLocation(val2.ToUeVector(false), ((object)this).GetType().Name, sweep: false);
			}
			return;
		}
		actorLocationProxy.Subtraction(val, TempVector);
		TempVector.Z = 0.0;
		BaseActorComponent component3 = entity.GetComponent<BaseActorComponent>();
		int num = 3;
		for (int i = 0; i <= num; i++)
		{
			TempLocation.X = val.X + TempVector.X * (double)((float)i / (float)num);
			TempLocation.Y = val.Y + TempVector.Y * (double)((float)i / (float)num);
			TempLocation.Z = val.Z;
			var (flag, val3) = TraceUtils.LineTraceWithLocation(TempLocation, 2000f, 0f);
			if (flag && !val3.bStartPenetrating)
			{
				Vector commonHitLocation = TraceElementModel.Instance.CommonHitLocation;
				TraceElementCommon.Instance.GetImpactPoint(val3, 0, (IVector)(object)commonHitLocation);
				float radius2 = component3.GetRadius();
				commonHitLocation.Z += (double)radius2;
				CharacterActorComponent component4 = entity.GetComponent<CharacterActorComponent>();
				if (component4 != null)
				{
					int handle2 = component3.DisableCollision("[GamePlayElevatorComponent.SetEntitySafePos]");
					component4.TeleportAndFindStandLocation(commonHitLocation);
					component3.EnableCollision(handle2);
				}
				else
				{
					entity.GetComponent<SceneItemManipulatableComponent>()?.TryEnableTick(enablePhysics: true);
					component3.SetActorLocation(commonHitLocation.ToUeVector(false), ((object)this).GetType().Name, sweep: false);
				}
				break;
			}
		}
	}

	private bool HasPlayerInElevator()
	{
		if (RangeComp == null)
		{
			return false;
		}
		int entityId = -1;
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter != null)
		{
			entityId = ((ObjectBase)((EntityComponent)baseCharacter.CharacterActorComponent).Entity).Id;
		}
		return RangeComp.IsEntityInRange(entityId);
	}

	private void HandleEntityOverlap(bool isEnter, EntityHandle handle)
	{
		WorldEntity entity = handle.Entity;
		if (entity == null)
		{
			return;
		}
		if (((Entity)entity).GetComponent<SceneItemManipulatableComponent>() != null)
		{
			BaseActorComponent component = ((Entity)entity).GetComponent<BaseActorComponent>();
			int num = ActorOnElevator.IndexOf(component.Owner);
			if (isEnter)
			{
				if (num == -1)
				{
					ActorOnElevator.Add(component.Owner);
				}
			}
			else if (num != -1)
			{
				ActorOnElevator.RemoveAt(num);
			}
			num = ActorHitElevator.IndexOf(component.Owner);
			if (num != -1)
			{
				ActorHitElevator.RemoveAt(num);
			}
		}
		PassByNpcHandler?.HandleOverlap(isEnter, handle);
	}

	private void SetPlayerOnElevatorBuff(bool isEnter)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (!IsMovingOrTeleporting())
		{
			return;
		}
		long activeElevatorBuffId = GetActiveElevatorBuffId();
		CharacterBuffComponent characterBuffComponent = null;
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null)
		{
			return;
		}
		characterBuffComponent = ((EntityComponent)baseCharacter.CharacterActorComponent).Entity.GetComponent<CharacterBuffComponent>();
		if (characterBuffComponent == null)
		{
			return;
		}
		if (isEnter)
		{
			double z = ((AActor)baseCharacter).D_K2_GetActorLocation().Z;
			double z2 = ActorComp.ActorLocationProxy.Z;
			if (z > z2)
			{
				characterBuffComponent.AddBuff(activeElevatorBuffId, new AddBuffParam
				{
					InstigatorId = characterBuffComponent.CreatureDataId,
					Duration = GetRunDuration(),
					Reason = "电梯添加buff"
				});
				EventSystem.Instance.EmitWithTarget(((EntityComponent)characterBuffComponent).Entity, EEventName.ElevatorMove);
				DisableMotionBlur();
			}
		}
		else
		{
			characterBuffComponent.RemoveBuff(activeElevatorBuffId, -1, "电梯移除buff");
			EnableMotionBlur();
		}
	}

	private float GetRunDuration()
	{
		return MoveStrategy.GetMoveDuration();
	}

	private int GetNextTargetFloor()
	{
		int floorCount = MoveStrategy.GetFloorCount();
		if (floorCount == 0)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)80, "GetNextTargetFloor 楼层列表为空", new ReadOnlySpan<(string, object)>(("EntityConfigId", (object)EntityConfigId)));
			return CurLiftFloor;
		}
		int num = CurLiftFloor - 1;
		if (num < 0 || num >= floorCount)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityConfigId", EntityConfigId);
			buffer[1] = ("CurFloor", CurLiftFloor);
			instance.Error((ELogModule)76, (ELogAuthor)80, "GetNextTargetFloor 当前楼层索引越界", (ReadOnlySpan<(string, object)>)buffer);
			return 1;
		}
		int num2 = (IsReverseAutoRunning ? (num - 1) : (num + 1));
		if (IsAnnular)
		{
			if (num2 >= floorCount)
			{
				num2 = 0;
			}
			else if (num2 < 0)
			{
				num2 = floorCount - 1;
			}
		}
		else if (num2 >= floorCount)
		{
			num2 = num - 1;
			IsReverseAutoRunning = true;
		}
		else if (num2 < 0)
		{
			num2 = num + 1;
			IsReverseAutoRunning = false;
		}
		return num2 + 1;
	}

	private void OnManipulatableSceneItemHit(AActor? selfActor, AActor? otherActor, FVector normalImpulse, FHitResult hit)
	{
		EntityHandle entityByActor = ActorUtils.GetEntityByActor(otherActor);
		if (entityByActor != null && ((Entity)entityByActor.Entity).GetComponent<SceneItemManipulatableComponent>() != null && ActorHitElevator.IndexOf(otherActor) == -1)
		{
			if (IsMovingOrTeleporting() && ActorOnElevator.IndexOf(otherActor) != -1)
			{
				AttachToElevator(otherActor);
			}
			ActorHitElevator.Add(otherActor);
		}
	}

	protected void OnSceneInteractionLoadCompleted()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		SceneItemActorComponent component = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		AActor mainCollisionActor = SceneInteractionManager.Get().GetMainCollisionActor(component.GetSceneInteractionLevelHandleId());
		UActorComponent obj = ((mainCollisionActor != null) ? mainCollisionActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UPrimitiveComponent.StaticClass())) : null);
		PrimitiveComp = (UPrimitiveComponent?)(object)((obj is UPrimitiveComponent) ? obj : null);
		if (PrimitiveComp != null)
		{
			mainCollisionActor.OnActorHit.Add((Action<AActor, AActor, FVector, FHitResult>)OnManipulatableSceneItemHit);
			PrimitiveComp.SetNotifyRigidBodyCollision(true);
		}
	}

	private void AttachToElevator(AActor actor)
	{
		EntityHandle entityByActor = ActorUtils.GetEntityByActor(actor);
		if (entityByActor != null)
		{
			SceneItemManipulatableComponent component = ((Entity)entityByActor.Entity).GetComponent<SceneItemManipulatableComponent>();
			if (component != null)
			{
				component.TryDisableTick("[GamePlayElevator.AttachToElevator] 上电梯关闭Tick");
				SceneItemActorComponent component2 = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
				AttachToActorController.Instance.AttachToActor(actor, component2.Owner, EDetachType.DestroyExternal, "GamePlayElevatorComponent.AttachToElevator", null, (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, bWeldSimulatedBodies: false);
			}
		}
	}

	private void DetachFromElevator(AActor actor)
	{
		AttachToActorController.Instance.DetachActor(actor, destroy: false, "GamePlayElevatorComponent.DetachFromElevator", (EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
		EntityHandle entityByActor = ActorUtils.GetEntityByActor(actor);
		if (entityByActor != null)
		{
			((Entity)entityByActor.Entity).GetComponent<SceneItemManipulatableComponent>()?.TryEnableTick(enablePhysics: true);
		}
	}

	public void RegisterAfterElevatorTickHandler(object key, Action<float> tickHandler)
	{
		if (!AfterElevatorTickHandlers.TryGetValue(key, out HashSet<Action<float>> value))
		{
			value = new HashSet<Action<float>>();
			AfterElevatorTickHandlers[key] = value;
		}
		value.Add(tickHandler);
	}

	public void UnRegisterAfterElevatorTickHandlers(object key)
	{
		AfterElevatorTickHandlers.Remove(key);
	}

	private void ForceTickAfterElevatorTick(float deltaSeconds)
	{
		TempAfterElevatorTickHandlers.Clear();
		foreach (HashSet<Action<float>> value in AfterElevatorTickHandlers.Values)
		{
			TempAfterElevatorTickHandlers.AddRange(value);
		}
		foreach (Action<float> tempAfterElevatorTickHandler in TempAfterElevatorTickHandlers)
		{
			tempAfterElevatorTickHandler?.Invoke(deltaSeconds);
		}
		TempAfterElevatorTickHandlers.Clear();
	}

	protected override void OnActivate()
	{
		if (!Info.Instance.EnableForceTick && ((EntityComponent)this).Active)
		{
			ComponentForceTickController.Instance.RegisterPreMoveTick((EntityComponent)(object)this, ForceTickInternal);
		}
	}

	protected override void OnEnable()
	{
		if (!Info.Instance.EnableForceTick)
		{
			Entity entity = ((EntityComponent)this).Entity;
			if (entity != null && entity.IsInit)
			{
				ComponentForceTickController.Instance.RegisterPreMoveTick((EntityComponent)(object)this, ForceTickInternal);
			}
		}
	}

	protected override bool OnEnd()
	{
		MoveStrategy?.OnMovePaused();
		PassByNpcHandler?.DetachAllNpcs();
		if (!Info.Instance.EnableForceTick)
		{
			ComponentForceTickController.Instance.UnregisterPreMoveTick((EntityComponent)(object)this);
		}
		return true;
	}

	protected override void OnDisable(string reason)
	{
		MoveStrategy?.OnMovePaused();
		if (!Info.Instance.EnableForceTick)
		{
			ComponentForceTickController.Instance.UnregisterPreMoveTick((EntityComponent)(object)this);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		GamePlayElevatorComponent gamePlayElevatorComponent = (GamePlayElevatorComponent)(object)componentTemplate;
		if (gamePlayElevatorComponent.AfterElevatorTickHandlers != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AfterElevatorTickHandlers), "AfterElevatorTickHandlers"))
		{
			return false;
		}
		if (gamePlayElevatorComponent.TempAfterElevatorTickHandlers != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempAfterElevatorTickHandlers), "TempAfterElevatorTickHandlers"))
		{
			return false;
		}
		if (gamePlayElevatorComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (gamePlayElevatorComponent.ActorHitElevator == null)
		{
			ActorHitElevator = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorHitElevator), "ActorHitElevator"))
		{
			return false;
		}
		if (gamePlayElevatorComponent.ActorOnElevator == null)
		{
			ActorOnElevator = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorOnElevator), "ActorOnElevator"))
		{
			return false;
		}
		AFMEKey = gamePlayElevatorComponent.AFMEKey;
		if (gamePlayElevatorComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		CustomLiftBuffType = gamePlayElevatorComponent.CustomLiftBuffType;
		CustomTimeScale = gamePlayElevatorComponent.CustomTimeScale;
		EnableCustomTimeScale = gamePlayElevatorComponent.EnableCustomTimeScale;
		EntityConfigId = gamePlayElevatorComponent.EntityConfigId;
		HoveringTime = gamePlayElevatorComponent.HoveringTime;
		HoverTime = gamePlayElevatorComponent.HoverTime;
		IsAnnular = gamePlayElevatorComponent.IsAnnular;
		IsAutoMove = gamePlayElevatorComponent.IsAutoMove;
		IsDescending = gamePlayElevatorComponent.IsDescending;
		IsInStateChange = gamePlayElevatorComponent.IsInStateChange;
		IsReverseAutoRunning = gamePlayElevatorComponent.IsReverseAutoRunning;
		IsSendEventOnArrive = gamePlayElevatorComponent.IsSendEventOnArrive;
		PendingAutoRunNextFloor = gamePlayElevatorComponent.PendingAutoRunNextFloor;
		PendingAutoRunCircular = gamePlayElevatorComponent.PendingAutoRunCircular;
		PendingServerTargetFloor = gamePlayElevatorComponent.PendingServerTargetFloor;
		PendingServerCircular = gamePlayElevatorComponent.PendingServerCircular;
		PendingInitTargetFloor = gamePlayElevatorComponent.PendingInitTargetFloor;
		PendingInitCircular = gamePlayElevatorComponent.PendingInitCircular;
		if (gamePlayElevatorComponent.PrimitiveComp == null)
		{
			PrimitiveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PrimitiveComp), "PrimitiveComp"))
		{
			return false;
		}
		if (gamePlayElevatorComponent.PropComp == null)
		{
			PropComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PropComp), "PropComp"))
		{
			return false;
		}
		if (gamePlayElevatorComponent.RangeComp == null)
		{
			RangeComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RangeComp), "RangeComp"))
		{
			return false;
		}
		if (gamePlayElevatorComponent.PassByNpcHandler == null)
		{
			PassByNpcHandler = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PassByNpcHandler), "PassByNpcHandler"))
		{
			return false;
		}
		if (gamePlayElevatorComponent.SafePosition == null)
		{
			SafePosition = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SafePosition), "SafePosition"))
		{
			return false;
		}
		State = gamePlayElevatorComponent.State;
		TargetFloor = gamePlayElevatorComponent.TargetFloor;
		if (gamePlayElevatorComponent.TempLocation == null)
		{
			TempLocation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempLocation), "TempLocation"))
		{
			return false;
		}
		if (gamePlayElevatorComponent.TempVector == null)
		{
			TempVector = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector), "TempVector"))
		{
			return false;
		}
		CurLiftFloor = gamePlayElevatorComponent.CurLiftFloor;
		if (gamePlayElevatorComponent.MoveCtx == null)
		{
			MoveCtx = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveCtx), "MoveCtx"))
		{
			return false;
		}
		if (gamePlayElevatorComponent.MoveStrategy == null)
		{
			MoveStrategy = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveStrategy), "MoveStrategy"))
		{
			return false;
		}
		if (gamePlayElevatorComponent.DelayMoveTimer == null)
		{
			DelayMoveTimer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DelayMoveTimer), "DelayMoveTimer"))
		{
			return false;
		}
		return true;
	}
}
