using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.NewWorld.Pawn.Controllers;
using UnrealEngine;

public class NpcPerformIdleState(EntityHandle owner, ENpcPerformState state, StateMachine<EntityHandle, ENpcPerformState>? stateMachine = null) : NpcPerformBaseState(owner, state, stateMachine)
{
	private const int IDLE_MONTAGE_CD_MIN = 2;

	private const int IDLE_MONTAGE_CD_MAX = 4;

	private const int INITIAL_IDLE_MONTAGE_CD_MIN = 0;

	private const int INITIAL_IDLE_MONTAGE_CD_MAX = 10;

	private const float IMMEDIATE_PLAY_PROBABILITY = 0.1f;

	private const float ALERT_TURN_SPEED = 20000f;

	private bool InitialMontageEnd;

	private double InitializationCd = -0.0;

	private double InitializationTimeStamp = -0.0;

	private double IdleMontageCd = -0.0;

	private double IdleMontageTimeStamp = -0.0;

	private bool AnyIdleMontageStart;

	private bool AnyIdleMontagePlaying;

	private bool LoopForever;

	private NpcStandbyShowInfo? LoopMontageInfo;

	private UAnimMontage? MontagePlaying;

	private string? MontagePlayingPath;

	private List<NpcStandbyShowInfo>? MontageQueue;

	private ENpcStandbyShowFinitelyPlayMode PlayQueueMode;

	private int PlayIndex;

	private bool StoppingIdleMontage;

	private bool ImmediatePlay;

	private bool NoIdleConfig;

	private int? InteractEntityId;

	private EntityHandle? InteractEntity;

	private bool HasFixInteractPos;

	private NpcWaitEntityTaskController? WaitEntityTaskController;

	private BaseMoveComponent? MoveCompInternal;

	private bool CanSense;

	private bool CanAlert;

	private bool AiRequestWaiting;

	private Entity? EventEntity;

	public BaseMoveComponent? NpcMoveComp
	{
		get
		{
			return MoveCompInternal;
		}
		set
		{
			MoveCompInternal = value;
		}
	}

	public override bool CanChangeFrom(ENpcPerformState fromState)
	{
		return fromState != ENpcPerformState.Destroy;
	}

	protected override void OnCreate(IEntityArgs? args)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		base.OnCreate(args);
		NpcPerformComponent p = args.GetP1<NpcPerformComponent>();
		if (((p != null) ? p.ShowOnStandby : null) == null)
		{
			NoIdleConfig = true;
		}
		else if ((int)p.ShowOnStandby.Type == 1)
		{
			LoopForever = true;
			LoopMontageInfo = new NpcStandbyShowInfo(OneOf<INpcStandbyShowFinitelyInfo, INpcStandbyShowLooply, INpcStandbySit>.op_Implicit((INpcStandbyShowLooply)p.ShowOnStandby));
			INpcStandbyShowMode showOnStandby = p.ShowOnStandby;
			INpcStandbyShowMode obj = ((showOnStandby is INpcStandbyShowLooply) ? showOnStandby : null);
			object obj2;
			if (obj == null)
			{
				obj2 = null;
			}
			else
			{
				IIgnoreEntityIdsCollision ignoreEntityCollision = ((INpcStandbyShowLooply)obj).IgnoreEntityCollision;
				obj2 = ((ignoreEntityCollision != null) ? ignoreEntityCollision.EntityIds : null);
			}
			if (obj2 != null)
			{
				WaitEntityTaskController = new NpcWaitEntityTaskController((Entity)(object)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity);
				NpcWaitEntityTaskController? waitEntityTaskController = WaitEntityTaskController;
				INpcStandbyShowMode showOnStandby2 = p.ShowOnStandby;
				waitEntityTaskController.AddTask(((INpcStandbyShowLooply)((showOnStandby2 is INpcStandbyShowLooply) ? showOnStandby2 : null)).IgnoreEntityCollision.EntityIds, ETaskType.IgnoreCollision);
			}
		}
		else if ((int)p.ShowOnStandby.Type == 2)
		{
			LoopForever = true;
			LoopMontageInfo = new NpcStandbyShowInfo(OneOf<INpcStandbyShowFinitelyInfo, INpcStandbyShowLooply, INpcStandbySit>.op_Implicit((INpcStandbySit)p.ShowOnStandby));
			INpcStandbyShowMode showOnStandby3 = p.ShowOnStandby;
			InteractEntityId = ((INpcStandbySit)((showOnStandby3 is INpcStandbySit) ? showOnStandby3 : null)).PosEntityId;
		}
		else
		{
			if ((int)p.ShowOnStandby.Type != 0)
			{
				return;
			}
			MontageQueue = new List<NpcStandbyShowInfo>();
			INpcStandbyShowMode showOnStandby4 = p.ShowOnStandby;
			foreach (INpcStandbyShowFinitelyInfo montage in ((INpcStandbyShowFinitely)((showOnStandby4 is INpcStandbyShowFinitely) ? showOnStandby4 : null)).Montages)
			{
				MontageQueue.Add(new NpcStandbyShowInfo(OneOf<INpcStandbyShowFinitelyInfo, INpcStandbyShowLooply, INpcStandbySit>.op_Implicit(montage)));
			}
			INpcStandbyShowMode showOnStandby5 = p.ShowOnStandby;
			PlayQueueMode = ((INpcStandbyShowFinitely)((showOnStandby5 is INpcStandbyShowFinitely) ? showOnStandby5 : null)).PlayMode;
			float num = (float)new Random().NextDouble();
			ImmediatePlay = num < 0.1f;
		}
	}

	protected void StartFromBornState()
	{
		InitAiConfig();
		AddEvents();
		if (NoIdleConfig)
		{
			return;
		}
		WaitEntityTaskController?.RunTask();
		CommonNpcPerformComponent component = ((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<CommonNpcPerformComponent>();
		if ((component != null && component.IsInPlot) || AiRequestWaiting)
		{
			return;
		}
		BaseMoveComponent? moveCompInternal = MoveCompInternal;
		if (moveCompInternal == null || !moveCompInternal.IsMoving)
		{
			if (LoopForever)
			{
				PlayIdleMontage(fromLoop: true);
				return;
			}
			InitializationCd = (ImmediatePlay ? 0.0 : MathUtils.Instance.GetRandomRange(0.0, 10.0));
			InitializationTimeStamp = Time.Instance.WorldTimeSeconds;
		}
	}

	protected override void OnEnter(ENpcPerformState? lastState)
	{
		if (lastState == ENpcPerformState.Born)
		{
			StartFromBornState();
			return;
		}
		CommonNpcPerformComponent component = ((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<CommonNpcPerformComponent>();
		component?.ResumeAi("NpcPerformIdleState");
		AddEvents();
		if (NoIdleConfig)
		{
			return;
		}
		InitialMontageEnd = true;
		ResetIdleMontageCd();
		if ((component == null || !component.IsInPlot) && !AiRequestWaiting && !InteractRequestWaiting)
		{
			BaseMoveComponent? moveCompInternal = MoveCompInternal;
			if (moveCompInternal != null && moveCompInternal.IsMoving)
			{
				StopPlayingMontage();
			}
			else if (LoopForever)
			{
				PlayIdleMontage();
			}
		}
	}

	private bool CheckIdleCd()
	{
		return Time.Instance.WorldTimeSeconds > IdleMontageCd + IdleMontageTimeStamp;
	}

	protected override void OnUpdate(float delta)
	{
		if (NoIdleConfig)
		{
			return;
		}
		HandleLeisureInteractBegin();
		CommonNpcPerformComponent component = ((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<CommonNpcPerformComponent>();
		if ((component != null && component.IsInPlot) || AiRequestWaiting || InteractRequestWaiting)
		{
			return;
		}
		BaseMoveComponent? moveCompInternal = MoveCompInternal;
		if (moveCompInternal == null || !moveCompInternal.IsMoving)
		{
			BaseMoveComponent? moveCompInternal2 = MoveCompInternal;
			if (moveCompInternal2 == null || !moveCompInternal2.IsMovingToLocation())
			{
				if (LoopForever && !string.IsNullOrEmpty(MontagePlayingPath) && MontagePlayingPath != LoopMontageInfo.MontagePath)
				{
					StopPlayingMontage();
				}
				else
				{
					if (AnyIdleMontageStart || AnyIdleMontagePlaying)
					{
						return;
					}
					if (!InitialMontageEnd)
					{
						if (ImmediatePlay || Time.Instance.WorldTimeSeconds > InitializationTimeStamp + InitializationCd)
						{
							PlayIdleMontage(ImmediatePlay);
						}
					}
					else if (CheckIdleCd())
					{
						PlayIdleMontage();
					}
				}
				return;
			}
		}
		StopPlayingMontage();
	}

	protected override void OnExit(ENpcPerformState nextState)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		if (nextState != ENpcPerformState.Destroy)
		{
			StopPlayingMontage();
		}
		RemoveEvents();
		EntityHandle owner = ((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner;
		object obj;
		if (owner == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = owner.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterDriveVehicleComponent>() : null);
		}
		CharacterDriveVehicleComponent characterDriveVehicleComponent = (CharacterDriveVehicleComponent)obj;
		if (nextState != ENpcPerformState.RideVehicle || characterDriveVehicleComponent == null || (int)characterDriveVehicleComponent.VehicleType.GetValueOrDefault() != 9)
		{
			((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<CommonNpcPerformComponent>()?.PauseAi("NpcPerformIdleState");
		}
	}

	protected override void OnDestroy()
	{
		HandleLeisureInteractEnd();
		WaitEntityTaskController?.Dispose();
		WaitEntityTaskController = null;
		MoveCompInternal = null;
		RemoveEvents();
	}

	private void HandleLeisureInteractBegin()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		if (!InteractEntityId.HasValue || HasFixInteractPos)
		{
			return;
		}
		InteractEntity = CreatureModel.Instance.GetEntityByPbDataId(InteractEntityId.Value);
		if (InteractEntity != null && ((Entity)InteractEntity.Entity).GetComponent<PawnInteractNewComponent>()?.GetSubEntityInteractLogicController() is PawnChairController pawnChairController && pawnChairController.IsSceneInteractionLoadCompleted())
		{
			HasFixInteractPos = true;
			WorldEntity entity = ((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity;
			pawnChairController.Possess((Entity)(object)entity);
			pawnChairController.IgnoreCollision();
			BaseCharacterComponent component = ((Entity)entity).GetComponent<BaseCharacterComponent>();
			component.CreatureData.GetPbDataId();
			Vector sitLocation = pawnChairController.GetSitLocation();
			Vector forwardDirection = pawnChairController.GetForwardDirection();
			Rotator val = Rotator.Create();
			forwardDirection.ToOrientationRotator((IRotator)(object)val);
			component.SetActorLocationAndRotation(sitLocation.ToUeVector(false), val.ToUeRotator(), "Npc椅子交互位置修正");
			if (component is CharacterActorComponent characterActorComponent)
			{
				characterActorComponent.SetInputRotator((IRotator)(object)val);
			}
			TurnActionController?.UpdateDefaultDirect(forwardDirection);
		}
	}

	private void HandleLeisureInteractEnd()
	{
		if (InteractEntityId.HasValue)
		{
			InteractEntity = CreatureModel.Instance.GetEntityByPbDataId(InteractEntityId.Value);
			if (InteractEntity != null && ((Entity)InteractEntity.Entity).GetComponent<PawnInteractNewComponent>()?.GetSubEntityInteractLogicController() is PawnChairController pawnChairController && pawnChairController.IsSceneInteractionLoadCompleted())
			{
				pawnChairController.UnPossess((Entity)(object)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity);
				pawnChairController.ResetCollision();
			}
		}
	}

	private void PlayIdleMontage(bool fromLoop = false)
	{
		if (AnyIdleMontageStart || AnyIdleMontagePlaying)
		{
			return;
		}
		CommonNpcPerformComponent performComp = ((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<CommonNpcPerformComponent>();
		NpcStandbyShowInfo montageInfo = (LoopForever ? LoopMontageInfo : GetMontageToPlay());
		if (montageInfo == null || string.IsNullOrEmpty(montageInfo.MontagePath) || montageInfo.MontagePath == "Empty")
		{
			return;
		}
		string montagePath = montageInfo.MontagePath;
		int? montageExpressionId = montageInfo.ExpressionId;
		AnyIdleMontageStart = true;
		if (LoopMontageInfo != null)
		{
			performComp.AnyIdleLoopMontagePlaying = true;
		}
		ResourceSystem.Instance.LoadAsync<UAnimMontage>(montagePath, (Action<UAnimMontage, string>)((UAnimMontage? asset, string path) =>
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			EntityHandle owner = ((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner;
			if (owner != null && owner.Valid)
			{
				if (asset == null || !((UnrealObject)asset).IsValid())
				{
					AnyIdleMontageStart = false;
					performComp.AnyIdleLoopMontagePlaying = false;
				}
				else
				{
					CommonNpcPerformComponent commonNpcPerformComponent = performComp;
					if (commonNpcPerformComponent == null || commonNpcPerformComponent.GetCurrentState() != ENpcPerformState.Idle)
					{
						AnyIdleMontageStart = false;
						performComp.AnyIdleLoopMontagePlaying = false;
					}
					else
					{
						float sequenceLength = ((UAnimSequenceBase)asset).SequenceLength;
						Nullable inSectionToStartMontageAt = (fromLoop ? new Nullable(CharacterNameDefines.Instance.LOOP_SECTION) : ((Nullable)null));
						bool value = LoopForever || montageInfo.Time == -1f || montageInfo.Time > sequenceLength;
						float? duration = ((!LoopForever && montageInfo.Time > 0f) ? new float?(montageInfo.Time * 1000f) : ((float?)null));
						MontagePlaying = asset;
						MontagePlayingPath = path;
						AnyIdleMontagePlaying = true;
						PlayMontage(new IPlayMontageParam
						{
							MontageAsset = asset,
							AnimStateParam = montageInfo.State,
							IsLoop = value,
							Duration = duration,
							InSectionToStartMontageAt = inSectionToStartMontageAt,
							OnEndCallback = OnIdleMontageEnded,
							OnPlayCallback = OnIdleMontagePlay
						});
					}
				}
			}
		}), 100, "js_undefined");
		void OnIdleMontagePlay(UAnimMontage? montage)
		{
			if (montage != null && ((UnrealObject)montage).IsValid())
			{
				performComp.ExpressionController.ChangeFaceForExpression(montage, montageExpressionId);
				if (montageInfo.NoBlendIn)
				{
					BaseAnimationComponent? animComp = AnimComp;
					if (animComp != null)
					{
						UAnimInstance? mainAnimInstance = animComp.MainAnimInstance;
						if (((mainAnimInstance != null) ? new bool?(((UnrealObject)mainAnimInstance).IsValid()) : ((bool?)null)) == true)
						{
							AnimComp.MainAnimInstance.ForceSetCurrentMontageBlendTime(0f, (UAnimMontage)null);
						}
					}
				}
			}
		}
	}

	private void StopPlayingMontage(bool immediately = false)
	{
		if ((AnyIdleMontageStart || AnyIdleMontagePlaying) && !StoppingIdleMontage)
		{
			StoppingIdleMontage = true;
			StopMontage(new IStopMontageParam
			{
				Method = (immediately ? EStopMethod.JumpToEndSection : EStopMethod.WaitLoopToEnd),
				Montage = MontagePlaying
			});
		}
	}

	private void ForceStop()
	{
		if (AnyIdleMontageStart || AnyIdleMontagePlaying)
		{
			StoppingIdleMontage = true;
			StopMontage(new IStopMontageParam
			{
				Method = EStopMethod.BlendOut,
				BlendOutTime = 0.1f,
				Montage = MontagePlaying
			});
		}
	}

	private void ForceStopWithBlendOut()
	{
		StoppingIdleMontage = true;
		StopMontage(new IStopMontageParam
		{
			Method = EStopMethod.BlendOut,
			BlendOutTime = 0.5f,
			Montage = MontagePlaying
		});
	}

	private void OnIdleMontageEnded(UAnimMontage? montage, bool bInterrupted)
	{
		InitialMontageEnd = true;
		AnyIdleMontageStart = false;
		AnyIdleMontagePlaying = false;
		MontagePlaying = null;
		MontagePlayingPath = null;
		StoppingIdleMontage = false;
		ResetIdleMontageCd();
		((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<CommonNpcPerformComponent>().AnyIdleLoopMontagePlaying = false;
	}

	private void ResetIdleMontageCd()
	{
		IdleMontageCd = MathUtils.Instance.GetRandomRange(2.0, 4.0);
		IdleMontageTimeStamp = Time.Instance.WorldTimeSeconds;
	}

	private NpcStandbyShowInfo? GetMontageToPlay()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		if (MontageQueue == null || MontageQueue.Count == 0)
		{
			return null;
		}
		ENpcStandbyShowFinitelyPlayMode playQueueMode = PlayQueueMode;
		if ((int)playQueueMode != 0)
		{
			if ((int)playQueueMode == 1)
			{
				PlayIndex = (PlayIndex + 1) % MontageQueue.Count;
			}
		}
		else
		{
			PlayIndex = (int)Math.Floor(MathUtils.Instance.GetRandomRange(0.0, (double)MontageQueue.Count));
			if (PlayIndex >= MontageQueue.Count)
			{
				PlayIndex = MontageQueue.Count - 1;
			}
		}
		return MontageQueue[PlayIndex];
	}

	private void InitAiConfig()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		CharacterAiComponent component = ((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<CharacterAiComponent>();
		if (component == null || !component.IsEnabled())
		{
			return;
		}
		AiController aiController = component.AiController;
		object obj;
		AiBase valueOrDefault;
		if (aiController == null)
		{
			obj = null;
		}
		else
		{
			ref Nullable aiBase = ref aiController.AiBase;
			if (!aiBase.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = aiBase.GetValueOrDefault();
				obj = valueOrDefault.SubBehaviorConfigs()?.GetValueOrDefault("AiSense");
			}
		}
		string value = (string)obj;
		if (!string.IsNullOrEmpty(value))
		{
			PawnSensoryInfoComponent component2 = ((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<PawnSensoryInfoComponent>();
			Nullable config = ConfigAiSenseById.GetConfig(Convert.ToInt32(value), true);
			if (config.HasValue)
			{
				AiSense value2 = config.Value;
				FloatRange value3 = value2.SenseDistanceRange.Value;
				float num = Math.Max(value3.Max, 0f);
				component2.SetLogicRange(num);
				CanSense = num > 0f;
			}
		}
		AiController aiController2 = component.AiController;
		object obj2;
		if (aiController2 == null)
		{
			obj2 = null;
		}
		else
		{
			ref Nullable aiBase2 = ref aiController2.AiBase;
			if (!aiBase2.HasValue)
			{
				obj2 = null;
			}
			else
			{
				valueOrDefault = aiBase2.GetValueOrDefault();
				obj2 = valueOrDefault.SubBehaviorConfigs()?.GetValueOrDefault("AiAlert");
			}
		}
		string value4 = (string)obj2;
		if (!string.IsNullOrEmpty(value4) && ConfigAiAlertById.GetConfig(Convert.ToInt32(value4), true).HasValue)
		{
			CanAlert = true;
		}
	}

	private void AddEvents()
	{
		EventEntity = (Entity?)(object)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity;
		EventSystem.Instance.AddWithTarget(((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity, EEventName.OnInteractPlotStart, OnInteractPlotStart);
		EventSystem.Instance.AddWithTarget(((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity, EEventName.OnNpcSwitchTimetable, OnSwitchTimetable);
		EventSystem.Instance.AddWithTarget(((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity, EEventName.OnNpcStopTimetable, OnStopTimetable);
		if (CanSense && CanAlert)
		{
			EventSystem.Instance.AddWithTarget(((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity, EEventName.OnStalkAlert, OnStalkAlert);
			EventSystem.Instance.AddWithTarget(((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity, EEventName.OnStalkAlertLifted, OnStalkAlertLifted);
		}
		if (CanSense && !CanAlert)
		{
			EventSystem.Instance.AddWithTarget(((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity, EEventName.EnterLogicRange, EnterLogicRange);
			EventSystem.Instance.AddWithTarget(((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity, EEventName.LeaveLogicRange, LeaveLogicRange);
			PawnSensoryInfoComponent component = ((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<PawnSensoryInfoComponent>();
			if (component == null || !component.IsInLogicRange)
			{
				LeaveLogicRange();
			}
		}
	}

	private void RemoveEvents()
	{
		if (EventEntity != null)
		{
			EventSystem.Instance.RemoveWithTarget(EventEntity, EEventName.OnInteractPlotStart, OnInteractPlotStart);
			EventSystem.Instance.RemoveWithTarget(EventEntity, EEventName.OnNpcSwitchTimetable, OnSwitchTimetable);
			EventSystem.Instance.RemoveWithTarget(EventEntity, EEventName.OnNpcStopTimetable, OnStopTimetable);
			if (CanSense && CanAlert)
			{
				EventSystem.Instance.RemoveWithTarget(EventEntity, EEventName.OnStalkAlert, OnStalkAlert);
				EventSystem.Instance.RemoveWithTarget(EventEntity, EEventName.OnStalkAlertLifted, OnStalkAlertLifted);
			}
			if (CanSense)
			{
				EventSystem.Instance.RemoveWithTarget(EventEntity, EEventName.EnterLogicRange, EnterLogicRange);
				EventSystem.Instance.RemoveWithTarget(EventEntity, EEventName.LeaveLogicRange, LeaveLogicRange);
			}
			EventEntity = null;
		}
	}

	public override void OnPlayerInteractTurnActionStart()
	{
		((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<CommonNpcPerformComponent>()?.PauseAi("PlayerInteractTurnAction");
		InteractRequestWaiting = true;
		Log.Instance.Info((ELogModule)189, (ELogAuthor)51, "[NpcPerformIdleState.OnPlayerInteractTurnActionStart] 开始执行交互转身", new ReadOnlySpan<(string, object)>(("PbDataID", (object)ConfigId)));
		TurnActionController.TurnToInteractTarget();
	}

	public override void OnPlayerInteractTurnActionEnd()
	{
		BaseAnimationComponent component = ((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<BaseAnimationComponent>();
		if (component.MainAnimInstance.IsAnyMontagePlaying() && TurnActionController.NeedTurn)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("PbDataID", ConfigId);
			buffer[1] = ("IsIdleMontage", AnyIdleMontageStart);
			ref(string, object) reference = ref buffer[2];
			UAnimInstance? mainAnimInstance = component.MainAnimInstance;
			reference = ("CurrentMontage", (mainAnimInstance != null) ? mainAnimInstance.GetCurrentActiveMontage() : null);
			instance.Info((ELogModule)189, (ELogAuthor)51, "[NpcPerformIdleState.OnPlayerInteractTurnActionEnd][结束交互转身] 停止播放Montage", (ReadOnlySpan<(string, object)>)buffer);
			ForceStopWithBlendOut();
		}
		TurnActionController.OnTurnToDefaultForwardEndHandle = () =>
		{
			EntityHandle owner = ((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner;
			if (owner != null && owner.Valid)
			{
				((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<CommonNpcPerformComponent>()?.ResumeAi("PlayerInteractTurnAction");
				TurnActionController.NeedTurn = false;
			}
		};
		TurnActionController.TurnToDefaultForward();
		InteractRequestWaiting = false;
		ResetIdleMontageCd();
	}

	public void OnPlayerAttack()
	{
		if (!AiRequestWaiting)
		{
			ForceStop();
			((StateBase<EntityHandle, ENpcPerformState>)(object)this).StateMachine.Switch(ENpcPerformState.UnderAttack);
		}
	}

	public bool OnMonsterNearby()
	{
		if (AiRequestWaiting)
		{
			return false;
		}
		ForceStop();
		((StateBase<EntityHandle, ENpcPerformState>)(object)this).StateMachine.Switch(ENpcPerformState.MonsterNearby);
		return true;
	}

	public void OnPlayerImpact()
	{
		if (!AiRequestWaiting)
		{
			ForceStop();
			((StateBase<EntityHandle, ENpcPerformState>)(object)this).StateMachine.Switch(ENpcPerformState.Impacted);
		}
	}

	private void OnInteractPlotStart()
	{
		((StateBase<EntityHandle, ENpcPerformState>)(object)this).StateMachine.Switch(ENpcPerformState.Interact);
	}

	private void OnStalkAlert()
	{
		StopPlayingMontage();
		((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<CommonNpcPerformComponent>()?.PauseAi("StalkAlert");
		AiRequestWaiting = true;
		if (Global.BaseCharacter != null)
		{
			CharacterActorComponent characterActorComponent = Global.BaseCharacter.CharacterActorComponent;
			AiControllerLibrary.TurnToTarget(((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<CharacterActorComponent>(), characterActorComponent.ActorLocationProxy, 20000f);
		}
	}

	private void OnStalkAlertLifted()
	{
		StopPlayingMontage();
		((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<CommonNpcPerformComponent>()?.ResumeAi("StalkAlert");
		AiRequestWaiting = false;
	}

	private void EnterLogicRange()
	{
		StopPlayingMontage();
		WorldEntity? entity = ((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity;
		((entity != null) ? ((Entity)entity).GetComponent<CommonNpcPerformComponent>() : null)?.ResumeAi("LeaveLogicRange");
		AiRequestWaiting = false;
	}

	private void LeaveLogicRange()
	{
		WorldEntity? entity = ((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity;
		((entity != null) ? ((Entity)entity).GetComponent<CommonNpcPerformComponent>() : null)?.PauseAi("LeaveLogicRange");
		AiRequestWaiting = true;
	}

	private void OnSwitchTimetable()
	{
		AiRequestWaiting = true;
		StopPlayingMontage(immediately: true);
	}

	private void OnStopTimetable()
	{
		AiRequestWaiting = false;
	}
}
